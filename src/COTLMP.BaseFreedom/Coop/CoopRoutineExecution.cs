using System;
using System.Collections.Generic;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Why a durable routine execution ended. Timeout is a recovery net, never the intended path.
/// </summary>
internal enum CoopRoutineEndReason
{
    None = 0,
    EntryReturned = 1,
    StateExited = 2,
    CallbackFired = 3,
    MenuClosed = 4,
    Cancelled = 5,
    TargetDestroyed = 6,
    OwnerDestroyed = 7,
    SceneTransition = 8,
    TimeoutFallback = 9,
    Recovery = 10
}

/// <summary>
/// One in-flight routine action, tracked for as long as its policy says it lasts.
///
/// Before 0.18.0 the durable policies were only lease lengths — 30, 45 or 120 seconds — so a
/// reservation outlived its action by however long the player took. This type carries the concrete
/// evidence each policy needs: the player state the action started, the menu it opened, and the
/// callback edge that ends it.
/// </summary>
internal sealed class CoopRoutineExecution
{
    internal CoopRoutineExecution(
        int executionId,
        ICoopRoutineAdapter adapter,
        object interaction,
        int targetId,
        object owner,
        CoopPlayerSlot slot,
        CoopReservationKind reservationKind,
        CoopReservationPolicy reservationPolicy,
        CoopGlobalSurface globalSurface,
        string? initialPlayerState,
        float createdAt)
    {
        ExecutionId = executionId;
        Adapter = adapter;
        Interaction = interaction;
        TargetId = targetId;
        Owner = owner;
        Slot = slot;
        ReservationKind = reservationKind;
        ReservationPolicy = reservationPolicy;
        GlobalSurface = globalSurface;
        InitialPlayerState = initialPlayerState;
        Generation = FollowerSceneGeneration.Current;
        CreatedAt = createdAt;
        LastProgressAt = createdAt;
    }

    internal int ExecutionId { get; }
    internal ICoopRoutineAdapter Adapter { get; }
    internal object Interaction { get; }
    internal int TargetId { get; }
    internal object Owner { get; }
    internal CoopPlayerSlot Slot { get; }
    internal CoopReservationKind ReservationKind { get; }
    internal CoopReservationPolicy ReservationPolicy { get; }
    internal CoopGlobalSurface GlobalSurface { get; }
    internal int Generation { get; }
    internal float CreatedAt { get; }

    /// <summary>
    /// State the player was in immediately <em>before</em> the stock interaction body ran. It is
    /// captured in the entry prefix, because by the time the finalizer runs the interaction has
    /// already changed it and comparing against it would never detect anything.
    /// </summary>
    internal string? InitialPlayerState { get; }

    /// <summary>
    /// Ids of the menus of this surface that were already open when the entry call started. A menu
    /// is only bound to this execution if it is absent from here.
    /// </summary>
    internal List<int>? MenuSnapshot { get; set; }

    /// <summary>Timestamp of the entry prefix, i.e. before the stock body ran.</summary>
    internal float EntryStartedAt { get; set; }

    /// <summary>
    /// State the interaction moved the player into. Captured on the first tick after the entry
    /// returns, because the stock body is what changes it.
    /// </summary>
    internal string? ActionPlayerState { get; set; }

    /// <summary>True once <see cref="ActionPlayerState"/> has been observed at least once.</summary>
    internal bool ActionStateObserved { get; set; }

    /// <summary>Menu instance opened by this action, for <c>UntilMenuClose</c>.</summary>
    internal object? Menu { get; set; }

    /// <summary>True once a completion or cancellation callback has been seen.</summary>
    internal bool CallbackFired { get; set; }

    internal bool CallbackWasCancellation { get; set; }

    internal float LastProgressAt { get; set; }

    internal bool Completed { get; set; }

    internal CoopRoutineEndReason EndReason { get; set; }

    internal bool IsStale =>
        !FollowerSceneGeneration.IsCurrent(Generation) ||
        !UnityLiveness.IsAlive(Interaction) ||
        !UnityLiveness.IsAlive(Owner);
}

/// <summary>Key for the execution registry: one execution per (target, owner) pair.</summary>
internal readonly struct CoopExecutionKey : IEquatable<CoopExecutionKey>
{
    internal CoopExecutionKey(int targetId, CoopPlayerSlot slot)
    {
        TargetId = targetId;
        Slot = slot;
    }

    internal int TargetId { get; }
    internal CoopPlayerSlot Slot { get; }

    public bool Equals(CoopExecutionKey other)
    {
        return TargetId == other.TargetId && Slot == other.Slot;
    }

    public override bool Equals(object? obj)
    {
        return obj is CoopExecutionKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (TargetId * 397) ^ (int)Slot;
        }
    }
}

/// <summary>
/// Context handed to an adapter when it is asked whether an interaction may begin. A struct, so
/// asking costs no allocation.
/// </summary>
internal readonly struct CoopRoutineContext
{
    internal CoopRoutineContext(
        object interaction,
        object owner,
        CoopPlayerSlot slot,
        CoopGlobalSurfaceCoordinator surfaces)
    {
        Interaction = interaction;
        Owner = owner;
        Slot = slot;
        Surfaces = surfaces;
    }

    internal object Interaction { get; }
    internal object Owner { get; }
    internal CoopPlayerSlot Slot { get; }
    internal CoopGlobalSurfaceCoordinator Surfaces { get; }
}
