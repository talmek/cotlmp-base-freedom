using System;
using System.Globalization;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Makes interaction targeting and prompting genuinely independent for the two players.
///
/// What the decompiled game actually does: <c>Interactor</c> is already attached per player and
/// already owns its own <c>CurrentInteraction</c> and its own <c>indicator</c>. The prompts are not
/// shared — the contention is elsewhere, in two places inside <c>Interactor.Interact</c>:
///
/// <code>
/// private static float interactionFrame;                       // shared by BOTH players
///
/// private void Interact(Interaction interaction)
/// {
///     if (Mathf.Abs((float)Time.frameCount - interactionFrame) &lt; 15f) return;  // (1)
///     interactionFrame = Time.frameCount;
///     MonoSingleton&lt;UINavigatorNew&gt;.Instance.AllowInputOnlyFromPlayer = playerFarming;  // (2)
///     ...
/// }
/// </code>
///
/// (1) is a global fifteen-frame lockout: when one player interacts, the other is refused for about
/// a quarter of a second. (2) hands the singleton navigator to whoever interacted last.
///
/// This feature therefore does not reimplement targeting or prompts. It replaces the shared debounce
/// with a per-owner one, routes the navigator write through the coordinator, and uses the
/// reservation service so both players cannot consume the same object.
/// </summary>
internal sealed class CoopPromptFeature : ICoopFeature
{
    private const float PerOwnerDebounceFrames = 15.0f;

    private static CoopPromptFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;

    private float _player1LastInteractFrame = float.NegativeInfinity;
    private float _player2LastInteractFrame = float.NegativeInfinity;
    private object? _player1Target;
    private object? _player2Target;
    private int _blockedByReservation;
    private int _completions;
    private int _independentInteractions;
    private bool _started;

    internal CoopPromptFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-PROMPT";

    public bool IsEnabledByConfig => _context.Config.IndependentPromptsEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        CoopInteractionContracts.EnsureResolved();

        MethodInfo? interact = CoopInteractionContracts.InteractMethod;
        if (!CoopInteractionContracts.IsAvailable || interact == null)
        {
            _context.Log.LogWarning(
                "[BF-PROMPT] START_FAILED reason=interactor-contract-missing " +
                "behavior=stock-shared-interaction-lockout");
            return;
        }

        _active = this;

        try
        {
            // Prefix + finalizer only. Harmony runs the finalizer on the normal return path as well
            // as on an exception, so pairing it with a postfix would complete the scope twice.
            _context.Harmony.Patch(
                interact,
                prefix: new HarmonyMethod(typeof(CoopPromptFeature), nameof(InteractPrefix))
                {
                    priority = 900
                },
                finalizer: new HarmonyMethod(typeof(CoopPromptFeature), nameof(InteractFinalizer)));
        }
        catch (Exception exception)
        {
            _active = null;
            _context.Log.LogWarning(
                "[BF-PROMPT] START_FAILED reason=patch-failed error=" +
                Text.Sanitize(Text.Unwrap(exception).Message) +
                " behavior=stock-shared-interaction-lockout");
            return;
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-PROMPT] STARTED mode=per-owner-interaction-gate " +
            "target=stock-per-interactor prompt=stock-per-indicator " +
            "sharedLockout=replaced navigator=coordinator reservations=on maxOwners=2");
    }

    public void Dispose()
    {
        _player1Target = null;
        _player2Target = null;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        if (_independentInteractions > 0 || _blockedByReservation > 0)
        {
            _context.Log.LogInfo(
                "[BF-PROMPT] STOPPED independentInteractions=" +
                _independentInteractions.ToString(CultureInfo.InvariantCulture) +
                " blockedByReservation=" +
                _blockedByReservation.ToString(CultureInfo.InvariantCulture));
        }
    }

    public void ReleaseForSceneTransition()
    {
        _player1Target = null;
        _player2Target = null;
        _player1LastInteractFrame = float.NegativeInfinity;
        _player2LastInteractFrame = float.NegativeInfinity;
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        // Track each player's own target so the reservation and the badge follow it. This reads the
        // value the game already maintains; no scanning and no allocation.
        RefreshTarget(CoopPlayerSlot.Player1, ref _player1Target);
        RefreshTarget(CoopPlayerSlot.Player2, ref _player2Target);
    }

    private void RefreshTarget(CoopPlayerSlot slot, ref object? target)
    {
        object? player = _context.Players.GetPlayer(slot);
        if (player == null)
        {
            target = null;
            return;
        }

        target = CoopInteractionContracts.TryGetCurrentInteraction(player, out object? current)
            ? current
            : null;
    }

    /// <summary>Current interaction target of a player, for badges and diagnostics.</summary>
    internal object? GetTarget(CoopPlayerSlot slot)
    {
        return slot == CoopPlayerSlot.Player2 ? _player2Target : _player1Target;
    }

    /// <summary>
    /// Runs before the stock body. Neutralises the shared fifteen-frame lockout by applying a
    /// per-owner one instead, and refuses the call when the other player already reserved the
    /// target for the same exclusive action.
    /// </summary>
    private static bool InteractPrefix(object __instance, object[] __args, out PromptCallState __state)
    {
        __state = PromptCallState.Inactive;

        CoopPromptFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        object? interaction = __args.Length > 0 ? __args[0] : null;
        if (!UnityLiveness.IsAlive(interaction))
        {
            return true;
        }

        object? owner = CoopInteractionContracts.GetInteractorOwner(__instance);
        CoopPlayerSlot slot = active._context.Players.ResolveSlot(owner);
        if (slot == CoopPlayerSlot.None)
        {
            // Fail-closed: an owner we cannot classify keeps the stock behaviour untouched.
            return true;
        }

        float now = Time.frameCount;
        ref float lastFrame = ref active.GetLastFrame(slot);

        if (now - lastFrame < PerOwnerDebounceFrames)
        {
            // This player's own debounce, mirroring the stock window.
            return false;
        }

        // One object cannot be consumed by both players at once. A refusal is logged sparsely and
        // the stock path is simply not entered for the loser.
        if (!active._context.Reservations.TryAcquire(
                interaction,
                owner,
                slot,
                CoopReservationKind.Interact,
                CoopReservationPolicy.EntryOnly))
        {
            active._blockedByReservation++;
            OperationalLog.Throttled(
                active._context.Log,
                "prompt-reserved",
                "[BF-PROMPT] TARGET_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " target=" + CoopInteractionContracts.DescribeInteraction(interaction) +
                " behavior=wait-for-other-player");
            return false;
        }

        lastFrame = now;
        active._independentInteractions++;

        // Scope the navigator to this player for the duration of the stock body. The stock line
        // inside Interact assigns AllowInputOnlyFromPlayer unconditionally; entering a coordinator
        // scope here means the value is validated on the way in and restored on the way out, so a
        // pinned modal owner still wins and no stale owner survives the call.
        NavigatorScope navigatorScope = NavigatorOwnershipCoordinator.EnterScope(owner);

        __state = new PromptCallState(interaction, owner, slot, navigatorScope);
        return true;
    }

    /// <summary>
    /// The single completion edge. Harmony invokes a finalizer both when the body returns normally
    /// and when it throws, so this is the only place the scope is closed.
    /// </summary>
    private static Exception? InteractFinalizer(Exception? __exception, PromptCallState __state)
    {
        if (!__state.Active)
        {
            return __exception;
        }

        CoopPromptFeature? active = _active;
        if (active == null)
        {
            return __exception;
        }

        active._completions++;

        // The navigator owner is NOT restored here. The stock body assigns it itself
        // (AllowInputOnlyFromPlayer = playerFarming) and leaves it assigned, and with two players it
        // then defers OnInteract by 0.05 s through GameManager.WaitForSeconds. Restoring on the
        // return of Interact handed input back to the other player before the interaction had even
        // started, so every menu and placement cursor it opened was driven by the wrong controller —
        // the 0.19.5 session showed exactly that, with the indicator naming one player and the
        // input answering to the other.
        NavigatorOwnershipCoordinator.CommitScope(__state.NavigatorScope);

        // The stock body has run. Clearing the shared static lets the other player interact on the
        // very next frame instead of waiting out a lockout they never triggered.
        CoopInteractionContracts.TryResetSharedInteractionFrame();

        // EntryOnly: this reservation exists to stop two simultaneous dispatches of the same stock
        // call, not to hold the object for whatever the interaction opened. A work adapter or a
        // builder session takes its own durable reservation on top.
        active._context.Reservations.Release(
            __state.Interaction,
            __state.Slot,
            CoopReservationKind.Interact);

        return __exception;
    }

    /// <summary>Completion count, used by the smoke test that proves one call closes one scope.</summary>
    internal int CompletionCount => _completions;

    internal int IndependentInteractionCount => _independentInteractions;

    private ref float GetLastFrame(CoopPlayerSlot slot)
    {
        if (slot == CoopPlayerSlot.Player2)
        {
            return ref _player2LastInteractFrame;
        }

        return ref _player1LastInteractFrame;
    }

    /// <summary>Value type so entering the scope allocates nothing.</summary>
    internal readonly struct PromptCallState
    {
        internal static PromptCallState Inactive => default;

        internal PromptCallState(
            object? interaction,
            object? owner,
            CoopPlayerSlot slot,
            NavigatorScope navigatorScope)
        {
            Interaction = interaction;
            Owner = owner;
            Slot = slot;
            NavigatorScope = navigatorScope;
            Active = true;
        }

        internal object? Interaction { get; }
        internal object? Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal NavigatorScope NavigatorScope { get; }
        internal bool Active { get; }
    }
}
