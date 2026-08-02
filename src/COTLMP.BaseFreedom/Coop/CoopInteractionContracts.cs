using System;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Cached access to the game's per-player interaction contract.
///
/// Mapped from the decompiled sources:
///
/// <c>Interactor</c> (BaseMonoBehaviour) is attached per player and already owns its own targeting
/// and prompt state:
/// <list type="bullet">
/// <item><c>public Interaction CurrentInteraction</c> — the target this player is offered</item>
/// <item><c>private PlayerFarming playerFarming</c> — the owning player</item>
/// <item><c>public Indicator indicator { get; set; }</c> — this player's own prompt UI</item>
/// <item><c>private static float interactionFrame</c> — a <b>shared</b> 15-frame lockout</item>
/// <item><c>private void Interact(Interaction)</c> — assigns
///   <c>UINavigatorNew.AllowInputOnlyFromPlayer</c> then calls <c>interaction.OnInteract(state)</c></item>
/// </list>
///
/// <c>Interaction</c> (abstract) exposes <c>Label</c>, <c>Interactable</c>, <c>PriorityWeight</c>,
/// <c>ActivateDistance</c>, <c>LambOnly</c>, <c>GoatOnly</c>, <c>SwitchMainPlayerOnInteract</c> and
/// <c>InputOnlyFromInteractingPlayer</c>.
///
/// Every member is resolved once and cached; nothing here reflects per frame.
/// </summary>
internal static class CoopInteractionContracts
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static bool _resolved;
    private static bool _available;

    private static Type? _interactorType;
    private static Type? _interactionType;
    private static FieldInfo? _currentInteractionField;
    private static FieldInfo? _interactorOwnerField;
    private static FieldInfo? _interactionFrameField;
    private static PropertyInfo? _interactionLabelProperty;
    private static PropertyInfo? _canMultiplePlayersProperty;
    private static FieldInfo? _switchMainPlayerField;
    private static MethodInfo? _interactMethod;
    private static MethodInfo? _getComponentMethod;
    private static MethodInfo? _itemSelectorHideCompleted;
    private static FieldInfo? _itemSelectorDidCancelField;

    internal static Type? InteractorType => _interactorType;

    internal static Type? InteractionType => _interactionType;

    /// <summary>The per-player <c>Interact(Interaction)</c> that owns the shared frame lockout.</summary>
    internal static MethodInfo? InteractMethod => _interactMethod;

    internal static bool IsAvailable
    {
        get
        {
            EnsureResolved();
            return _available;
        }
    }

    internal static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            _interactorType = AccessTools.TypeByName("Interactor");
            _interactionType = AccessTools.TypeByName("Interaction");

            if (_interactorType == null || _interactionType == null)
            {
                return;
            }

            _currentInteractionField = _interactorType.GetField("CurrentInteraction", InstanceFlags);
            _interactorOwnerField = _interactorType.GetField("playerFarming", InstanceFlags);
            _interactionFrameField = _interactorType.GetField("interactionFrame", StaticFlags);
            _switchMainPlayerField =
                _interactionType.GetField("SwitchMainPlayerOnInteract", InstanceFlags);

            _interactionLabelProperty = _interactionType.GetProperty("Label", InstanceFlags);
            _canMultiplePlayersProperty =
                _interactionType.GetProperty("CanMultiplePlayersInteract", InstanceFlags);

            foreach (MethodInfo method in _interactorType.GetMethods(InstanceFlags))
            {
                if (!string.Equals(method.Name, "Interact", StringComparison.Ordinal))
                {
                    continue;
                }

                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length == 1 &&
                    _interactionType.IsAssignableFrom(parameters[0].ParameterType))
                {
                    _interactMethod = method;
                    break;
                }
            }

            _available = _currentInteractionField != null &&
                _interactorOwnerField != null &&
                _interactMethod != null;

            // Terminal edge of the item selector overlay. It is protected, so it is resolved by
            // name on the concrete controller rather than through the menu base type.
            Type? selector = AccessTools.TypeByName("Lamb.UI.UIItemSelectorOverlayController");
            if (selector != null)
            {
                _itemSelectorHideCompleted = selector.GetMethod(
                    "OnHideCompleted",
                    InstanceFlags,
                    binder: null,
                    types: Type.EmptyTypes,
                    modifiers: null);
                _itemSelectorDidCancelField = selector.GetField("_didCancel", InstanceFlags);
            }
        }
        catch
        {
            _available = false;
        }
    }

    /// <summary>
    /// <c>UIItemSelectorOverlayController.OnHideCompleted</c> — the point where the overlay has
    /// already decided between chosen and cancelled and is about to destroy itself.
    /// </summary>
    internal static MethodInfo? ItemSelectorHideCompletedMethod
    {
        get
        {
            EnsureResolved();
            return _itemSelectorHideCompleted;
        }
    }

    /// <summary>True when the overlay is closing because the player cancelled it.</summary>
    internal static bool ReadSelectorDidCancel(object? selector)
    {
        EnsureResolved();

        if (selector == null || _itemSelectorDidCancelField == null)
        {
            return false;
        }

        try
        {
            return _itemSelectorDidCancelField.GetValue(selector) is true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Reads the interaction this player's own Interactor currently has targeted.</summary>
    internal static bool TryGetCurrentInteraction(object? player, out object? interaction)
    {
        interaction = null;
        EnsureResolved();

        if (!_available || player is not Component component)
        {
            return false;
        }

        object? interactor = GetInteractor(component);
        if (interactor == null)
        {
            return false;
        }

        try
        {
            interaction = _currentInteractionField?.GetValue(interactor);
            return UnityLiveness.IsAlive(interaction);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Resolves the Interactor component attached to a player.</summary>
    internal static object? GetInteractor(Component player)
    {
        if (_interactorType == null)
        {
            return null;
        }

        try
        {
            _getComponentMethod ??= typeof(Component)
                .GetMethod("GetComponent", new[] { typeof(Type) });

            object? interactor = _getComponentMethod?.Invoke(player, new object[] { _interactorType });
            return UnityLiveness.IsAlive(interactor) ? interactor : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Owning player of an Interactor.</summary>
    internal static object? GetInteractorOwner(object? interactor)
    {
        if (interactor == null || _interactorOwnerField == null)
        {
            return null;
        }

        try
        {
            object? owner = _interactorOwnerField.GetValue(interactor);
            return UnityLiveness.IsAlive(owner) ? owner : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Resets the shared <c>Interactor.interactionFrame</c> lockout.
    ///
    /// The stock field is static, so one player interacting blocks the other for fifteen frames.
    /// Clearing it right after an interaction was allowed restores per-player independence without
    /// removing the stock debounce for the player who actually interacted — that player's own
    /// per-owner gate is maintained by <see cref="CoopPromptFeature"/>.
    /// </summary>
    internal static bool TryResetSharedInteractionFrame()
    {
        EnsureResolved();

        if (_interactionFrameField == null)
        {
            return false;
        }

        try
        {
            // Far enough in the past that the stock 15-frame comparison always passes.
            _interactionFrameField.SetValue(null, (float)(Time.frameCount - 1000));
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// True when the interaction would steal the global main player. Those are the interactions the
    /// prompt feature must scope, because the stock path reassigns ownership on interact.
    /// </summary>
    internal static bool SwitchesMainPlayer(object? interaction)
    {
        if (interaction == null || _switchMainPlayerField == null)
        {
            return false;
        }

        try
        {
            return _switchMainPlayerField.GetValue(interaction) is true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// The game's own answer to whether several players may use this object at once.
    /// <c>Interaction.CanMultiplePlayersInteract</c> is virtual and defaults to false, so an
    /// unrecognised type is treated as exclusive rather than concurrent.
    /// </summary>
    internal static bool ReadCanMultiplePlayersInteract(object? interaction)
    {
        EnsureResolved();

        if (interaction == null || _canMultiplePlayersProperty == null)
        {
            return false;
        }

        try
        {
            return _canMultiplePlayersProperty.GetValue(interaction) is true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Short display name for a ping or an ownership badge. Never throws.</summary>
    internal static string DescribeInteraction(object? interaction)
    {
        if (interaction == null)
        {
            return string.Empty;
        }

        try
        {
            if (_interactionLabelProperty?.GetValue(interaction) is string label &&
                !string.IsNullOrWhiteSpace(label))
            {
                return label.Length > 24 ? label.Substring(0, 24) : label;
            }
        }
        catch
        {
        }

        string typeName = interaction.GetType().Name;
        return typeName.StartsWith("Interaction_", StringComparison.Ordinal)
            ? typeName.Substring("Interaction_".Length)
            : typeName;
    }
}
