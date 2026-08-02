using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// What a reservation is for. Two reservations of different kinds on the same object do not
/// conflict, which is what lets one player read an object while the other prepares a move.
/// </summary>
internal enum CoopReservationKind
{
    None = 0,
    Interact = 1,
    Harvest = 2,
    MoveBuilding = 3,
    PlaceBuilding = 4,
    Station = 5,
    Container = 6,
    FollowerCommand = 7
}

/// <summary>
/// Central authority for objects the two players must not consume simultaneously.
///
/// Every durable piece of gameplay state in the expansion records its scene generation, so a
/// reservation taken before a transition can never gate an object in the next scene. Reservations
/// also expire on their own, which keeps a dropped release (an exception, a destroyed object, a
/// stock path that never called back) from locking an object for the rest of the session.
///
/// Nothing here allocates per frame: the store is a dictionary keyed by instance id, expiry sweeps
/// reuse a preallocated id buffer, and there is no LINQ on any path.
/// </summary>
internal sealed class CoopInteractionReservationService
{
    private const float DefaultLeaseSeconds = 8.0f;
    private const float SweepIntervalSeconds = 1.0f;

    private readonly ManualLogSource _log;
    private readonly Dictionary<int, Reservation> _reservations = new();
    private readonly List<int> _expiredBuffer = new(8);

    private float _nextSweepAt;

    internal CoopInteractionReservationService(ManualLogSource log)
    {
        _log = log;
    }

    internal int ActiveCount => _reservations.Count;

    /// <summary>
    /// Takes the object for <paramref name="owner"/>. Succeeds when the object is free, when the
    /// same owner already holds it for the same kind (the lease is refreshed), or when the existing
    /// holder is stale. Fails closed: an unusable target or an unknown owner is never granted.
    /// </summary>
    internal bool TryAcquire(
        object? target,
        object? owner,
        CoopPlayerSlot slot,
        CoopReservationKind kind,
        float leaseSeconds = DefaultLeaseSeconds)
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

        if (_reservations.TryGetValue(targetId, out Reservation existing))
        {
            if (IsStale(existing, now))
            {
                _reservations.Remove(targetId);
            }
            else if (existing.Slot == slot && existing.Kind == kind)
            {
                _reservations[targetId] = existing.WithExpiry(now + leaseSeconds);
                return true;
            }
            else if (existing.Kind == kind)
            {
                // Same exclusive action, different owner.
                return false;
            }
            else
            {
                // Different kinds are allowed to coexist, but only one record fits per object, so
                // the incumbent keeps it and the newcomer falls back to the stock path.
                return false;
            }
        }

        _reservations[targetId] = new Reservation(
            targetId,
            target!,
            owner!,
            slot,
            kind,
            FollowerSceneGeneration.Current,
            now,
            now + leaseSeconds);

        OperationalLog.Detail(
            _log,
            "[BF-RESERVATION] ACQUIRED target=" + UnityLiveness.Describe(target) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " kind=" + kind);

        return true;
    }

    /// <summary>Extends the lease of a reservation the caller already holds.</summary>
    internal bool Refresh(
        object? target,
        CoopPlayerSlot slot,
        CoopReservationKind kind,
        float leaseSeconds = DefaultLeaseSeconds)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0 || !_reservations.TryGetValue(targetId, out Reservation existing))
        {
            return false;
        }

        if (existing.Slot != slot || existing.Kind != kind)
        {
            return false;
        }

        float now = Time.unscaledTime;
        if (IsStale(existing, now))
        {
            _reservations.Remove(targetId);
            return false;
        }

        _reservations[targetId] = existing.WithExpiry(now + leaseSeconds);
        return true;
    }

    /// <summary>
    /// Releases a reservation. Safe to call more than once and safe to call from a finalizer after
    /// the stock body threw, which is how a reservation avoids getting stuck.
    /// </summary>
    internal bool Release(object? target, CoopPlayerSlot slot, CoopReservationKind kind)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0 || !_reservations.TryGetValue(targetId, out Reservation existing))
        {
            return false;
        }

        if (existing.Slot != slot || existing.Kind != kind)
        {
            return false;
        }

        _reservations.Remove(targetId);

        OperationalLog.Detail(
            _log,
            "[BF-RESERVATION] RELEASED target=" + UnityLiveness.Describe(target) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " kind=" + kind);

        return true;
    }

    internal int ReleaseAllForOwner(CoopPlayerSlot slot, string reason)
    {
        if (slot == CoopPlayerSlot.None || _reservations.Count == 0)
        {
            return 0;
        }

        _expiredBuffer.Clear();
        foreach (KeyValuePair<int, Reservation> pair in _reservations)
        {
            if (pair.Value.Slot == slot)
            {
                _expiredBuffer.Add(pair.Key);
            }
        }

        return RemoveBuffered("owner:" + CoopPlayerRegistry.DescribeSlot(slot) + ":" + reason);
    }

    /// <summary>
    /// Drops everything taken in an earlier scene generation. Called from the transition boundary
    /// while the outgoing objects may still exist, and again once the new scene is running.
    /// </summary>
    internal int ReleaseAllForScene(string reason)
    {
        if (_reservations.Count == 0)
        {
            return 0;
        }

        int currentGeneration = FollowerSceneGeneration.Current;

        _expiredBuffer.Clear();
        foreach (KeyValuePair<int, Reservation> pair in _reservations)
        {
            if (pair.Value.Generation != currentGeneration)
            {
                _expiredBuffer.Add(pair.Key);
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
            "[BF-RESERVATION] RELEASED_ALL count=" +
            count.ToString(CultureInfo.InvariantCulture) +
            " reason=" + Text.Sanitize(reason));

        return count;
    }

    /// <summary>
    /// True when the object is currently held by the other player for the same exclusive action.
    /// Used to show a discreet "occupied" hint rather than to silently do nothing.
    /// </summary>
    internal bool IsReservedByOther(object? target, CoopPlayerSlot slot, CoopReservationKind kind)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0 || !_reservations.TryGetValue(targetId, out Reservation existing))
        {
            return false;
        }

        if (IsStale(existing, Time.unscaledTime))
        {
            return false;
        }

        return existing.Slot != slot && existing.Kind == kind;
    }

    internal bool TryGetHolder(object? target, out CoopPlayerSlot slot, out CoopReservationKind kind)
    {
        slot = CoopPlayerSlot.None;
        kind = CoopReservationKind.None;

        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0 || !_reservations.TryGetValue(targetId, out Reservation existing))
        {
            return false;
        }

        if (IsStale(existing, Time.unscaledTime))
        {
            return false;
        }

        slot = existing.Slot;
        kind = existing.Kind;
        return true;
    }

    /// <summary>
    /// Low-rate sweep for leases that expired, targets that were destroyed and records from a
    /// previous scene generation. Runs once a second rather than every frame.
    /// </summary>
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

        _expiredBuffer.Clear();
        foreach (KeyValuePair<int, Reservation> pair in _reservations)
        {
            if (IsStale(pair.Value, now))
            {
                _expiredBuffer.Add(pair.Key);
            }
        }

        RemoveBuffered("expired-or-destroyed");
    }

    private int RemoveBuffered(string reason)
    {
        int removed = 0;
        for (int index = 0; index < _expiredBuffer.Count; index++)
        {
            if (_reservations.Remove(_expiredBuffer[index]))
            {
                removed++;
            }
        }

        _expiredBuffer.Clear();

        if (removed > 0)
        {
            OperationalLog.Detail(
                _log,
                "[BF-RESERVATION] SWEPT count=" +
                removed.ToString(CultureInfo.InvariantCulture) +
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

    private readonly struct Reservation
    {
        internal Reservation(
            int targetId,
            object target,
            object owner,
            CoopPlayerSlot slot,
            CoopReservationKind kind,
            int generation,
            float createdAt,
            float expiresAt)
        {
            TargetId = targetId;
            Target = target;
            Owner = owner;
            Slot = slot;
            Kind = kind;
            Generation = generation;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
        }

        internal int TargetId { get; }
        internal object Target { get; }
        internal object Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal CoopReservationKind Kind { get; }
        internal int Generation { get; }
        internal float CreatedAt { get; }
        internal float ExpiresAt { get; }

        internal Reservation WithExpiry(float expiresAt)
        {
            return new Reservation(
                TargetId,
                Target,
                Owner,
                Slot,
                Kind,
                Generation,
                CreatedAt,
                expiresAt);
        }
    }
}
