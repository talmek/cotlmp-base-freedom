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

    /// <summary>
    /// States this family is expected to move the player into. Null means "any state other than the
    /// one they came from". Used so a family whose interaction parks the player in a known state is
    /// not concluded early just because another system changed the state first.
    /// </summary>
    string[]? ExpectedStateNames { get; }

    /// <summary>
    /// How long to keep waiting for the action's own evidence — the state change or the menu —
    /// before concluding the entry call was the whole action. Families driven by a coroutine need
    /// more than families that change state inside <c>OnInteract</c>.
    /// </summary>
    float ObservationWindowSeconds { get; }

    /// <summary>
    /// True when this family legitimately finishes inside the entry call. For such a family a
    /// missing state change is a normal outcome, not a symptom.
    /// </summary>
    bool MayCompleteSynchronously { get; }

    /// <summary>True when the given state is one this family may settle into.</summary>
    bool AcceptsActionState(string stateName);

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

    public virtual string[]? ExpectedStateNames => null;

    public virtual float ObservationWindowSeconds => 1.0f;

    public virtual bool MayCompleteSynchronously => false;

    /// <summary>
    /// True when <paramref name="stateName"/> is a state this family is allowed to settle into.
    /// With no declared contract any state other than the pre-interaction one counts, which is what
    /// the generic families need.
    /// </summary>
    public bool AcceptsActionState(string stateName)
    {
        string[]? expected = ExpectedStateNames;
        if (expected == null)
        {
            return true;
        }

        for (int index = 0; index < expected.Length; index++)
        {
            if (string.Equals(expected[index], stateName, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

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

            case CoopReservationPolicy.LeaseWithRefresh when execution.CallbackFired:
                return true;

            case CoopReservationPolicy.UntilCallback:
                // The callback is the intended edge; a bound menu that has gone away is a second,
                // equally concrete one, so a destroyed overlay cannot strand the reservation.
                return execution.CallbackFired ||
                    (execution.Menu != null && !UnityLiveness.IsActiveComponent(execution.Menu));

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

    /// <summary>
    /// Most nodes are struck rather than entered: <c>Interaction_TreeChop</c> and
    /// <c>Interaction_MineRock</c> never write <c>CURRENT_STATE</c>, and <c>Interaction_Berries</c>
    /// writes <c>Idle</c>. For this family a missing state change is the normal outcome, not a
    /// stuck execution.
    /// </summary>
    public override bool MayCompleteSynchronously => true;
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

    private static readonly string[] CleaningStates =
    {
        "CustomAnimation",
        "CustomAction",
        "TimedAction"
    };

    public override string AdapterId => "cleaning";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Maintenance;

    /// <summary><c>Interaction_Poop</c> parks the player in <c>CustomAnimation</c>.</summary>
    public override string[]? ExpectedStateNames => CleaningStates;

    public override float ObservationWindowSeconds => 1.5f;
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

    public override float ObservationWindowSeconds => 1.5f;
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

    private static readonly string[] BurialStates =
    {
        "CustomAction",
        "CustomAnimation"
    };

    public override string AdapterId => "burial";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Maintenance;

    /// <summary><c>Interaction_DigGrave</c> parks the player in <c>CustomAction</c>.</summary>
    public override string[]? ExpectedStateNames => BurialStates;

    public override float ObservationWindowSeconds => 2.0f;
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
            "Interaction_Cauldron",
            "Interaction_DLCFurnace",
            "Interaction_DLCProximityFurnace")
    {
    }

    public override string AdapterId => "station";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.SerializedGlobal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Station;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilMenuClose;

    public override CoopGlobalSurface GlobalSurface => CoopGlobalSurface.StationMenu;

    /// <summary>The controller is instantiated from a template, which can take a frame or two.</summary>
    public override float ObservationWindowSeconds => 2.0f;
}

/// <summary>
/// Stations that act immediately instead of opening a menu.
///
/// <c>Interaction_Cook</c> and <c>Interaction_Apothecary</c> start a cooking coroutine,
/// <c>Interaction_CookedFoodSilo</c> hands over one item, and <c>Interaction_ChangeTool</c> only
/// writes <c>Inventory.CURRENT_WEAPON</c> — none of them show a <c>UIMenuBase</c>. Giving them the
/// station menu surface would have blocked the other player for an action that opens nothing.
/// </summary>
internal sealed class DirectStationRoutineAdapter : CoopRoutineAdapterBase
{
    internal DirectStationRoutineAdapter()
        : base(
            "Interaction_Cook",
            "Interaction_Apothecary",
            "Interaction_CookedFoodSilo",
            "Interaction_ChangeTool")
    {
    }

    public override string AdapterId => "station-direct";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Station;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;

    public override bool MayCompleteSynchronously => true;
}

/// <summary>
/// Containers that consume the target on entry.
///
/// In this build none of these open a <c>UIMenuBase</c>: <c>Interaction_FoodStorage</c> pulls items
/// through its own world display, <c>Interaction_Chest</c> and <c>Interaction_ChestBossRoom</c> run
/// a reward coroutine, and <c>Interaction_JalalasBag</c> destroys itself. They are therefore an
/// exclusive reservation on the object, not a global menu surface.
/// </summary>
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
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Container;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;

    public override bool MayCompleteSynchronously => true;
}

/// <summary>
/// Deposits and withdrawals driven by the item selector overlay.
///
/// This is the one family with a real completion callback:
/// <c>UIItemSelectorOverlayController</c> exposes <c>OnItemChosen</c> and <c>OnCancel</c>, carries
/// its own <c>playerFarming</c>, and the game keeps a list of overlays — so it is per player, not a
/// global surface. The reservation therefore covers only the target object, and it ends on the
/// overlay's own terminal edge rather than on a lease.
/// </summary>
internal sealed class ItemSelectorRoutineAdapter : CoopRoutineAdapterBase
{
    internal ItemSelectorRoutineAdapter()
        : base(
            "Interaction_SiloSeeder",
            "Interaction_SiloFertilizer",
            "Interaction_Toolshed",
            "Interaction_RanchTrough",
            "Interaction_AddFuel",
            "Interaction_FarmPlotSign")
    {
    }

    public override string AdapterId => "item-selector";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Container;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilCallback;

    public override float ObservationWindowSeconds => 2.0f;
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

/// <summary>
/// Job assignment surfaces. All of these are single scene-wide UI, so entry is serialized.
///
/// <c>Interaction_JobBoard</c> and <c>Interaction_Daycare</c> show a <c>UIMenuBase</c>, whereas
/// <c>Interaction_JobAssign</c> and <c>Interaction_DwellingAssign</c> enable the legacy
/// <c>CanvasMenuList</c> objects; <see cref="CoopMenuContracts"/> resolves both, so a single policy
/// covers the family.
/// </summary>
internal sealed class JobAssignmentAdapter : CoopRoutineAdapterBase
{
    internal JobAssignmentAdapter()
        : base(
            "Interaction_JobAssign",
            "Interaction_JobBoard",
            "Interaction_DwellingAssign",
            "Interaction_Daycare")
    {
    }

    public override string AdapterId => "job-assignment";

    public override CoopGlobalSurface GlobalSurface => CoopGlobalSurface.JobAssignmentMenu;

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.SerializedGlobal;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Station;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.UntilMenuClose;

    public override float ObservationWindowSeconds => 2.0f;
}

/// <summary>
/// <c>Interaction_BackToWork</c> opens nothing — it sends the follower back to their job — so it is
/// an entry-only reservation on that follower rather than a menu surface.
/// </summary>
internal sealed class RecallToWorkAdapter : CoopRoutineAdapterBase
{
    internal RecallToWorkAdapter()
        : base("Interaction_BackToWork")
    {
    }

    public override string AdapterId => "recall-to-work";

    public override CoopRoutineClassification Classification =>
        CoopRoutineClassification.ExclusiveReservation;

    public override CoopReservationKind ReservationKind => CoopReservationKind.Interact;

    public override CoopReservationPolicy ReservationPolicy => CoopReservationPolicy.EntryOnly;

    public override bool MayCompleteSynchronously => true;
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
        _adapters.Add(new DirectStationRoutineAdapter());
        _adapters.Add(new ContainerRoutineAdapter());
        _adapters.Add(new ItemSelectorRoutineAdapter());
        _adapters.Add(new ConstructionAssistanceAdapter());
        _adapters.Add(new JobAssignmentAdapter());
        _adapters.Add(new RecallToWorkAdapter());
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
