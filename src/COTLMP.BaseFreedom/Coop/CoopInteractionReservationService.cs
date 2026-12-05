using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Central authority for objects the two players must not consume simultaneously.
///
/// Keyed by <c>(targetId, kind)</c> rather than by target alone, so reservations of compatible
/// kinds coexist on one object exactly as <see cref="CoopReservationConflictPolicy"/> defines. The
/// previous single-record-per-target store silently refused every second kind.
///
/// Every record carries the scene generation it was taken in. Leases expire, destroyed targets are
/// swept, and the transition boundary drops the outgoing generation explicitly rather than waiting
/// for the periodic sweep.
///
/// Nothing here allocates per frame: the store is a dictionary, sweeps reuse a preallocated key
/// buffer, and there is no LINQ on any path.
/// </summary>
internal sealed class CoopInteractionReservationService
{
    private const float SweepIntervalSeconds = 1.0f;

    private readonly ManualLogSource _log;
    private readonly Dictionary<ReservationKey, Reservation> _reservations = new();
    private readonly List<ReservationKey> _keyBuffer = new(8);

    private float _nextSweepAt;

    internal CoopInteractionReservationService(ManualLogSource log)
    {
        _log = log;
    }

    internal int ActiveCount => _reservations.Count;

    /// <summary>
    /// Takes the object for <paramref name="owner"/> under <paramref name="kind"/>.
    ///
    /// Succeeds when no conflicting reservation is held by the other player, or when this owner
    /// already holds this exact kind (the lease is refreshed). Fails closed: an unusable target, an
    /// unknown owner or an unclassified conflict pair is never granted.
    /// </summary>
    internal bool TryAcquire(
        object? target,
        object? owner,
        CoopPlayerSlot slot,
        CoopReservationKind kind,
        CoopReservationPolicy policy = CoopReservationPolicy.LeaseWithRefresh,
        float leaseSeconds = 0.0f)
    {
        if (kind == CoopReservationKind.None ||
            slot == CoopPlayerSlot.None ||
            !UnityLiveness.IsAlive(target) ||
            !UnityLiveness.IsAlive(owner))
        {
            return false;
        }

        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return false;
        }

        float now = Time.unscaledTime;
        float lease = leaseSeconds > 0.0f
            ? leaseSeconds
            : CoopReservationConflictPolicy.DefaultLeaseSeconds(policy);

        ReservationKey key = new(targetId, kind);

        if (_reservations.TryGetValue(key, out Reservation existing))
        {
            if (IsStale(existing, now))
            {
                _reservations.Remove(key);
            }
            else if (existing.Slot == slot)
            {
                // Same owner re-entering: refresh rather than fail.
                _reservations[key] = existing.WithExpiry(now + lease);
                return true;
            }
            else
            {
                // Same kind, other owner. That is the conflict this service exists for.
                return false;
            }
        }

        // Check every other kind currently held on this target by the other player.
        if (HasConflictingHold(targetId, slot, kind, now))
        {
            return false;
        }

        _reservations[key] = new Reservation(
            target!,
            owner!,
            slot,
            kind,
            policy,
            FollowerSceneGeneration.Current,
            now,
            now + lease);

        OperationalLog.Detail(
            _log,
            "[BF-RESERVATION] ACQUIRED target=" + UnityLiveness.Describe(target) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " kind=" + kind + " policy=" + policy);

        return true;
    }

    /// <summary>
    /// True when another player holds a kind on this target that cannot coexist with
    /// <paramref name="kind"/>. Scans only the small set of kinds, not the whole store.
    /// </summary>
    private bool HasConflictingHold(
        int targetId,
        CoopPlayerSlot slot,
        CoopReservationKind kind,
        float now)
    {
        for (int candidate = 1; candidate <= (int)CoopReservationKind.Inspect; candidate++)
        {
            CoopReservationKind other = (CoopReservationKind)candidate;
            if (other == kind)
            {
                continue;
            }

            if (!_reservations.TryGetValue(new ReservationKey(targetId, other), out Reservation held))
            {
                continue;
            }

            if (IsStale(held, now) || held.Slot == slot)
            {
                continue;
            }

            if (!CoopReservationConflictPolicy.CanCoexist(other, kind))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Extends a lease the caller already holds.</summary>
    internal bool Refresh(
        object? target,
        CoopPlayerSlot slot,
        CoopReservationKind kind,
        float leaseSeconds = 0.0f)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return false;
        }

        ReservationKey key = new(targetId, kind);
        if (!_reservations.TryGetValue(key, out Reservation existing) || existing.Slot != slot)
        {
            return false;
        }

        float now = Time.unscaledTime;
        if (IsStale(existing, now))
        {
            _reservations.Remove(key);
            return false;
        }

        float lease = leaseSeconds > 0.0f
            ? leaseSeconds
            : CoopReservationConflictPolicy.DefaultLeaseSeconds(existing.Policy);

        _reservations[key] = existing.WithExpiry(now + lease);
        return true;
    }

    /// <summary>
    /// Releases one reservation. Safe to call twice and safe to call from a finalizer after the
    /// stock body threw, which is what stops a reservation from being stranded.
    /// </summary>
    internal bool Release(object? target, CoopPlayerSlot slot, CoopReservationKind kind)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return false;
        }

        ReservationKey key = new(targetId, kind);
        if (!_reservations.TryGetValue(key, out Reservation existing) || existing.Slot != slot)
        {
            return false;
        }

        _reservations.Remove(key);

        OperationalLog.Detail(
            _log,
            "[BF-RESERVATION] RELEASED target=" + UnityLiveness.Describe(target) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) + " kind=" + kind);

        return true;
    }

    internal int ReleaseAllForOwner(CoopPlayerSlot slot, string reason)
    {
        if (slot == CoopPlayerSlot.None || _reservations.Count == 0)
        {
            return 0;
        }

        _keyBuffer.Clear();
        foreach (KeyValuePair<ReservationKey, Reservation> pair in _reservations)
        {
            if (pair.Value.Slot == slot)
            {
                _keyBuffer.Add(pair.Key);
            }
        }

        return RemoveBuffered("owner:" + CoopPlayerRegistry.DescribeSlot(slot) + ":" + reason);
    }

    /// <summary>
    /// Releases every reservation taken in <paramref name="generation"/>.
    ///
    /// The transition boundary calls this with the generation that is going away, <b>before</b>
    /// <see cref="FollowerSceneGeneration.Advance"/> runs. The previous implementation compared
    /// against the current generation, so at that moment nothing matched and the outgoing
    /// reservations survived until the one-second sweep noticed them.
    /// </summary>
    internal int ReleaseGeneration(int generation, string reason)
    {
        if (_reservations.Count == 0)
        {
            return 0;
        }

        _keyBuffer.Clear();
        foreach (KeyValuePair<ReservationKey, Reservation> pair in _reservations)
        {
            if (pair.Value.Generation == generation)
            {
                _keyBuffer.Add(pair.Key);
            }
        }

        return RemoveBuffered("generation:" + generation.ToString(CultureInfo.InvariantCulture) + ":" + reason);
    }

    /// <summary>
    /// Transition boundary helper: no reservation may cross a scene, so everything goes. Logged
    /// with a count so the export can show the boundary actually cleared.
    /// </summary>
    internal int ReleaseAllForTransition(string reason)
    {
        int released = ReleaseAll("transition:" + reason);

        if (released > 0)
        {
            _log.LogInfo(
                "[BF-RESERVATION] TRANSITION_CLEARED released=" +
                released.ToString(CultureInfo.InvariantCulture) +
                " remaining=" + _reservations.Count.ToString(CultureInfo.InvariantCulture));
        }

        return released;
    }

    /// <summary>Kept for callers that only want stale generations dropped.</summary>
    internal int ReleaseAllForScene(string reason)
    {
        if (_reservations.Count == 0)
        {
            return 0;
        }

        int current = FollowerSceneGeneration.Current;

        _keyBuffer.Clear();
        foreach (KeyValuePair<ReservationKey, Reservation> pair in _reservations)
        {
            if (pair.Value.Generation != current)
            {
                _keyBuffer.Add(pair.Key);
            }
        }

        return RemoveBuffered("scene:" + reason);
    }

    internal int ReleaseAll(string reason)
    {
        int count = _reservations.Count;
        if (count == 0)
        {
            return 0;
        }

        _reservations.Clear();

        OperationalLog.Detail(
            _log,
            "[BF-RESERVATION] RELEASED_ALL count=" + count.ToString(CultureInfo.InvariantCulture) +
            " reason=" + Text.Sanitize(reason));

        return count;
    }

    /// <summary>
    /// True when the object is held by the other player under a kind that conflicts with
    /// <paramref name="kind"/>. Used to show a discreet "busy" hint rather than silently doing
    /// nothing.
    /// </summary>
    internal bool IsReservedByOther(object? target, CoopPlayerSlot slot, CoopReservationKind kind)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return false;
        }

        float now = Time.unscaledTime;

        if (_reservations.TryGetValue(new ReservationKey(targetId, kind), out Reservation same) &&
            !IsStale(same, now) &&
            same.Slot != slot)
        {
            return true;
        }

        return HasConflictingHold(targetId, slot, kind, now);
    }

    /// <summary>Which player holds any conflicting kind on the target, for the busy hint.</summary>
    internal bool TryGetHolder(object? target, out CoopPlayerSlot slot, out CoopReservationKind kind)
    {
        slot = CoopPlayerSlot.None;
        kind = CoopReservationKind.None;

        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return false;
        }

        float now = Time.unscaledTime;

        for (int candidate = 1; candidate <= (int)CoopReservationKind.Inspect; candidate++)
        {
            CoopReservationKind other = (CoopReservationKind)candidate;
            if (_reservations.TryGetValue(new ReservationKey(targetId, other), out Reservation held) &&
                !IsStale(held, now))
            {
                slot = held.Slot;
                kind = held.Kind;
                return true;
            }
        }

        return false;
    }

    /// <summary>Low-rate sweep for expired leases, destroyed targets and stale generations.</summary>
    internal void Tick()
    {
        if (_reservations.Count == 0)
        {
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextSweepAt)
        {
            return;
        }

        _nextSweepAt = now + SweepIntervalSeconds;

        _keyBuffer.Clear();
        foreach (KeyValuePair<ReservationKey, Reservation> pair in _reservations)
        {
            if (IsStale(pair.Value, now))
            {
                _keyBuffer.Add(pair.Key);
            }
        }

        RemoveBuffered("expired-or-destroyed");
    }

    private int RemoveBuffered(string reason)
    {
        int removed = 0;
        for (int index = 0; index < _keyBuffer.Count; index++)
        {
            if (_reservations.Remove(_keyBuffer[index]))
            {
                removed++;
            }
        }

        _keyBuffer.Clear();

        if (removed > 0)
        {
            OperationalLog.Detail(
                _log,
                "[BF-RESERVATION] SWEPT count=" + removed.ToString(CultureInfo.InvariantCulture) +
                " reason=" + Text.Sanitize(reason));
        }

        return removed;
    }

    private static bool IsStale(Reservation reservation, float now)
    {
        return now >= reservation.ExpiresAt ||
            !FollowerSceneGeneration.IsCurrent(reservation.Generation) ||
            !UnityLiveness.IsAlive(reservation.Target) ||
            !UnityLiveness.IsAlive(reservation.Owner);
    }

    /// <summary>Composite key so several compatible kinds can be held on one object.</summary>
    private readonly struct ReservationKey : IEquatable<ReservationKey>
    {
        internal ReservationKey(int targetId, CoopReservationKind kind)
        {
            TargetId = targetId;
            Kind = kind;
        }

        internal int TargetId { get; }
        internal CoopReservationKind Kind { get; }

        public bool Equals(ReservationKey other)
        {
            return TargetId == other.TargetId && Kind == other.Kind;
        }

        public override bool Equals(object? obj)
        {
            return obj is ReservationKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (TargetId * 397) ^ (int)Kind;
            }
        }
    }

    private readonly struct Reservation
    {
        internal Reservation(
            object target,
            object owner,
            CoopPlayerSlot slot,
            CoopReservationKind kind,
            CoopReservationPolicy policy,
            int generation,
            float createdAt,
            float expiresAt)
        {
            Target = target;
            Owner = owner;
            Slot = slot;
            Kind = kind;
            Policy = policy;
            Generation = generation;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
        }

        internal object Target { get; }
        internal object Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal CoopReservationKind Kind { get; }
        internal CoopReservationPolicy Policy { get; }
        internal int Generation { get; }
        internal float CreatedAt { get; }
        internal float ExpiresAt { get; }

        internal Reservation WithExpiry(float expiresAt)
        {
            return new Reservation(
                Target, Owner, Slot, Kind, Policy, Generation, CreatedAt, expiresAt);
        }
    }
}
