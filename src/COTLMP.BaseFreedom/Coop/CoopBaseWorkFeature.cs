using System;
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
    private static CoopBaseWorkFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;
    private readonly CoopRoutineRegistry _registry = new();

    private int _concurrentGrants;
    private int _exclusiveGrants;
    private int _serializedRefusals;
    private int _progressionPassthrough;
    private bool _started;

    internal CoopBaseWorkFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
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

    public void Tick()
    {
        // Entirely event driven. Reservation expiry is handled by the reservation service sweep.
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

        if (adapter != null && !adapter.CanBegin(interaction!, owner!, slot))
        {
            return true;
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

        active._exclusiveGrants++;

        OperationalLog.Detail(
            active._context.Log,
            "[BF-WORK] BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " adapter=" + (adapter?.AdapterId ?? "fallback") +
            " kind=" + kind + " policy=" + policy +
            " target=" + CoopInteractionContracts.DescribeInteraction(interaction));

        __state = new WorkCallState(interaction, slot, kind, policy);
        return true;
    }

    /// <summary>
    /// Single completion edge. An EntryOnly reservation is released here; a durable one is left in
    /// place and expires on its own lease or is dropped by the scene boundary, because the action it
    /// guards outlives the stock entry call.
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

        bool releaseNow = __state.Policy == CoopReservationPolicy.EntryOnly || __exception != null;

        if (releaseNow)
        {
            active._context.Reservations.Release(__state.Interaction, __state.Slot, __state.Kind);
        }

        return __exception;
    }

    private static bool ReadCanMultiplePlayersInteract(object interaction)
    {
        return CoopInteractionContracts.ReadCanMultiplePlayersInteract(interaction);
    }

    /// <summary>Recovery hook: reservations whose target died are orphans.</summary>
    internal int ValidateRuntimeState()
    {
        return 0;
    }

    /// <summary>Recovery hook: the reservation sweep owns the actual release.</summary>
    internal int ReleaseInvalidState()
    {
        return _context.Reservations.ReleaseAllForScene("work-recovery");
    }

    private readonly struct WorkCallState
    {
        internal static WorkCallState Inactive => default;

        internal WorkCallState(
            object? interaction,
            CoopPlayerSlot slot,
            CoopReservationKind kind,
            CoopReservationPolicy policy)
        {
            Interaction = interaction;
            Slot = slot;
            Kind = kind;
            Policy = policy;
            Active = true;
        }

        internal object? Interaction { get; }
        internal CoopPlayerSlot Slot { get; }
        internal CoopReservationKind Kind { get; }
        internal CoopReservationPolicy Policy { get; }
        internal bool Active { get; }
    }
}
