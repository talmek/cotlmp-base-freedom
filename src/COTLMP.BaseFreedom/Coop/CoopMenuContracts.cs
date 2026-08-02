using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Locates the menu instance an action opened, by delta rather than by recency.
///
/// Taking "the most recent active menu whose name matches" binds the wrong instance whenever a menu
/// of the same family was already open — which in two-player play is the normal case. So the entry
/// prefix snapshots the ids of the menus that were already active, and the menu is only accepted if
/// it is one the snapshot did not contain.
///
/// The type sets below are the concrete controllers found in the decompiled sources for this build,
/// not arbitrary substrings. Two of the assignment menus (<c>JobAssignMenu</c>,
/// <c>DwellingAssignMenu</c>) derive from <c>BaseMonoBehaviour</c> rather than <c>UIMenuBase</c>, so
/// they never appear in <c>UIMenuBase.ActiveMenus</c>; they are read from the scene's
/// <c>CanvasMenuList</c>, cached once per scene generation.
/// </summary>
internal static class CoopMenuContracts
{
    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>Crafting and cooking surfaces. All derive from <c>UIMenuBase</c>.</summary>
    private static readonly HashSet<string> StationMenuContracts = new(StringComparer.Ordinal)
    {
        "UIRefineryMenuController",
        "UIKitchenMenuController",
        "UICookingFireMenuController",
        "UIFollowerKitchenMenuController",
        "UIRecipeConfirmationOverlayController",
        "UICookingMinigameOverlayController"
    };

    /// <summary>
    /// Item selection overlays. These are per player — the controller carries its own
    /// <c>playerFarming</c> and the game keeps a list of them — so they are matched against the
    /// owner, never taken by whoever asks first.
    /// </summary>
    private static readonly HashSet<string> ContainerMenuContracts = new(StringComparer.Ordinal)
    {
        "UIItemSelectorOverlayController"
    };

    private static readonly HashSet<string> JobAssignmentMenuContracts = new(StringComparer.Ordinal)
    {
        "UIJobBoardMenuController",
        "UIDaycareMenu",
        "UIFollowerSelectMenuController"
    };

    private static readonly HashSet<string> BuildMenuContracts = new(StringComparer.Ordinal)
    {
        "UIBuildMenuController"
    };

    private static bool _resolved;
    private static FieldInfo? _activeMenusField;
    private static FieldInfo? _selectorOwnerField;
    private static FieldInfo? _canvasJobAssignField;
    private static FieldInfo? _canvasDwellingAssignField;
    private static Type? _canvasMenuListType;

    private static Component? _canvasMenuList;
    private static int _canvasMenuListGeneration = -1;
    private static bool _loggedFragmentFallback;

    private static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            Type? menuBase = AccessTools.TypeByName("Lamb.UI.UIMenuBase");
            _activeMenusField = menuBase?.GetField("ActiveMenus", StaticFlags);

            Type? selector = AccessTools.TypeByName("Lamb.UI.UIItemSelectorOverlayController");
            _selectorOwnerField = selector?.GetField("playerFarming", InstanceFlags);

            _canvasMenuListType = AccessTools.TypeByName("CanvasMenuList");
            _canvasJobAssignField = _canvasMenuListType?.GetField("JobAssignMenu", InstanceFlags);
            _canvasDwellingAssignField =
                _canvasMenuListType?.GetField("DwellingAssignMenu", InstanceFlags);
        }
        catch
        {
        }
    }

    internal static bool IsAvailable
    {
        get
        {
            EnsureResolved();
            return _activeMenusField != null;
        }
    }

    /// <summary>Resets the per-scene cache. Called on the transition boundary.</summary>
    internal static void ReleaseForSceneTransition()
    {
        _canvasMenuList = null;
        _canvasMenuListGeneration = -1;
    }

    /// <summary>
    /// Fills <paramref name="buffer"/> with the instance ids of the menus already active for this
    /// surface. Called from the entry prefix, so it must not allocate: the buffer is pooled by the
    /// caller and the enumeration reads the game's own list in place.
    /// </summary>
    internal static void CaptureSnapshot(CoopGlobalSurface surface, List<int> buffer)
    {
        buffer.Clear();

        if (surface == CoopGlobalSurface.None)
        {
            return;
        }

        EnsureResolved();

        if (_activeMenusField?.GetValue(null) is IList activeMenus)
        {
            for (int index = 0; index < activeMenus.Count; index++)
            {
                object? menu = activeMenus[index];
                if (!UnityLiveness.IsActiveComponent(menu))
                {
                    continue;
                }

                if (!MatchesSurface(menu!.GetType().Name, surface))
                {
                    continue;
                }

                buffer.Add(UnityLiveness.GetObjectId(menu));
            }
        }

        if (surface == CoopGlobalSurface.JobAssignmentMenu)
        {
            CaptureLegacyAssignmentMenus(buffer);
        }
    }

    /// <summary>
    /// Returns a menu that is active now, matches the surface, and was <em>not</em> in the snapshot
    /// taken before the stock body ran. Returns null while nothing new has appeared, which lets the
    /// caller keep waiting inside its observation window instead of binding the wrong instance.
    /// </summary>
    internal static object? FindNewMenuFor(
        CoopGlobalSurface surface,
        List<int> snapshot,
        object? owner)
    {
        if (surface == CoopGlobalSurface.None)
        {
            return null;
        }

        EnsureResolved();

        if (_activeMenusField?.GetValue(null) is IList activeMenus)
        {
            // Backwards: among the menus opened since the snapshot, the newest is this action's.
            for (int index = activeMenus.Count - 1; index >= 0; index--)
            {
                object? menu = activeMenus[index];
                if (!UnityLiveness.IsActiveComponent(menu))
                {
                    continue;
                }

                if (!MatchesSurface(menu!.GetType().Name, surface))
                {
                    continue;
                }

                if (snapshot.Contains(UnityLiveness.GetObjectId(menu)))
                {
                    continue;
                }

                if (!OwnerMatches(menu, owner))
                {
                    continue;
                }

                return menu;
            }
        }

        if (surface == CoopGlobalSurface.JobAssignmentMenu)
        {
            return FindNewLegacyAssignmentMenu(snapshot);
        }

        return null;
    }

    /// <summary>
    /// A menu that names its own player may only be bound to that player. Menus with no such field
    /// fall through as "not contradicted", because the caller already knows which player's entry
    /// call opened it.
    /// </summary>
    private static bool OwnerMatches(object menu, object? owner)
    {
        if (owner == null || _selectorOwnerField == null)
        {
            return true;
        }

        if (!_selectorOwnerField.DeclaringType!.IsInstanceOfType(menu))
        {
            return true;
        }

        object? menuOwner = _selectorOwnerField.GetValue(menu);
        return menuOwner == null || ReferenceEquals(menuOwner, owner);
    }

    private static void CaptureLegacyAssignmentMenus(List<int> buffer)
    {
        Component? list = ResolveCanvasMenuList();
        if (list == null)
        {
            return;
        }

        AddIfActive(_canvasJobAssignField?.GetValue(list), buffer);
        AddIfActive(_canvasDwellingAssignField?.GetValue(list), buffer);
    }

    private static void AddIfActive(object? candidate, List<int> buffer)
    {
        if (candidate is GameObject gameObject && gameObject != null && gameObject.activeInHierarchy)
        {
            buffer.Add(UnityLiveness.GetObjectId(gameObject));
        }
    }

    private static object? FindNewLegacyAssignmentMenu(List<int> snapshot)
    {
        Component? list = ResolveCanvasMenuList();
        if (list == null)
        {
            return null;
        }

        object? found = MatchLegacy(_canvasJobAssignField?.GetValue(list), snapshot);
        return found ?? MatchLegacy(_canvasDwellingAssignField?.GetValue(list), snapshot);
    }

    private static object? MatchLegacy(object? candidate, List<int> snapshot)
    {
        if (candidate is not GameObject gameObject ||
            gameObject == null ||
            !gameObject.activeInHierarchy)
        {
            return null;
        }

        return snapshot.Contains(UnityLiveness.GetObjectId(gameObject)) ? null : gameObject;
    }

    /// <summary>
    /// Resolves the scene's canvas menu list once per scene generation. A tagged lookup is a scene
    /// scan, so it must never run per frame; after the first resolution it is a field read.
    /// </summary>
    private static Component? ResolveCanvasMenuList()
    {
        EnsureResolved();

        if (_canvasMenuListType == null)
        {
            return null;
        }

        if (_canvasMenuList != null && _canvasMenuListGeneration == FollowerSceneGeneration.Current)
        {
            return _canvasMenuList;
        }

        _canvasMenuListGeneration = FollowerSceneGeneration.Current;
        _canvasMenuList = null;

        try
        {
            GameObject? canvas = GameObject.FindGameObjectWithTag("Canvas");
            if (canvas != null)
            {
                _canvasMenuList = canvas.GetComponent(_canvasMenuListType);
            }
        }
        catch
        {
        }

        return _canvasMenuList;
    }

    /// <summary>
    /// Exact controller names first. The fragment fallback only exists for a build whose controller
    /// was renamed, is logged once, and still requires the menu to be absent from the snapshot.
    /// </summary>
    private static bool MatchesSurface(string typeName, CoopGlobalSurface surface)
    {
        HashSet<string> contracts = ContractsFor(surface);
        if (contracts.Contains(typeName))
        {
            return true;
        }

        return MatchesFragmentFallback(typeName, surface);
    }

    private static HashSet<string> ContractsFor(CoopGlobalSurface surface)
    {
        return surface switch
        {
            CoopGlobalSurface.StationMenu => StationMenuContracts,
            CoopGlobalSurface.ContainerMenu => ContainerMenuContracts,
            CoopGlobalSurface.JobAssignmentMenu => JobAssignmentMenuContracts,
            CoopGlobalSurface.BuildCatalog => BuildMenuContracts,
            _ => BuildMenuContracts
        };
    }

    private static bool MatchesFragmentFallback(string typeName, CoopGlobalSurface surface)
    {
        bool matched = surface switch
        {
            CoopGlobalSurface.StationMenu =>
                typeName.IndexOf("Refinery", StringComparison.Ordinal) >= 0 ||
                typeName.IndexOf("Kitchen", StringComparison.Ordinal) >= 0 ||
                typeName.IndexOf("CookingFire", StringComparison.Ordinal) >= 0,
            CoopGlobalSurface.ContainerMenu =>
                typeName.IndexOf("ItemSelector", StringComparison.Ordinal) >= 0,
            CoopGlobalSurface.JobAssignmentMenu =>
                typeName.IndexOf("JobBoard", StringComparison.Ordinal) >= 0 ||
                typeName.IndexOf("Daycare", StringComparison.Ordinal) >= 0,
            CoopGlobalSurface.BuildCatalog =>
                typeName.IndexOf("BuildMenu", StringComparison.Ordinal) >= 0,
            _ => false
        };

        if (matched && !_loggedFragmentFallback)
        {
            _loggedFragmentFallback = true;
            PendingFallbackNotice = typeName + "/" + surface;
        }

        return matched;
    }

    /// <summary>
    /// Set once, the first time a menu had to be matched by fragment instead of by exact controller
    /// name. The work feature drains it on its next tick so the notice goes through the plugin log
    /// rather than through <c>Debug</c>, and so it costs one null check per tick afterwards.
    /// </summary>
    internal static string? PendingFallbackNotice { get; private set; }

    internal static string? DrainFallbackNotice()
    {
        string? notice = PendingFallbackNotice;
        PendingFallbackNotice = null;
        return notice;
    }
}
