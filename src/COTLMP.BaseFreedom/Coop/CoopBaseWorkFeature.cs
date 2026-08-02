using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;
using BfText = COTLMP.BaseFreedom.Followers.Text;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Keeps routine base work local to the player who started it.
///
/// It hooks the same per-player entry point the prompt feature uses —
/// <c>Interactor.Interact(Interaction)</c> — and adds the durable half that the entry gate cannot
/// provide: an adapter decides how the concrete interaction may be shared, and the reservation is
/// taken under that adapter's kind and policy rather than as a generic short lease.
///
/// Progression (quests, rituals, sermons, tutorials, unlocks) is explicitly routed back to the
/// stock path and never treated as routine work.
/// </summary>
internal sealed class CoopBaseWorkFeature : ICoopFeature
{
    /// <summary>How long to wait for the interaction to move the player into its action state.</summary>
    private const float StateObservationWindowSeconds = 1.0f;

    /// <summary>How long to wait for the global menu this action should have opened.</summary>
    private const float MenuObservationWindowSeconds = 1.5f;

    /// <summary>Recovery net for an end signal that never arrives. Never the intended path.</summary>
    private const float FallbackTimeoutSeconds = 180.0f;

    private static CoopBaseWorkFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;
    private readonly CoopRoutineRegistry _registry = new();
    private readonly CoopGlobalSurfaceCoordinator _surfaces;
    private readonly Dictionary<CoopExecutionKey, CoopRoutineExecution> _executions = new(4);
    private readonly List<CoopExecutionKey> _finishedBuffer = new(4);
    private int _executionIds;

    private int _concurrentGrants;
    private int _exclusiveGrants;
    private int _serializedRefusals;
    private int _progressionPassthrough;
    private bool _started;

    internal CoopBaseWorkFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
        _surfaces = context.GlobalSurfaces;
    }

    public string FeatureId => "BF-WORK";

    public bool IsEnabledByConfig => _context.Config.IndependentBaseWorkEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        CoopInteractionContracts.EnsureResolved();

        MethodInfo? interact = CoopInteractionContracts.InteractMethod;
        if (!CoopInteractionContracts.IsAvailable || interact == null)
        {
            _context.Log.LogWarning(
                "[BF-WORK] START_FAILED reason=interactor-contract-missing behavior=stock-routines");
            return;
        }

        _active = this;

        try
        {
            // Prefix + finalizer, matching the prompt feature: Harmony runs the finalizer on the
            // normal return path too, so a postfix would double-complete.
            _context.Harmony.Patch(
                interact,
                prefix: new HarmonyMethod(typeof(CoopBaseWorkFeature), nameof(WorkPrefix))
                {
                    // Below the prompt gate, so the entry debounce decides first.
                    priority = 500
                },
                finalizer: new HarmonyMethod(typeof(CoopBaseWorkFeature), nameof(WorkFinalizer)));
        }
        catch (Exception exception)
        {
            _active = null;
            _context.Log.LogWarning(
                "[BF-WORK] START_FAILED reason=patch-failed error=" +
                BfText.Sanitize(BfText.Unwrap(exception).Message) +
                " behavior=stock-routines");
            return;
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-WORK] STARTED adapters=" +
            _registry.AdapterCount.ToString(CultureInfo.InvariantCulture) +
            " fallback=CanMultiplePlayersInteract " +
            "classes=concurrent/exclusive/serialized/progression maxOwners=2");
    }

    public void Dispose()
    {
        _registry.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        if (_concurrentGrants + _exclusiveGrants + _serializedRefusals > 0)
        {
            _context.Log.LogInfo(
                "[BF-WORK] STOPPED concurrent=" +
                _concurrentGrants.ToString(CultureInfo.InvariantCulture) +
                " exclusive=" + _exclusiveGrants.ToString(CultureInfo.InvariantCulture) +
                " refused=" + _serializedRefusals.ToString(CultureInfo.InvariantCulture) +
                " progression=" + _progressionPassthrough.ToString(CultureInfo.InvariantCulture));
        }
    }

    public void ReleaseForSceneTransition()
    {
        // The reservations themselves are dropped by the context; the per-type cache is kept
        // because a Type does not change across scenes.
    }

    /// <summary>
    /// Observes the real end signal of every durable execution.
    ///
    /// This is what replaced the 30/45/120 second leases: the reservation now lives exactly as long
    /// as the evidence says the action does. The lease behind it is a recovery net for a signal that
    /// never arrives, not the lifecycle.
    /// </summary>
    public void Tick()
    {
        _surfaces.Tick();

        if (_executions.Count == 0)
        {
            return;
        }

        float now = Time.unscaledTime;
        _finishedBuffer.Clear();

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            CoopRoutineExecution execution = pair.Value;

            if (execution.IsStale)
            {
                execution.EndReason = !UnityLiveness.IsAlive(execution.Owner)
                    ? CoopRoutineEndReason.OwnerDestroyed
                    : CoopRoutineEndReason.TargetDestroyed;
                _finishedBuffer.Add(pair.Key);
                continue;
            }

            // Capture the state the interaction moved the player into, once, on the first tick
            // after the stock body ran. Until then UntilStateExit cannot conclude anything.
            if (execution.ReservationPolicy == CoopReservationPolicy.UntilStateExit &&
                !execution.ActionStateObserved)
            {
                string? current = CoopPlayerContracts.ReadCurrentStateName(execution.Owner);
                if (current != null &&
                    !string.Equals(current, execution.InitialPlayerState, StringComparison.Ordinal))
                {
                    execution.ActionPlayerState = current;
                    execution.ActionStateObserved = true;
                }
                else if (now - execution.CreatedAt > StateObservationWindowSeconds)
                {
                    // The interaction never changed the player's state, so there is nothing to wait
                    // for; treat the entry as the whole action.
                    execution.EndReason = CoopRoutineEndReason.EntryReturned;
                    _finishedBuffer.Add(pair.Key);
                }

                continue;
            }

            // Bind the menu this action opened, once, so UntilMenuClose has something to watch.
            if (execution.ReservationPolicy == CoopReservationPolicy.UntilMenuClose &&
                execution.Menu == null)
            {
                object? menu = CoopMenuContracts.FindActiveMenuFor(execution.GlobalSurface);
                if (menu != null)
                {
                    execution.Menu = menu;
                    _surfaces.AttachMenu(execution.GlobalSurface, execution.Slot, menu);
                }
                else if (now - execution.CreatedAt > MenuObservationWindowSeconds)
                {
                    execution.EndReason = CoopRoutineEndReason.EntryReturned;
                    _finishedBuffer.Add(pair.Key);
                }

                continue;
            }

            if (execution.Adapter.IsCompleted(execution))
            {
                execution.EndReason = execution.ReservationPolicy switch
                {
                    CoopReservationPolicy.UntilStateExit => CoopRoutineEndReason.StateExited,
                    CoopReservationPolicy.UntilCallback => execution.CallbackWasCancellation
                        ? CoopRoutineEndReason.Cancelled
                        : CoopRoutineEndReason.CallbackFired,
                    CoopReservationPolicy.UntilMenuClose => CoopRoutineEndReason.MenuClosed,
                    _ => CoopRoutineEndReason.EntryReturned
                };

                _finishedBuffer.Add(pair.Key);
                continue;
            }

            // Recovery net only: a signal that never arrives must not hold the object forever.
            if (now - execution.CreatedAt >= FallbackTimeoutSeconds)
            {
                execution.EndReason = CoopRoutineEndReason.TimeoutFallback;
                _finishedBuffer.Add(pair.Key);
                continue;
            }

            _context.Reservations.Refresh(
                execution.Interaction,
                execution.Slot,
                execution.ReservationKind);
        }

        for (int index = 0; index < _finishedBuffer.Count; index++)
        {
            CloseExecution(_finishedBuffer[index]);
        }

        _finishedBuffer.Clear();
    }

    private void CloseExecution(CoopExecutionKey key)
    {
        if (!_executions.TryGetValue(key, out CoopRoutineExecution execution))
        {
            return;
        }

        _executions.Remove(key);
        execution.Completed = true;

        _context.Reservations.Release(
            execution.Interaction,
            execution.Slot,
            execution.ReservationKind);

        if (execution.GlobalSurface != CoopGlobalSurface.None)
        {
            _surfaces.Release(
                execution.GlobalSurface,
                execution.Slot,
                execution.EndReason.ToString());
        }

        if (execution.EndReason == CoopRoutineEndReason.TimeoutFallback)
        {
            _context.Log.LogWarning(
                "[BF-WORK] EXECUTION_TIMEOUT id=" +
                execution.ExecutionId.ToString(CultureInfo.InvariantCulture) +
                " adapter=" + execution.Adapter.AdapterId +
                " policy=" + execution.ReservationPolicy +
                " behavior=released-as-recovery");
        }
        else
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-WORK] EXECUTION_CLOSE id=" +
                execution.ExecutionId.ToString(CultureInfo.InvariantCulture) +
                " reason=" + execution.EndReason);
        }
    }

    /// <summary>Tells the ownership feature to mark a target as busy for the refused player.</summary>
    private void PublishBusyOwnership(object interaction, CoopPlayerSlot holder)
    {
        if (holder == CoopPlayerSlot.None)
        {
            return;
        }

        if (_context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.MarkOwnership(interaction, holder, "busy-target");
        }
    }

    /// <summary>
    /// Decides how this concrete routine may be shared and takes the durable reservation.
    /// Returning false refuses the stock dispatch for this player without touching the other.
    /// </summary>
    private static bool WorkPrefix(object __instance, object[] __args, out WorkCallState __state)
    {
        __state = WorkCallState.Inactive;

        CoopBaseWorkFeature? active = _active;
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
            // Fail-closed: an owner we cannot classify keeps stock behaviour.
            return true;
        }

        ICoopRoutineAdapter? adapter = active._registry.Resolve(interaction!.GetType());

        if (adapter != null && adapter.Classification == CoopRoutineClassification.ProgressionStock)
        {
            active._progressionPassthrough++;
            return true;
        }

        CoopRoutineContext context = new(interaction!, owner!, slot, active._surfaces);

        if (adapter != null && !adapter.CanBegin(context))
        {
            // A global surface is held by the other player. Refuse entry, name the holder, and let
            // this player keep walking with their own prompt intact.
            active._serializedRefusals++;

            CoopPlayerSlot surfaceHolder = active._surfaces.GetHolder(adapter.GlobalSurface);
            OperationalLog.Throttled(
                active._context.Log,
                "work-surface:" + adapter.GlobalSurface,
                "[BF-WORK] SURFACE_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " surface=" + adapter.GlobalSurface +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(surfaceHolder) +
                " behavior=wait-for-other-player");

            active.PublishBusyOwnership(interaction!, surfaceHolder);
            return false;
        }

        CoopReservationKind kind;
        CoopReservationPolicy policy;

        if (adapter != null)
        {
            kind = adapter.ReservationKind;
            policy = adapter.ReservationPolicy;

            if (adapter.Classification == CoopRoutineClassification.ConcurrentLocal)
            {
                // Nothing to reserve: both players may run this freely.
                active._concurrentGrants++;
                return true;
            }
        }
        else
        {
            // Unknown type: defer to the game's own answer. When it says several players may
            // interact, treat it as concurrent; otherwise give it an exclusive entry gate.
            if (ReadCanMultiplePlayersInteract(interaction!))
            {
                active._concurrentGrants++;
                return true;
            }

            kind = CoopReservationKind.Interact;
            policy = CoopReservationPolicy.EntryOnly;
        }

        if (kind == CoopReservationKind.None)
        {
            return true;
        }

        if (!active._context.Reservations.TryAcquire(interaction, owner, slot, kind, policy))
        {
            active._serializedRefusals++;

            active._context.Reservations.TryGetHolder(
                interaction,
                out CoopPlayerSlot holder,
                out CoopReservationKind holderKind);

            OperationalLog.Throttled(
                active._context.Log,
                "work-busy:" + kind,
                "[BF-WORK] TARGET_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(holder) +
                " kind=" + holderKind +
                " target=" + CoopInteractionContracts.DescribeInteraction(interaction) +
                " behavior=wait-for-other-player");

            return false;
        }

        // A family bound to a global surface also claims that surface, so a different object of the
        // same family cannot be opened by the other player.
        CoopGlobalSurface surface = adapter?.GlobalSurface ?? CoopGlobalSurface.None;
        if (surface != CoopGlobalSurface.None &&
            !active._surfaces.TryAcquire(surface, owner, slot, interaction))
        {
            active._context.Reservations.Release(interaction, slot, kind);
            active._serializedRefusals++;
            return false;
        }

        active._exclusiveGrants++;

        OperationalLog.Detail(
            active._context.Log,
            "[BF-WORK] BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " adapter=" + (adapter?.AdapterId ?? "fallback") +
            " kind=" + kind + " policy=" + policy +
            " surface=" + surface +
            " target=" + CoopInteractionContracts.DescribeInteraction(interaction));

        __state = new WorkCallState(interaction, owner, slot, kind, policy, surface, adapter);
        return true;
    }

    /// <summary>
    /// Single completion edge for the entry call.
    ///
    /// EntryOnly is released here. A durable policy instead registers an execution, whose real end
    /// signal — state exit, callback or menu close — is observed in <see cref="Tick"/>. The lease is
    /// only a recovery net behind that.
    /// </summary>
    private static Exception? WorkFinalizer(Exception? __exception, WorkCallState __state)
    {
        if (!__state.Active)
        {
            return __exception;
        }

        CoopBaseWorkFeature? active = _active;
        if (active == null)
        {
            return __exception;
        }

        if (__exception != null || __state.Policy == CoopReservationPolicy.EntryOnly)
        {
            active.ReleaseImmediate(__state, __exception != null
                ? CoopRoutineEndReason.Cancelled
                : CoopRoutineEndReason.EntryReturned);
            return __exception;
        }

        active.RegisterExecution(__state);
        return __exception;
    }

    /// <summary>Releases everything the entry call took, without going through the registry.</summary>
    private void ReleaseImmediate(WorkCallState state, CoopRoutineEndReason reason)
    {
        _context.Reservations.Release(state.Interaction, state.Slot, state.Kind);

        if (state.Surface != CoopGlobalSurface.None)
        {
            _surfaces.Release(state.Surface, state.Slot, reason.ToString());
        }
    }

    /// <summary>
    /// Starts tracking a durable action. The state the interaction moved the player into is not
    /// known yet — the stock body has only just returned — so it is captured on the next tick.
    /// </summary>
    private void RegisterExecution(WorkCallState state)
    {
        if (state.Adapter == null || state.Interaction == null || state.Owner == null)
        {
            ReleaseImmediate(state, CoopRoutineEndReason.EntryReturned);
            return;
        }

        int targetId = UnityLiveness.GetObjectId(state.Interaction);
        CoopExecutionKey key = new(targetId, state.Slot);

        CoopRoutineExecution execution = new(
            ++_executionIds,
            state.Adapter,
            state.Interaction,
            targetId,
            state.Owner,
            state.Slot,
            state.Kind,
            state.Policy,
            state.Surface,
            CoopPlayerContracts.ReadCurrentStateName(state.Owner),
            Time.unscaledTime);

        _executions[key] = execution;
        state.Adapter.OnStarted(execution);

        OperationalLog.Detail(
            _context.Log,
            "[BF-WORK] EXECUTION_OPEN id=" +
            execution.ExecutionId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(state.Slot) +
            " policy=" + state.Policy);
    }

    private static bool ReadCanMultiplePlayersInteract(object interaction)
    {
        return CoopInteractionContracts.ReadCanMultiplePlayersInteract(interaction);
    }

    /// <summary>Recovery hook: reservations whose target died are orphans.</summary>
    /// <summary>Recovery hook: durable executions whose target, owner or generation died.</summary>
    internal int ValidateRuntimeState()
    {
        int invalid = 0;

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            if (pair.Value.IsStale)
            {
                invalid++;
            }
        }

        return invalid + _surfaces.CountInvalid();
    }

    /// <summary>Recovery hook: close every stale execution through the normal exit path.</summary>
    internal int ReleaseInvalidState()
    {
        _finishedBuffer.Clear();

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            if (pair.Value.IsStale)
            {
                pair.Value.EndReason = CoopRoutineEndReason.Recovery;
                _finishedBuffer.Add(pair.Key);
            }
        }

        int released = _finishedBuffer.Count;
        for (int index = 0; index < _finishedBuffer.Count; index++)
        {
            CloseExecution(_finishedBuffer[index]);
        }

        _finishedBuffer.Clear();
        return released + _surfaces.Tick();
    }

    private readonly struct WorkCallState
    {
        internal static WorkCallState Inactive => default;

        internal WorkCallState(
            object? interaction,
            object? owner,
            CoopPlayerSlot slot,
            CoopReservationKind kind,
            CoopReservationPolicy policy,
            CoopGlobalSurface surface,
            ICoopRoutineAdapter? adapter)
        {
            Interaction = interaction;
            Owner = owner;
            Slot = slot;
            Kind = kind;
            Policy = policy;
            Surface = surface;
            Adapter = adapter;
            Active = true;
        }

        internal object? Interaction { get; }
        internal object? Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal CoopReservationKind Kind { get; }
        internal CoopReservationPolicy Policy { get; }
        internal CoopGlobalSurface Surface { get; }
        internal ICoopRoutineAdapter? Adapter { get; }
        internal bool Active { get; }
    }
}
