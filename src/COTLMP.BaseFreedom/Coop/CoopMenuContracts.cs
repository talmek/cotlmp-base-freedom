using System;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Locates the live menu instance behind a global surface.
///
/// This is what turns <c>UntilMenuClose</c> from a 120 second lease into a real lifecycle: the
/// execution binds the actual menu component the action opened, and ends when that component stops
/// being active.
///
/// <c>UIMenuBase.ActiveMenus</c> is the game's own registry of open menus, so the lookup reads what
/// the game already maintains instead of scanning the scene.
/// </summary>
internal static class CoopMenuContracts
{
    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static bool _resolved;
    private static FieldInfo? _activeMenusField;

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
        }
        catch
        {
        }
    }

    /// <summary>
    /// Most recently opened active menu whose type matches the surface. Returns null when nothing
    /// matches, which makes the caller fall back to treating the entry as the whole action rather
    /// than holding a reservation for a menu that never opened.
    /// </summary>
    internal static object? FindActiveMenuFor(CoopGlobalSurface surface)
    {
        if (surface == CoopGlobalSurface.None)
        {
            return null;
        }

        EnsureResolved();

        if (_activeMenusField?.GetValue(null) is not System.Collections.IList activeMenus)
        {
            return null;
        }

        // Iterate backwards: the most recently shown menu is the one this action opened.
        for (int index = activeMenus.Count - 1; index >= 0; index--)
        {
            object? menu = activeMenus[index];
            if (!UnityLiveness.IsActiveComponent(menu))
            {
                continue;
            }

            if (MatchesSurface(menu!.GetType().Name, surface))
            {
                return menu;
            }
        }

        return null;
    }

    /// <summary>
    /// Menu type names are matched by the distinguishing fragment of the stock controller name, not
    /// by an arbitrary substring: these are the concrete controllers the decompiled sources expose.
    /// </summary>
    private static bool MatchesSurface(string typeName, CoopGlobalSurface surface)
    {
        switch (surface)
        {
            case CoopGlobalSurface.StationMenu:
                return typeName.IndexOf("Refinery", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Kitchen", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Cook", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Cauldron", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Apothecary", StringComparison.Ordinal) >= 0;

            case CoopGlobalSurface.ContainerMenu:
                return typeName.IndexOf("Storage", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Chest", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Inventory", StringComparison.Ordinal) >= 0;

            case CoopGlobalSurface.JobAssignmentMenu:
                return typeName.IndexOf("Job", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Assign", StringComparison.Ordinal) >= 0 ||
                    typeName.IndexOf("Dwelling", StringComparison.Ordinal) >= 0;

            case CoopGlobalSurface.BuildCatalog:
                return typeName.IndexOf("BuildMenu", StringComparison.Ordinal) >= 0;

            default:
                return false;
        }
    }
}
