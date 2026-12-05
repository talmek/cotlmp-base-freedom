using System;
using System.Reflection;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Reads a stock gameplay action for one specific player, from that player's own controller.
///
/// The game already routes every gameplay action per player through Rewired:
///
/// <code>
/// public class InputManager : Singleton&lt;InputManager&gt;
/// {
///     public static RewiredGameplayInputSource Gameplay { get; }
/// }
///
/// // RewiredGameplayInputSource : CategoryInputSource : InputSource
/// public bool GetBleatButtonDown(PlayerFarming playerFarming = null);
/// public bool GetBleatButtonHeld(PlayerFarming playerFarming = null);
/// </code>
///
/// Passing the <c>PlayerFarming</c> makes the read go through
/// <c>playerFarming.rewiredPlayer</c>, so P1 and P2 are distinguished by the game's own binding —
/// no keyboard, no slot guessing, and remapping in the game's options is respected automatically.
///
/// The action is named in configuration rather than hard-coded, so a player can move the ping onto
/// a different stock action without a rebuild. Everything is resolved once and cached; nothing here
/// reflects per frame.
/// </summary>
internal static class CoopControllerInput
{
    private const BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private const BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static PropertyInfo? _gameplayProperty;
    private static Type? _playerFarmingType;
    private static bool _resolved;

    private static string _actionName = string.Empty;
    private static MethodInfo? _downMethod;
    private static MethodInfo? _heldMethod;
    private static bool _actionResolved;

    /// <summary>Last failure reason, for the module's start log.</summary>
    internal static string? UnavailableReason { get; private set; }

    internal static bool IsAvailable
    {
        get
        {
            EnsureResolved();
            return _gameplayProperty != null;
        }
    }

    private static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            Type? inputManager = AccessTools.TypeByName("InputManager");
            _gameplayProperty = inputManager?.GetProperty("Gameplay", StaticFlags);
            _playerFarmingType = AccessTools.TypeByName("PlayerFarming");

            if (_gameplayProperty == null)
            {
                UnavailableReason = "input-manager-gameplay-missing";
            }
        }
        catch (Exception exception)
        {
            _gameplayProperty = null;
            UnavailableReason = Followers.Text.Sanitize(
                Followers.Text.Unwrap(exception).Message);
        }
    }

    /// <summary>
    /// Binds the named stock action. <paramref name="actionName"/> is the middle of the stock
    /// accessor pair, e.g. "Bleat" for <c>GetBleatButtonDown</c> / <c>GetBleatButtonHeld</c>.
    /// </summary>
    internal static bool BindAction(string actionName)
    {
        EnsureResolved();

        if (_gameplayProperty == null || string.IsNullOrWhiteSpace(actionName))
        {
            return false;
        }

        if (_actionResolved && string.Equals(_actionName, actionName, StringComparison.Ordinal))
        {
            return _downMethod != null;
        }

        _actionName = actionName;
        _actionResolved = true;
        _downMethod = null;
        _heldMethod = null;

        try
        {
            object? gameplay = _gameplayProperty.GetValue(null);
            Type sourceType = gameplay?.GetType() ??
                AccessTools.TypeByName("RewiredGameplayInputSource");

            Type[] signature = _playerFarmingType != null
                ? new[] { _playerFarmingType }
                : Type.EmptyTypes;

            _downMethod = sourceType?.GetMethod(
                "Get" + actionName + "ButtonDown",
                InstanceFlags,
                binder: null,
                types: signature,
                modifiers: null);

            _heldMethod = sourceType?.GetMethod(
                "Get" + actionName + "ButtonHeld",
                InstanceFlags,
                binder: null,
                types: signature,
                modifiers: null);
        }
        catch
        {
            _downMethod = null;
            _heldMethod = null;
        }

        if (_downMethod == null)
        {
            UnavailableReason = "action-not-found:" + Followers.Text.Sanitize(actionName);
        }

        return _downMethod != null;
    }

    /// <summary>True on the frame this player pressed the bound action.</summary>
    internal static bool GetDown(object? player)
    {
        return Invoke(_downMethod, player);
    }

    /// <summary>True while this player holds the bound action.</summary>
    internal static bool GetHeld(object? player)
    {
        return Invoke(_heldMethod, player);
    }

    /// <summary>True when the held accessor exists, i.e. a long press can be detected.</summary>
    internal static bool SupportsHold => _heldMethod != null;

    private static bool Invoke(MethodInfo? method, object? player)
    {
        if (method == null || player == null || _gameplayProperty == null)
        {
            return false;
        }

        try
        {
            object? gameplay = _gameplayProperty.GetValue(null);
            if (gameplay == null)
            {
                return false;
            }

            return method.Invoke(gameplay, new[] { player }) is true;
        }
        catch
        {
            // A controller read must never throw into a gameplay frame.
            return false;
        }
    }

    internal static void Reset()
    {
        _resolved = false;
        _actionResolved = false;
        _gameplayProperty = null;
        _downMethod = null;
        _heldMethod = null;
        _actionName = string.Empty;
        UnavailableReason = null;
    }
}
