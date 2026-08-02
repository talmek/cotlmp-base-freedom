using System;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// What a reservation is for. Two reservations of different kinds on the same object may coexist
/// when <see cref="CoopReservationConflictPolicy"/> says so.
/// </summary>
internal enum CoopReservationKind
{
    None = 0,

    /// <summary>Atomic entry gate around a stock interaction dispatch.</summary>
    Interact = 1,

    /// <summary>Consuming a resource node, crop or drop.</summary>
    Harvest = 2,

    /// <summary>Repositioning an existing building.</summary>
    MoveBuilding = 3,

    /// <summary>Placing a new building at a spot.</summary>
    PlaceBuilding = 4,

    /// <summary>Operating a station (refinery, kitchen, cauldron).</summary>
    Station = 5,

    /// <summary>Opening or emptying a container.</summary>
    Container = 6,

    /// <summary>Issuing a command to a follower.</summary>
    FollowerCommand = 7,

    /// <summary>Cleaning, burial and care routines that consume the target's state.</summary>
    Maintenance = 8,

    /// <summary>Read-only look at an object. Never conflicts with anything.</summary>
    Inspect = 9
}

/// <summary>
/// How long a reservation should be held.
///
/// The entry gate is deliberately different from a durable hold: <see cref="CoopPromptFeature"/>
/// only needs to stop two simultaneous dispatches of the same stock call, while a work adapter or a
/// builder session must hold the object for as long as its action is really running.
/// </summary>
internal enum CoopReservationPolicy
{
    /// <summary>Released as soon as the stock entry point returns. Sub-second.</summary>
    EntryOnly = 0,

    /// <summary>Held until the owning interaction reports it closed.</summary>
    UntilInteractionClose = 1,

    /// <summary>Held until the player leaves the state the action put them in.</summary>
    UntilStateExit = 2,

    /// <summary>Held until an explicit completion callback fires.</summary>
    UntilCallback = 3,

    /// <summary>Held until the menu the action opened is closed.</summary>
    UntilMenuClose = 4,

    /// <summary>Held on a lease the owner must keep refreshing.</summary>
    LeaseWithRefresh = 5
}

/// <summary>
/// The single, testable definition of which reservation kinds may coexist on one object.
///
/// Before 0.17.0 the rule lived implicitly in the reservation store, which held one record per
/// target and therefore refused every second kind regardless of whether it actually conflicted.
/// The matrix is symmetric and total: every pair has an explicit answer.
/// </summary>
internal static class CoopReservationConflictPolicy
{
    /// <summary>Default lease length per policy, in seconds.</summary>
    internal static float DefaultLeaseSeconds(CoopReservationPolicy policy)
    {
        return policy switch
        {
            CoopReservationPolicy.EntryOnly => 2.0f,
            CoopReservationPolicy.UntilInteractionClose => 30.0f,
            CoopReservationPolicy.UntilStateExit => 30.0f,
            CoopReservationPolicy.UntilCallback => 45.0f,
            CoopReservationPolicy.UntilMenuClose => 120.0f,
            CoopReservationPolicy.LeaseWithRefresh => 8.0f,
            _ => 8.0f
        };
    }

    /// <summary>
    /// True when <paramref name="incoming"/> may be taken by one player while
    /// <paramref name="existing"/> is held by the other on the same object.
    ///
    /// Same kind is always a conflict: that is the whole point of a reservation. Inspect never
    /// conflicts. Everything else is decided pairwise below.
    /// </summary>
    internal static bool CanCoexist(CoopReservationKind existing, CoopReservationKind incoming)
    {
        if (existing == CoopReservationKind.None || incoming == CoopReservationKind.None)
        {
            return true;
        }

        // Two players doing the same thing to the same object is exactly what must be prevented.
        if (existing == incoming)
        {
            return false;
        }

        // Looking at something never takes it away from anyone.
        if (existing == CoopReservationKind.Inspect || incoming == CoopReservationKind.Inspect)
        {
            return true;
        }

        // Normalise the pair so the matrix only needs one direction.
        CoopReservationKind low = existing < incoming ? existing : incoming;
        CoopReservationKind high = existing < incoming ? incoming : existing;

        return (low, high) switch
        {
            // The entry gate is momentary but still guards a real dispatch: anything durable on the
            // same object must not be entered by the other player mid-flight.
            (CoopReservationKind.Interact, CoopReservationKind.Harvest) => false,
            (CoopReservationKind.Interact, CoopReservationKind.MoveBuilding) => false,
            (CoopReservationKind.Interact, CoopReservationKind.PlaceBuilding) => false,
            (CoopReservationKind.Interact, CoopReservationKind.Station) => false,
            (CoopReservationKind.Interact, CoopReservationKind.Container) => false,
            (CoopReservationKind.Interact, CoopReservationKind.FollowerCommand) => false,
            (CoopReservationKind.Interact, CoopReservationKind.Maintenance) => false,

            // Moving and placing both write the same building's transform and save entry.
            (CoopReservationKind.MoveBuilding, CoopReservationKind.PlaceBuilding) => false,

            // A building being moved must not simultaneously be operated or emptied.
            (CoopReservationKind.MoveBuilding, CoopReservationKind.Station) => false,
            (CoopReservationKind.MoveBuilding, CoopReservationKind.Container) => false,
            (CoopReservationKind.PlaceBuilding, CoopReservationKind.Station) => false,
            (CoopReservationKind.PlaceBuilding, CoopReservationKind.Container) => false,

            // A station's output slot and its container are the same storage.
            (CoopReservationKind.Station, CoopReservationKind.Container) => false,

            // Harvesting consumes the node; nothing else may consume or move it at the same time.
            (CoopReservationKind.Harvest, CoopReservationKind.MoveBuilding) => false,
            (CoopReservationKind.Harvest, CoopReservationKind.PlaceBuilding) => false,
            (CoopReservationKind.Harvest, CoopReservationKind.Station) => false,
            (CoopReservationKind.Harvest, CoopReservationKind.Container) => false,
            (CoopReservationKind.Harvest, CoopReservationKind.Maintenance) => false,

            // Maintenance consumes the target's state (corpse, mess, illness).
            (CoopReservationKind.MoveBuilding, CoopReservationKind.Maintenance) => false,
            (CoopReservationKind.PlaceBuilding, CoopReservationKind.Maintenance) => false,
            (CoopReservationKind.Station, CoopReservationKind.Maintenance) => false,
            (CoopReservationKind.Container, CoopReservationKind.Maintenance) => false,

            // A follower being commanded may still be the subject of unrelated world work by the
            // other player; the command targets the follower, the work targets the object.
            (CoopReservationKind.Harvest, CoopReservationKind.FollowerCommand) => true,
            (CoopReservationKind.MoveBuilding, CoopReservationKind.FollowerCommand) => true,
            (CoopReservationKind.PlaceBuilding, CoopReservationKind.FollowerCommand) => true,
            (CoopReservationKind.Station, CoopReservationKind.FollowerCommand) => true,
            (CoopReservationKind.Container, CoopReservationKind.FollowerCommand) => true,
            (CoopReservationKind.FollowerCommand, CoopReservationKind.Maintenance) => true,

            // Fail closed: an unlisted pair is treated as conflicting until it is classified.
            _ => false
        };
    }
}
