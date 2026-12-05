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
    // Observation windows are per family now: how long an interaction takes to move the player or
    // to instantiate its menu depends on the interaction, so each adapter declares its own.

    /// <summary>Recovery net for an end signal that never arrives. Never the intended path.</summary>
    private const float FallbackTimeoutSeconds = 180.0f;

    private static CoopBaseWorkFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;
    private readonly CoopRoutineRegistry _registry = new();
    private readonly CoopGlobalSurfaceCoordinator _surfaces;
    private readonly Dictionary<CoopExecutionKey, CoopRoutineExecution> _executions = new(4);
    private readonly List<CoopExecutionKey> _finishedBuffer = new(4);

    /// <summary>
    /// Reusable menu-id snapshots. The entry prefix runs on every interaction of both players, so it
    /// must not allocate a list each time; a snapshot is rented here and returned when the menu is
    /// bound or the execution ends.
    /// </summary>
    private readonly Stack<List<int>> _snapshotPool = new(4);

    /// <summary>Menu instance id → the player whose execution owns it.</summary>
    private readonly Dictionary<int, CoopPlayerSlot> _menuOwners = new(4);
    private readonly List<int> _menuIdBuffer = new(4);

    private int _executionIds;
    private bool _callbackPublisherBound;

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

        // Real publisher for UntilCallback. Without it the policy would have no end signal at all,
        // so the family that uses it is only enabled when this patch is in place.
        MethodInfo? selectorHide = CoopInteractionContracts.ItemSelectorHideCompletedMethod;
        if (selectorHide != null)
        {
            try
            {
                _context.Harmony.Patch(
                    selectorHide,
                    postfix: new HarmonyMethod(
                        typeof(CoopBaseWorkFeature),
                        nameof(ItemSelectorHideCompleted)));
                _callbackPublisherBound = true;
            }
            catch (Exception exception)
            {
                _context.Log.LogWarning(
                    "[BF-WORK] CALLBACK_PUBLISHER_FAILED error=" +
                    BfText.Sanitize(BfText.Unwrap(exception).Message) +
                    " behavior=item-selector-falls-back-to-menu-close");
            }
        }
        else
        {
            _context.Log.LogWarning(
                "[BF-WORK] CALLBACK_PUBLISHER_MISSING contract=UIItemSelectorOverlayController " +
                "behavior=item-selector-falls-back-to-menu-close");
        }

        _context.Log.LogInfo(
            "[BF-WORK] STARTED adapters=" +
            _registry.AdapterCount.ToString(CultureInfo.InvariantCulture) +
            " fallback=CanMultiplePlayersInteract " +
            "classes=concurrent/exclusive/serialized/progression maxOwners=2 " +
            "callbackPublisher=" + BfText.Bool(_callbackPublisherBound));
    }

    public void Dispose()
    {
        ReleaseForSceneTransition();
        _registry.Clear();
        _menuOwners.Clear();
        _menuIdBuffer.Clear();
        _snapshotPool.Clear();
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

    /// <summary>
    /// Closes every durable execution through the normal exit path, inside the boundary, so the new
    /// generation starts with zero executions rather than waiting for the next tick to notice.
    /// </summary>
    public void ReleaseForSceneTransition()
    {
        _menuOwners.Clear();
        CoopMenuContracts.ReleaseForSceneTransition();

        if (_executions.Count == 0)
        {
            return;
        }

        _finishedBuffer.Clear();
        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            pair.Value.EndReason = CoopRoutineEndReason.SceneTransition;
            _finishedBuffer.Add(pair.Key);
        }

        int closed = _finishedBuffer.Count;
        for (int index = 0; index < _finishedBuffer.Count; index++)
        {
            CloseExecution(_finishedBuffer[index]);
        }

        _finishedBuffer.Clear();
        _executions.Clear();

        if (closed > 0)
        {
            _context.Log.LogInfo(
                "[BF-WORK] EXECUTIONS_CLEARED count=" +
                closed.ToString(CultureInfo.InvariantCulture) +
                " reason=scene-transition");
        }

        // The per-type adapter cache is kept: a Type does not change across scenes.
    }

    internal int ActiveExecutionCount => _executions.Count;

    /// <summary>
    /// Observes the real end signal of every durable execution.
    ///
    /// This is what replaced the 30/45/120 second leases: the reservation now lives exactly as long
    /// as the evidence says the action does. The lease behind it is a recovery net for a signal that
    /// never arrives, not the lifecycle.
    /// </summary>
    public void Tick()
    {
        // Surfaces are ticked by the runtime context, so BuildCatalog keeps being released even
        // when this feature is disabled.
        if (CoopMenuContracts.PendingFallbackNotice != null)
        {
            _context.Log.LogWarning(
                "[BF-WORK] MENU_CONTRACT_FALLBACK match=" + CoopMenuContracts.DrainFallbackNotice() +
                " behavior=fragment-match reason=exact-controller-not-found");
        }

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

            // Compare the current state against the one captured in the prefix. The action's own
            // state is whatever the interaction moved the player into, and only a state this
            // family declares — or any state, for families that declare none — counts as that.
            if (execution.ReservationPolicy == CoopReservationPolicy.UntilStateExit &&
                !execution.ActionStateObserved)
            {
                string? current = CoopPlayerContracts.ReadCurrentStateName(execution.Owner);
                if (current != null &&
                    !string.Equals(current, execution.InitialPlayerState, StringComparison.Ordinal) &&
                    execution.Adapter.AcceptsActionState(current))
                {
                    execution.ActionPlayerState = current;
                    execution.ActionStateObserved = true;
                }
                else if (now - execution.EntryStartedAt > execution.Adapter.ObservationWindowSeconds)
                {
                    // Either the interaction finishes inside its entry call — which this family may
                    // declare — or it never moved the player at all. Both mean there is nothing
                    // left to wait for, so the object is handed back instead of being held.
                    if (!execution.Adapter.MayCompleteSynchronously)
                    {
                        OperationalLog.Throttled(
                            _context.Log,
                            "work-nostate:" + execution.Adapter.AdapterId,
                            "[BF-WORK] STATE_NOT_OBSERVED adapter=" + execution.Adapter.AdapterId +
                            " from=" + (execution.InitialPlayerState ?? "unknown") +
                            " window=" +
                            execution.Adapter.ObservationWindowSeconds.ToString(
                                "0.0", CultureInfo.InvariantCulture) +
                            " behavior=released-as-entry-only");
                    }

                    execution.EndReason = CoopRoutineEndReason.EntryReturned;
                    _finishedBuffer.Add(pair.Key);
                }

                continue;
            }

            // Bind the menu this action opened, once, so the policy has something real to watch.
            if (execution.Menu == null &&
                (execution.ReservationPolicy == CoopReservationPolicy.UntilMenuClose ||
                 execution.ReservationPolicy == CoopReservationPolicy.UntilCallback))
            {
                if (!TryBindMenu(execution) &&
                    now - execution.EntryStartedAt > execution.Adapter.ObservationWindowSeconds)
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

        ReturnSnapshot(execution.MenuSnapshot);
        execution.MenuSnapshot = null;

        if (execution.Menu != null)
        {
            _menuOwners.Remove(UnityLiveness.GetObjectId(execution.Menu));
        }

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

    /// <summary>
    /// Binds the menu this execution opened, if one has appeared since the entry prefix.
    ///
    /// The candidate must be absent from the snapshot taken before the stock body ran, must match
    /// the surface's concrete controller set, and must not already belong to the other player's
    /// execution. Returns false while no such menu exists, which keeps the caller waiting inside its
    /// observation window instead of binding somebody else's window.
    /// </summary>
    private bool TryBindMenu(CoopRoutineExecution execution)
    {
        List<int>? snapshot = execution.MenuSnapshot;
        if (snapshot == null)
        {
            return false;
        }

        CoopGlobalSurface surface = execution.GlobalSurface != CoopGlobalSurface.None
            ? execution.GlobalSurface
            : CoopGlobalSurface.ContainerMenu;

        object? menu = CoopMenuContracts.FindNewMenuFor(surface, snapshot, execution.Owner);
        if (menu == null)
        {
            return false;
        }

        int menuId = UnityLiveness.GetObjectId(menu);
        if (_menuOwners.TryGetValue(menuId, out CoopPlayerSlot existing) &&
            existing != execution.Slot)
        {
            // Already claimed by the other player's execution: never take it over.
            return false;
        }

        _menuOwners[menuId] = execution.Slot;
        execution.Menu = menu;

        ReturnSnapshot(snapshot);
        execution.MenuSnapshot = null;

        if (execution.GlobalSurface != CoopGlobalSurface.None)
        {
            _surfaces.AttachMenu(execution.GlobalSurface, execution.Slot, menu);
        }

        if (_context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.PublishUiOwnership(
                menu,
                execution.Slot,
                execution.Adapter.AdapterId,
                "work");
        }

        OperationalLog.Detail(
            _context.Log,
            "[BF-WORK] MENU_BOUND id=" +
            execution.ExecutionId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(execution.Slot) +
            " menu=" + menu.GetType().Name +
            " resolution=snapshot-delta");

        return true;
    }

    /// <summary>
    /// Terminal edge of the item selector overlay, published by the patch below.
    ///
    /// This is the concrete publisher behind <c>UntilCallback</c>: the overlay fires
    /// <c>OnItemChosen</c> or <c>OnCancel</c> and then completes its hide, at which point the
    /// execution that owns that overlay instance is closed. The lookup is by menu instance, so no
    /// per-frame scan of the execution table is involved.
    /// </summary>
    private void PublishMenuCallback(object menu, bool wasCancellation)
    {
        int menuId = UnityLiveness.GetObjectId(menu);
        if (menuId == 0 || !_menuOwners.TryGetValue(menuId, out CoopPlayerSlot slot))
        {
            return;
        }

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            CoopRoutineExecution execution = pair.Value;
            if (execution.Slot != slot || !ReferenceEquals(execution.Menu, menu))
            {
                continue;
            }

            execution.CallbackFired = true;
            execution.CallbackWasCancellation = wasCancellation;
            execution.LastProgressAt = Time.unscaledTime;

            OperationalLog.Detail(
                _context.Log,
                "[BF-WORK] CALLBACK id=" +
                execution.ExecutionId.ToString(CultureInfo.InvariantCulture) +
                " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " cancelled=" + BfText.Bool(wasCancellation));
            return;
        }
    }

    /// <summary>
    /// Publisher patch for the item selector overlay. <c>OnHideCompleted</c> is the overlay's own
    /// terminal edge — it fires <c>OnCancel</c> there and then destroys itself — so it is the one
    /// point where both the chosen and the cancelled outcome are already decided.
    /// </summary>
    private static void ItemSelectorHideCompleted(object __instance)
    {
        CoopBaseWorkFeature? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        bool cancelled = CoopInteractionContracts.ReadSelectorDidCancel(__instance);
        active.PublishMenuCallback(__instance, cancelled);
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
            indicators!.ShowBusyHint(interaction, holder, "busy-target");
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

            if (policy == CoopReservationPolicy.UntilCallback && !active._callbackPublisherBound)
            {
                // Without the publisher there would be no end signal, so the execution would sit on
                // the recovery timeout. Watching the overlay itself is the honest fallback.
                policy = CoopReservationPolicy.UntilMenuClose;
            }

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

        // Everything below has to be read BEFORE the stock body runs: afterwards the interaction has
        // already changed the player's state and already shown its menu, so neither could be told
        // apart from what was there before.
        string? preInteractionState = policy == CoopReservationPolicy.UntilStateExit
            ? CoopPlayerContracts.ReadCurrentStateName(owner)
            : null;

        List<int>? snapshot = null;
        if (policy == CoopReservationPolicy.UntilMenuClose ||
            policy == CoopReservationPolicy.UntilCallback)
        {
            snapshot = active.RentSnapshot();
            CoopMenuContracts.CaptureSnapshot(
                surface != CoopGlobalSurface.None ? surface : CoopGlobalSurface.ContainerMenu,
                snapshot);
        }

        __state = new WorkCallState(
            interaction,
            owner,
            slot,
            kind,
            policy,
            surface,
            adapter,
            preInteractionState,
            snapshot,
            Time.unscaledTime);
        return true;
    }

    private List<int> RentSnapshot()
    {
        if (_snapshotPool.Count > 0)
        {
            List<int> pooled = _snapshotPool.Pop();
            pooled.Clear();
            return pooled;
        }

        return new List<int>(4);
    }

    private void ReturnSnapshot(List<int>? snapshot)
    {
        if (snapshot == null || _snapshotPool.Count >= 8)
        {
            return;
        }

        snapshot.Clear();
        _snapshotPool.Push(snapshot);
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

    /// <summary>
    /// Undoes only what the refused entry call itself took.
    ///
    /// The surviving execution keeps its own reservation and surface, so neither is released here:
    /// both calls asked for the same <c>(target, kind)</c> and the same surface, and the holder is
    /// unchanged. Only the snapshot this call rented goes back to the pool.
    /// </summary>
    private void ReleaseDuplicateEntry(WorkCallState state, CoopRoutineExecution existing)
    {
        ReturnSnapshot(state.MenuSnapshot);

        if (state.Surface != CoopGlobalSurface.None &&
            _surfaces.GetHolder(state.Surface) != existing.Slot)
        {
            // Only if the refused call is what put a different holder on the surface.
            _surfaces.Release(state.Surface, state.Slot, "duplicate-execution");
        }
    }

    /// <summary>Releases everything the entry call took, without going through the registry.</summary>
    private void ReleaseImmediate(WorkCallState state, CoopRoutineEndReason reason)
    {
        _context.Reservations.Release(state.Interaction, state.Slot, state.Kind);

        if (state.Surface != CoopGlobalSurface.None)
        {
            _surfaces.Release(state.Surface, state.Slot, reason.ToString());
        }

        ReturnSnapshot(state.MenuSnapshot);
    }

    /// <summary>
    /// Starts tracking a durable action.
    ///
    /// The state carried here is the one read in the prefix, before the stock body ran. The state
    /// the interaction moved the player <em>into</em> is observed afterwards, in <see cref="Tick"/>,
    /// by comparing against it.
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

        if (_executions.TryGetValue(key, out CoopRoutineExecution? existing))
        {
            float check = Time.unscaledTime;

            if (!IsExecutionInvalid(existing, check))
            {
                // The same player already has a live durable action on this object. Overwriting the
                // record would leak its reservation, surface, menu ownership and pooled snapshot,
                // so the new entry is refused and the existing lifecycle is left intact.
                OperationalLog.Throttled(
                    _context.Log,
                    "work-duplicate:" + state.Adapter.AdapterId,
                    "[BF-WORK] DUPLICATE_EXECUTION_REFUSED id=" +
                    existing.ExecutionId.ToString(CultureInfo.InvariantCulture) +
                    " owner=" + CoopPlayerRegistry.DescribeSlot(state.Slot) +
                    " adapter=" + state.Adapter.AdapterId +
                    " behavior=existing-execution-preserved");

                ReleaseDuplicateEntry(state, existing);
                return;
            }

            // The old one is genuinely finished or broken: close it properly first, so its tokens
            // are released once and by their owner, and only then take the slot.
            existing.EndReason = CoopRoutineEndReason.Recovery;
            CloseExecution(key);

            OperationalLog.Detail(
                _context.Log,
                "[BF-WORK] STALE_EXECUTION_REPLACED id=" +
                existing.ExecutionId.ToString(CultureInfo.InvariantCulture) +
                " owner=" + CoopPlayerRegistry.DescribeSlot(state.Slot));
        }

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
            state.PreInteractionPlayerState,
            Time.unscaledTime)
        {
            MenuSnapshot = state.MenuSnapshot,
            EntryStartedAt = state.EntryStartedAt
        };

        _executions[key] = execution;
        state.Adapter.OnStarted(execution);

        // Menus opened synchronously inside OnInteract — the item selector families do exactly
        // this — are already visible, so bind them now rather than waiting a frame.
        if (execution.Menu == null && execution.MenuSnapshot != null)
        {
            TryBindMenu(execution);
        }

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

    /// <summary>
    /// Recovery hook. An execution is invalid when it is stale, when its evidence never arrived
    /// inside the window its own adapter declares, when the menu it was watching is already gone,
    /// when it holds a surface it no longer matches, or when its reservation has disappeared from
    /// under it.
    /// </summary>
    internal int ValidateRuntimeState()
    {
        int invalid = 0;
        float now = Time.unscaledTime;

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            if (IsExecutionInvalid(pair.Value, now))
            {
                invalid++;
            }
        }

        return invalid + _surfaces.CountInvalid() + CountOrphanMenuOwners();
    }

    /// <summary>
    /// Everything the normal tick would not repair on its own. The observation windows are
    /// multiplied here, so recovery only reports what the tick has already given up on.
    /// </summary>
    private bool IsExecutionInvalid(CoopRoutineExecution execution, float now)
    {
        if (execution.IsStale)
        {
            return true;
        }

        float grace = execution.Adapter.ObservationWindowSeconds * 4.0f;

        // UntilStateExit whose action state was never observed well past its window.
        if (execution.ReservationPolicy == CoopReservationPolicy.UntilStateExit &&
            !execution.ActionStateObserved &&
            now - execution.EntryStartedAt > grace)
        {
            return true;
        }

        // UntilMenuClose / UntilCallback whose menu never appeared.
        if (execution.Menu == null &&
            (execution.ReservationPolicy == CoopReservationPolicy.UntilMenuClose ||
             execution.ReservationPolicy == CoopReservationPolicy.UntilCallback) &&
            now - execution.EntryStartedAt > grace)
        {
            return true;
        }

        // A menu that is already closed but still attached to a live execution.
        if (execution.Menu != null && !UnityLiveness.IsActiveComponent(execution.Menu))
        {
            return true;
        }

        // A menu claimed by the other player must never stay attached to this execution.
        if (execution.Menu != null &&
            _menuOwners.TryGetValue(UnityLiveness.GetObjectId(execution.Menu), out CoopPlayerSlot owner) &&
            owner != execution.Slot)
        {
            return true;
        }

        // A global execution that no longer holds its surface, or holds it for the wrong player.
        if (execution.GlobalSurface != CoopGlobalSurface.None &&
            _surfaces.GetHolder(execution.GlobalSurface) != execution.Slot)
        {
            return true;
        }

        // An execution whose reservation has gone: nothing is protecting the object any more.
        _context.Reservations.TryGetHolder(
            execution.Interaction,
            out CoopPlayerSlot holder,
            out _);

        return holder != execution.Slot;
    }

    /// <summary>Menu ownership records left behind by a menu that no longer exists.</summary>
    private int CountOrphanMenuOwners()
    {
        if (_menuOwners.Count == 0)
        {
            return 0;
        }

        int orphans = 0;
        foreach (KeyValuePair<int, CoopPlayerSlot> pair in _menuOwners)
        {
            bool referenced = false;
            foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> execution in _executions)
            {
                if (execution.Value.Menu != null &&
                    UnityLiveness.GetObjectId(execution.Value.Menu) == pair.Key)
                {
                    referenced = true;
                    break;
                }
            }

            if (!referenced)
            {
                orphans++;
            }
        }

        return orphans;
    }

    /// <summary>
    /// Recovery hook: close every invalid execution through the normal exit path, so reservations,
    /// surfaces, menu ownership and snapshots are all released the same way a healthy end releases
    /// them. A healthy execution is left running.
    /// </summary>
    internal int ReleaseInvalidState()
    {
        _finishedBuffer.Clear();
        float now = Time.unscaledTime;

        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            if (IsExecutionInvalid(pair.Value, now))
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

        released += PruneOrphanMenuOwners();
        return released + _surfaces.ReleaseExpired();
    }

    private int PruneOrphanMenuOwners()
    {
        if (_menuOwners.Count == 0)
        {
            return 0;
        }

        _menuIdBuffer.Clear();

        foreach (KeyValuePair<int, CoopPlayerSlot> pair in _menuOwners)
        {
            bool referenced = false;
            foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> execution in _executions)
            {
                if (execution.Value.Menu != null &&
                    UnityLiveness.GetObjectId(execution.Value.Menu) == pair.Key)
                {
                    referenced = true;
                    break;
                }
            }

            if (!referenced)
            {
                _menuIdBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _menuIdBuffer.Count; index++)
        {
            _menuOwners.Remove(_menuIdBuffer[index]);
        }

        int removed = _menuIdBuffer.Count;
        _menuIdBuffer.Clear();
        return removed;
    }

    /// <summary>
    /// Manual emergency release: closes every execution through the normal exit path, so no object
    /// stays reserved and no surface stays held. Nothing here cancels a stock action — an execution
    /// is only Base Freedom's record of one — so a menu the player is legitimately using stays open
    /// and simply stops being serialized against the other player.
    /// </summary>
    internal int ForceReleaseForManualRecovery()
    {
        if (_executions.Count == 0)
        {
            return PruneOrphanMenuOwners();
        }

        _finishedBuffer.Clear();
        foreach (KeyValuePair<CoopExecutionKey, CoopRoutineExecution> pair in _executions)
        {
            pair.Value.EndReason = CoopRoutineEndReason.Recovery;
            _finishedBuffer.Add(pair.Key);
        }

        int released = _finishedBuffer.Count;
        for (int index = 0; index < _finishedBuffer.Count; index++)
        {
            CloseExecution(_finishedBuffer[index]);
        }

        _finishedBuffer.Clear();
        return released + PruneOrphanMenuOwners();
    }

    internal int MenuOwnerCount => _menuOwners.Count;

    internal bool CallbackPublisherBound => _callbackPublisherBound;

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
            ICoopRoutineAdapter? adapter,
            string? preInteractionPlayerState,
            List<int>? menuSnapshot,
            float entryStartedAt)
        {
            Interaction = interaction;
            Owner = owner;
            Slot = slot;
            Kind = kind;
            Policy = policy;
            Surface = surface;
            Adapter = adapter;
            PreInteractionPlayerState = preInteractionPlayerState;
            MenuSnapshot = menuSnapshot;
            EntryStartedAt = entryStartedAt;
            Active = true;
        }

        internal object? Interaction { get; }
        internal object? Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal CoopReservationKind Kind { get; }
        internal CoopReservationPolicy Policy { get; }
        internal CoopGlobalSurface Surface { get; }
        internal ICoopRoutineAdapter? Adapter { get; }

        /// <summary>Player state read in the prefix, before the stock body could change it.</summary>
        internal string? PreInteractionPlayerState { get; }

        /// <summary>Menus of this surface that were already open before the stock body ran.</summary>
        internal List<int>? MenuSnapshot { get; }

        internal float EntryStartedAt { get; }

        internal bool Active { get; }
    }
}
