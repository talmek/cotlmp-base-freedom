using System;
using System.Collections.Generic;
using COTLMP.BaseFreedom.Followers;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>How a routine interaction may be shared between the two players.</summary>
internal enum CoopRoutineClassification
{
    /// <summary>Both players may run it at the same time on different objects and on the same one.</summary>
    ConcurrentLocal = 0,

    /// <summary>Both may run it, but never on the same object at the same time.</summary>
    ExclusiveReservation = 1,

    /// <summary>Opens a global singleton surface; entry is serialized, selection stays independent.</summary>
    SerializedGlobal = 2,

    /// <summary>Quest, ritual, tutorial or progression. Always the stock path.</summary>
    ProgressionStock = 3,

    /// <summary>The type does not exist in the installed game version.</summary>
    UnsupportedVersionContract = 4
}

/// <summary>
/// One family of routine interactions that share a base type, an entry method and a lifecycle.
///
/// Adapters are matched against the concrete <c>Interaction</c> subclass, not against an arbitrary
/// substring of a class name, and the resolution is cached per type so a match costs one dictionary
/// lookup after the first sighting.
/// </summary>
internal interface ICoopRoutineAdapter
{
    /// <summary>Global singleton surface this family opens, if any.</summary>
    CoopGlobalSurface GlobalSurface { get; }

    /// <summary>Called once the stock entry returned and the execution was registered.</summary>
    void OnStarted(CoopRoutineExecution execution);

    /// <summary>True when the evidence for this policy says the action finished.</summary>
    bool IsCompleted(CoopRoutineExecution execution);

    /// <summary>Short id used in logs and in the contracts document.</summary>
    string AdapterId { get; }

    CoopRoutineClassification Classification { get; }

    CoopReservationKind ReservationKind { get; }

    CoopReservationPolicy ReservationPolicy { get; }

    /// <summary>True when this adapter owns the given concrete interaction type.</summary>
    bool CanHandle(Type interactionType);

    /// <summary>
    /// Last gate before the stock body runs. Returning false leaves the stock path untouched for
    /// this attempt, which is the fail-closed default.
    /// </summary>
    bool CanBegin(CoopRoutineContext context);
}

/// <summary>
/// Base adapter matching a fixed set of concrete type names taken from the decompiled game. Type
/// names are compared once per type and cached by the registry.
/// </summary>
internal abstract class CoopRoutineAdapterBase : ICoopRoutineAdapter
{
    private readonly HashSet<string> _typeNames;

    protected CoopRoutineAdapterBase(params string[] typeNames)
    {
        _typeNames = new HashSet<string>(typeNames, StringComparer.Ordinal);
    }

    public abstract string AdapterId { get; }

    public abstract CoopRoutineClassification Classification { get; }

    public abstract CoopReservationKind ReservationKind { get; }

    public virtual CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilStateExit;

    public virtual CoopGlobalSurface GlobalSurface => CoopGlobalSurface.None;

    public bool CanHandle(Type interactionType)
    {
        return _typeNames.Contains(interactionType.Name);
    }

    public virtual bool CanBegin(CoopRoutineContext context)
    {
        // A family bound to a global singleton surface may only begin when that surface is free.
        return GlobalSurface == CoopGlobalSurface.None ||
            !context.Surfaces.IsHeldByOther(GlobalSurface, context.Slot);
    }

    public virtual void OnStarted(CoopRoutineExecution execution)
    {
    }

    /// <summary>
    /// Default completion evidence per policy. Each concrete signal is captured by
    /// <see cref="CoopBaseWorkFeature"/> and only interpreted here.
    /// </summary>
    public virtual bool IsCompleted(CoopRoutineExecution execution)
    {
        switch (execution.ReservationPolicy)
        {
            case CoopReservationPolicy.EntryOnly:
                return true;

            case CoopReservationPolicy.UntilStateExit:
                // The action moved the player into a state; the action is over when they leave it.
                // Until that state has actually been observed the execution is still starting up.
                return execution.ActionStateObserved &&
                    !string.Equals(
                        CoopPlayerContracts.ReadCurrentStateName(execution.Owner),
                        execution.ActionPlayerState,
                        StringComparison.Ordinal);

            case CoopReservationPolicy.UntilCallback:
                return execution.CallbackFired;

            case CoopReservationPolicy.UntilMenuClose:
                // A menu was bound: the action ends when it stops being an active component.
                return execution.Menu != null && !UnityLiveness.IsActiveComponent(execution.Menu);

            case CoopReservationPolicy.LeaseWithRefresh:
                return false;

            default:
                return true;
        }
    }
}

/// <summary>
/// Resource nodes and crops. Consuming one removes it, so two players must never take the same node,
/// but different nodes are fully concurrent.
/// </summary>
internal sealed class HarvestRoutineAdapter : CoopRoutineAdapterBase
{
    internal HarvestRoutineAdapter()
        : base(
            "Interaction_Berries",
            "Interaction_HarvestMeat",
            "Interaction_FarmCropGrower",
            "Interaction_CollectResourceChest",
            "Interaction_CollectedResources",
            "Interaction_DigUpStump",
            "Interaction_MineRock",
            "Interaction_TreeChop",
            "Interaction_Fishing",
            "Interaction_FishingHole",
            "Interaction_CatchRat",
            "Interaction_CatchSpider",
            "Interaction_CatchFireFly")
    {
    }

    public override string AdapterId => "harvest";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Harvest;
}

/// <summary>Loose items and drops on the ground.</summary>
internal sealed class PickupRoutineAdapter : CoopRoutineAdapterBase
{
    internal PickupRoutineAdapter()
        : base(
            "Interaction_PickUp",
            "Interaction_HeartPickupBase",
            "Interaction_DropOffItem",
            "Interaction_DepositInventoryItem",
            "Interaction_DepositFlowers",
            "Interaction_KeyPiece",
            "Interaction_KeyPieceDungeon")
    {
    }

    public override string AdapterId => "pickup";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Harvest;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;
}

/// <summary>
/// Cleaning and disposal. Each of these consumes the target's state, so the same mess or corpse
/// cannot be handled twice, but two different ones are concurrent.
/// </summary>
internal sealed class CleaningRoutineAdapter : CoopRoutineAdapterBase
{
    internal CleaningRoutineAdapter()
        : base(
            "Interaction_Poop",
            "Interaction_Vomit",
            "Interaction_DaycareClean",
            "Interaction_ClearToxicWaste",
            "Interaction_Extinguish",
            "Interaction_ExtinguishFollower",
            "Interaction_CompostBin",
            "Interaction_CompostBinDeadBody")
    {
    }

    public override string AdapterId => "cleaning";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Maintenance;
}

/// <summary>Devotion and offering collection.</summary>
internal sealed class DevotionRoutineAdapter : CoopRoutineAdapterBase
{
    internal DevotionRoutineAdapter()
        : base(
            "Interaction_CollectDevotion",
            "Interaction_DonationBox",
            "Interaction_DepositWitnessEyes")
    {
    }

    public override string AdapterId => "devotion";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Harvest;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;
}

/// <summary>Follower care that consumes the follower's condition.</summary>
internal sealed class FollowerCareRoutineAdapter : CoopRoutineAdapterBase
{
    internal FollowerCareRoutineAdapter()
        : base(
            "Interaction_HealingBay",
            "Interaction_HealingStatue",
            "Interaction_BreakUpFight",
            "Interaction_FollowerInSpiderWeb",
            "Interaction_Bed")
    {
    }

    public override string AdapterId => "follower-care";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Maintenance;
}

/// <summary>Graves and body disposal.</summary>
internal sealed class BurialRoutineAdapter : CoopRoutineAdapterBase
{
    internal BurialRoutineAdapter()
        : base(
            "Interaction_DigGrave",
            "Interaction_DropBody",
            "Interaction_DepositFollower",
            "Interaction_DepositFollowerPlant",
            "Interaction_ConsumeFollower")
    {
    }

    public override string AdapterId => "burial";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Maintenance;
}

/// <summary>
/// Crafting stations. These open a global menu, so entry is serialized: the second player keeps
/// moving and keeps their own prompt, but does not enter the menu until the first leaves it.
/// </summary>
internal sealed class StationRoutineAdapter : CoopRoutineAdapterBase
{
    internal StationRoutineAdapter()
        : base(
            "Interaction_Refinery",
            "Interaction_Kitchen",
            "Interaction_FollowerKitchen",
            "Interaction_Cook",
            "Interaction_Cauldron",
            "Interaction_CookedFoodSilo",
            "Interaction_AddFuel",
            "Interaction_Apothecary",
            "Interaction_DLCFurnace",
            "Interaction_DLCProximityFurnace",
            "Interaction_ChangeTool")
    {
    }

    public override string AdapterId => "station";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.SerializedGlobal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Station;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilMenuClose;

    public override CoopGlobalSurface GlobalSurface => CoopGlobalSurface.StationMenu;
}

/// <summary>Storage. Opening it is a global menu, so the same serialization applies.</summary>
internal sealed class ContainerRoutineAdapter : CoopRoutineAdapterBase
{
    internal ContainerRoutineAdapter()
        : base(
            "Interaction_Chest",
            "Interaction_FoodStorage",
            "Interaction_ChestBossRoom",
            "Interaction_JalalasBag")
    {
    }

    public override string AdapterId => "container";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.SerializedGlobal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Container;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilMenuClose;

    public override CoopGlobalSurface GlobalSurface => CoopGlobalSurface.ContainerMenu;
}

/// <summary>
/// Helping with a construction site. The site accumulates progress, so both players contributing to
/// the same site is desirable — but only one may hold the interaction at a time.
/// </summary>
internal sealed class ConstructionAssistanceAdapter : CoopRoutineAdapterBase
{
    internal ConstructionAssistanceAdapter()
        : base(
            "Interaction_Builder",
            "Interaction_FixBridge",
            "Interaction_FlockadePiece",
            "Interaction_FlockadeMultiplePieces",
            "Interaction_FlockadePieceCollection")
    {
    }

    public override string AdapterId => "construction-assist";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Interact;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;
}

/// <summary>Job assignment boards. Global UI, so serialized.</summary>
internal sealed class JobAssignmentAdapter : CoopRoutineAdapterBase
{
    internal JobAssignmentAdapter()
        : base(
            "Interaction_JobAssign",
            "Interaction_JobBoard",
            "Interaction_DwellingAssign",
            "Interaction_BackToWork",
            "Interaction_Daycare")
    {
    }

    public override string AdapterId => "job-assignment";

    public override CoopGlobalSurface GlobalSurface => CoopGlobalSurface.JobAssignmentMenu;

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.SerializedGlobal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Station;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilMenuClose;
}

/// <summary>
/// Doors, teleporters and anything that moves a player between areas. Both players may use them
/// freely; the transition boundary already handles the consequences.
/// </summary>
internal sealed class TraversalRoutineAdapter : CoopRoutineAdapterBase
{
    internal TraversalRoutineAdapter()
        : base(
            "Interaction_BaseDoor",
            "Interaction_BiomeDoor",
            "Interaction_BaseTeleporter",
            "Interaction_Elevator",
            "Interaction_GoToScene",
            "Interaction_EntrySignPost")
    {
    }

    public override string AdapterId => "traversal";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ConcurrentLocal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Inspect;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;
}

/// <summary>
/// Progression: quests, rituals, sermons, tutorials, unlocks and story beats. These are never
/// treated as routine work and always take the stock path unchanged.
/// </summary>
internal sealed class ProgressionStockAdapter : CoopRoutineAdapterBase
{
    internal ProgressionStockAdapter()
        : base(
            "Interaction_AltarEvents",
            "Interaction_IntroKneelAltar",
            "Interaction_FinalBossAltar",
            "Interaction_BloodSacrafice",
            "Interaction_DeathCatRitual",
            "Interaction_ConfessionBooth",
            "Interaction_DoctrineStone",
            "Interaction_CrownShrine",
            "Interaction_CrownShrineSherpa",
            "Interaction_CrownStatue",
            "Interaction_DemonSummoner",
            "Interaction_BossPortal",
            "Interaction_DungeonPortal",
            "Interaction_HubBossDoor",
            "Interaction_FollowerSinNPC",
            "Interaction_BaalRescue",
            "Interaction_AwaitRecruit",
            "Interaction_FirstFreeFollower",
            "Interaction_LegendaryWeaponSelect",
            "Interaction_LegendaryWeaponPlinth")
    {
    }

    public override string AdapterId => "progression-stock";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ProgressionStock;

    public override CoopReservationKind ReservationKind => CoopReservationKind.None;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;

    /// <summary>Progression never runs through the cooperative path.</summary>
    public override bool CanBegin(CoopRoutineContext context)
    {
        return false;
    }
}

/// <summary>
/// Resolves an adapter for a concrete interaction type, caching the answer per type.
///
/// An interaction with no adapter falls back to the game's own
/// <c>Interaction.CanMultiplePlayersInteract</c>: when the game says several players may interact,
/// it is treated as concurrent; otherwise it is given an exclusive entry reservation. That keeps a
/// type this registry has never seen safe without needing an entry for all 280 of them.
/// </summary>
internal sealed class CoopRoutineRegistry
{
    private readonly List<ICoopRoutineAdapter> _adapters = new();
    private readonly Dictionary<Type, ICoopRoutineAdapter?> _resolved = new();

    internal CoopRoutineRegistry()
    {
        _adapters.Add(new ProgressionStockAdapter());
        _adapters.Add(new HarvestRoutineAdapter());
        _adapters.Add(new PickupRoutineAdapter());
        _adapters.Add(new CleaningRoutineAdapter());
        _adapters.Add(new DevotionRoutineAdapter());
        _adapters.Add(new FollowerCareRoutineAdapter());
        _adapters.Add(new BurialRoutineAdapter());
        _adapters.Add(new StationRoutineAdapter());
        _adapters.Add(new ContainerRoutineAdapter());
        _adapters.Add(new ConstructionAssistanceAdapter());
        _adapters.Add(new JobAssignmentAdapter());
        _adapters.Add(new TraversalRoutineAdapter());
    }

    internal int AdapterCount => _adapters.Count;

    /// <summary>One dictionary lookup after the first sighting of a type.</summary>
    internal ICoopRoutineAdapter? Resolve(Type interactionType)
    {
        if (_resolved.TryGetValue(interactionType, out ICoopRoutineAdapter? cached))
        {
            return cached;
        }

        ICoopRoutineAdapter? match = null;
        for (int index = 0; index < _adapters.Count; index++)
        {
            if (_adapters[index].CanHandle(interactionType))
            {
                match = _adapters[index];
                break;
            }
        }

        _resolved[interactionType] = match;
        return match;
    }

    internal void Clear()
    {
        _resolved.Clear();
    }
}
