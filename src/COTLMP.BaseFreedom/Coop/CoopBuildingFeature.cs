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
/// Two-player building and editing.
///
/// Mapped from <c>Interaction_PlacementRegion</c>, which is the real entry point:
///
/// <code>
/// public override void OnInteract(StateMachine state)
/// {
///     state.CURRENT_STATE = StateMachine.State.InActive;
///     StartCoroutine(OpenBuildMenu());
/// }
///
/// private IEnumerator OpenBuildMenu()
/// {
///     UIBuildMenuController buildMenuInstance =
///         UIManager.Instance.BuildMenuTemplate.Instantiate&lt;UIBuildMenuController&gt;();
///     buildMenuInstance.Show();
///     ...OnBuildingChosen += PlaceBuilding;
///     ...OnCancel += Cancel;
///     HUD_Manager.Instance.Hide(false, 0);
///     Time.timeScale = 0f;                      // &lt;- freezes BOTH players
/// }
///
/// private void PlaceBuilding(StructureBrain.TYPES structureType)
/// {
///     placementRegion.PlacementGameObject = TypeAndPlacementObjects.GetByType(structureType).PlacementObject;
///     placementRegion.StructureType = structureType;
///     placementRegion.Play(pos);               // preview / cursor, per region instance
/// }
/// </code>
///
/// Two decisive facts came out of that:
///
/// 1. The build menu is <b>instantiated per interaction</b>, not a singleton, and the preview lives
///    on the <c>PlacementRegion</c> instance. So two players genuinely can each hold their own menu
///    and their own cursor — as long as they are on different placement regions.
/// 2. The blocking global is <c>Time.timeScale = 0f</c> plus the global HUD hide. Left alone, one
///    player opening the menu freezes the other mid-step.
///
/// This feature therefore keeps the stock menu, the stock cursor, the stock cost and the stock
/// commit untouched, and does three things: it stops the timescale freeze while both players are
/// active, it reserves the placement region so two players cannot drive the same one, and it keeps
/// the owner in the mode after a placement instead of dropping them back to walking.
/// </summary>
internal sealed class CoopBuildingFeature : ICoopFeature
{
    private const string PlacementRegionTypeName = "Interaction_PlacementRegion";
    private const string BuildMenuTypeName = "Lamb.UI.Buildmenu.UIBuildMenuController";

    private static CoopBuildingFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;
    private readonly Dictionary<int, BuilderSession> _sessions = new(2);
    private readonly List<int> _staleBuffer = new(2);

    private MethodInfo? _placeBuildingMethod;
    private MethodInfo? _cancelMethod;
    private bool _timeScaleSuppressed;
    private int _patchCount;
    private int _placements;
    private int _refusals;
    private bool _started;

    internal CoopBuildingFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-BUILD";

    public bool IsEnabledByConfig => _context.Config.CoopBuildingEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        Type? regionType = AccessTools.TypeByName(PlacementRegionTypeName);
        if (regionType == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=placement-region-type-missing behavior=stock-building");
            return;
        }

        const BindingFlags instanceFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        MethodInfo? onInteract = regionType.GetMethod("OnInteract", instanceFlags);
        _placeBuildingMethod = regionType.GetMethod("PlaceBuilding", instanceFlags);
        _cancelMethod = regionType.GetMethod("Cancel", instanceFlags);

        if (onInteract == null || _placeBuildingMethod == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=placement-contract-missing behavior=stock-building");
            return;
        }

        _active = this;

        Patch(onInteract, nameof(EnterPrefix), nameof(EnterFinalizer));
        Patch(_placeBuildingMethod, nameof(PlacePrefix), nameof(PlaceFinalizer));

        if (_cancelMethod != null)
        {
            Patch(_cancelMethod, null, nameof(CancelFinalizer));
        }

        // The timescale freeze is the one global that makes the mode single-player. Suppressing it
        // is what lets the second player keep walking while the first browses the catalogue.
        PatchTimeScaleFreeze();

        _started = _patchCount > 0;

        if (!_started)
        {
            _active = null;
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=no-patch-applied behavior=stock-building");
            return;
        }

        _context.Log.LogInfo(
            "[BF-BUILD] STARTED patched=" + _patchCount.ToString(CultureInfo.InvariantCulture) +
            " menu=stock-per-instance cursor=stock-per-region " +
            "cost=stock commit=stock save=stock " +
            "unified=" + BfText.Bool(_context.Config.UnifiedBuildEditMode.Value) +
            " timeScaleFreeze=suppressed-while-two-players maxOwners=2");
    }

    public void Dispose()
    {
        RestoreTimeScale("dispose");
        _sessions.Clear();
        _staleBuffer.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        if (_placements > 0 || _refusals > 0)
        {
            _context.Log.LogInfo(
                "[BF-BUILD] STOPPED placements=" + _placements.ToString(CultureInfo.InvariantCulture) +
                " refused=" + _refusals.ToString(CultureInfo.InvariantCulture));
        }
    }

    public void ReleaseForSceneTransition()
    {
        // No cursor, preview or reservation may cross a scene.
        RestoreTimeScale("scene-transition");

        if (_sessions.Count > 0)
        {
            _context.Log.LogInfo(
                "[BF-BUILD] SESSIONS_CLEARED count=" +
                _sessions.Count.ToString(CultureInfo.InvariantCulture) +
                " reason=scene-transition");
        }

        _sessions.Clear();
    }

    public void Tick()
    {
        if (!_started || _sessions.Count == 0)
        {
            return;
        }

        _staleBuffer.Clear();

        foreach (KeyValuePair<int, BuilderSession> pair in _sessions)
        {
            BuilderSession session = pair.Value;

            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Region) ||
                !UnityLiveness.IsAlive(session.Owner))
            {
                _staleBuffer.Add(pair.Key);
                continue;
            }

            // A durable reservation must be kept alive while the player is still in the mode.
            _context.Reservations.Refresh(
                session.Region,
                session.Slot,
                CoopReservationKind.PlaceBuilding);
        }

        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            EndSession(_staleBuffer[index], "stale");
        }

        _staleBuffer.Clear();
    }

    private void Patch(MethodBase target, string? prefixName, string? finalizerName)
    {
        try
        {
            _context.Harmony.Patch(
                target,
                prefix: prefixName == null
                    ? null
                    : new HarmonyMethod(typeof(CoopBuildingFeature), prefixName) { priority = 800 },
                finalizer: finalizerName == null
                    ? null
                    : new HarmonyMethod(typeof(CoopBuildingFeature), finalizerName));
            _patchCount++;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] PATCH_FAILED method=" + BfText.Sanitize(target.Name) +
                " error=" + BfText.Sanitize(BfText.Unwrap(exception).Message));
        }
    }

    /// <summary>
    /// Suppresses the global timescale freeze the build menu applies. The menu itself is untouched;
    /// only the side effect that stops the other player is scoped.
    /// </summary>
    private void PatchTimeScaleFreeze()
    {
        Type? menuType = AccessTools.TypeByName(BuildMenuTypeName) ??
            AccessTools.TypeByName("UIBuildMenuController");

        if (menuType == null)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] TIMESCALE_UNSCOPED reason=build-menu-type-missing");
            return;
        }

        const BindingFlags instanceFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // Hooking the menu's own show/hide is enough: the freeze is applied around it, and this
        // keeps the patch scoped to the build menu rather than to Time.timeScale globally.
        MethodInfo? show = menuType.GetMethod("Show", instanceFlags, null, Type.EmptyTypes, null);
        MethodInfo? hide = menuType.GetMethod("Hide", instanceFlags);

        if (show != null)
        {
            Patch(show, null, nameof(MenuShownFinalizer));
        }

        if (hide != null)
        {
            Patch(hide, null, nameof(MenuHiddenFinalizer));
        }
    }

    private static void MenuShownFinalizer()
    {
        _active?.SuppressTimeScale();
    }

    private static void MenuHiddenFinalizer()
    {
        _active?.RestoreTimeScale("menu-hidden");
    }

    /// <summary>
    /// Restores a running timescale while a build menu is open and both players are present. With
    /// only one player bound the stock freeze is left alone, so single-player behaviour is stock.
    /// </summary>
    private void SuppressTimeScale()
    {
        if (_timeScaleSuppressed || !_context.Players.HasBothPlayers)
        {
            return;
        }

        try
        {
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = 1.0f;
                _timeScaleSuppressed = true;

                OperationalLog.Detail(
                    _context.Log,
                    "[BF-BUILD] TIMESCALE_RESTORED reason=two-players-active");
            }
        }
        catch
        {
        }
    }

    private void RestoreTimeScale(string reason)
    {
        if (!_timeScaleSuppressed)
        {
            return;
        }

        _timeScaleSuppressed = false;

        try
        {
            // The stock hide path already sets it back to 1; this only guarantees we never leave
            // the game frozen if that path was skipped.
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = 1.0f;
            }
        }
        catch
        {
        }

        OperationalLog.Detail(
            _context.Log,
            "[BF-BUILD] TIMESCALE_RELEASED reason=" + BfText.Sanitize(reason));
    }

    /// <summary>
    /// Entering a placement region. Reserves the region for this player, so the other cannot drive
    /// the same cursor, and records a session.
    /// </summary>
    private static bool EnterPrefix(object __instance, object[] __args, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        object? owner = ResolveOwnerFromState(__args);
        CoopPlayerSlot slot = active._context.Players.ResolveSlot(owner);
        if (slot == CoopPlayerSlot.None)
        {
            // Fail-closed: unknown owner keeps the stock single-player flow.
            return true;
        }

        int regionId = UnityLiveness.GetObjectId(__instance);

        if (!active._context.Reservations.TryAcquire(
                __instance,
                owner,
                slot,
                CoopReservationKind.PlaceBuilding,
                CoopReservationPolicy.UntilMenuClose))
        {
            active._refusals++;

            active._context.Reservations.TryGetHolder(
                __instance,
                out CoopPlayerSlot holder,
                out _);

            active._context.Log.LogInfo(
                "[BF-BUILD] REGION_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(holder) +
                " behavior=other-player-keeps-moving");

            return false;
        }

        active._sessions[regionId] = new BuilderSession(
            __instance,
            owner!,
            slot,
            FollowerSceneGeneration.Current);

        active._context.Log.LogInfo(
            "[BF-BUILD] SESSION_BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " region=" + UnityLiveness.Describe(__instance) +
            " mode=browse");

        __state = new BuildCallState(regionId, slot);
        return true;
    }

    private static Exception? EnterFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (__exception != null && __state.Active)
        {
            _active?.EndSession(__state.RegionId, "enter-threw");
        }

        return __exception;
    }

    /// <summary>
    /// A building was chosen. The stock body performs the whole placement: it resolves the
    /// placement object, sets the structure type and starts the region's own preview. Cost,
    /// validation and save all stay inside that path — nothing is duplicated here.
    /// </summary>
    private static void PlacePrefix(object __instance)
    {
        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        int regionId = UnityLiveness.GetObjectId(__instance);
        if (active._sessions.TryGetValue(regionId, out BuilderSession session))
        {
            active._sessions[regionId] = session.WithMode(BuilderMode.Positioning);
        }
    }

    private static Exception? PlaceFinalizer(Exception? __exception, object __instance)
    {
        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return __exception;
        }

        int regionId = UnityLiveness.GetObjectId(__instance);

        if (__exception != null)
        {
            active.EndSession(regionId, "place-threw");
            return __exception;
        }

        if (!active._sessions.TryGetValue(regionId, out BuilderSession session))
        {
            return __exception;
        }

        active._placements++;

        active._context.Log.LogInfo(
            "[BF-BUILD] PLACED owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " region=" + UnityLiveness.Describe(__instance) +
            " cost=stock commit=stock save=stock");

        if (active._context.Config.UnifiedBuildEditMode.Value)
        {
            // Unified mode: the reservation is kept so the player stays the owner of this region
            // and can immediately pick another structure or reposition, instead of the mode
            // dropping them back to walking after every single placement.
            active._sessions[regionId] = session.WithMode(BuilderMode.Browse);

            OperationalLog.Detail(
                active._context.Log,
                "[BF-BUILD] MODE_RETAINED owner=" +
                CoopPlayerRegistry.DescribeSlot(session.Slot) + " next=browse");
        }
        else
        {
            active.EndSession(regionId, "placed");
        }

        return __exception;
    }

    private static Exception? CancelFinalizer(Exception? __exception, object __instance)
    {
        _active?.EndSession(UnityLiveness.GetObjectId(__instance), "cancelled");
        return __exception;
    }

    /// <summary>Idempotent session exit; always releases the region reservation.</summary>
    private void EndSession(int regionId, string reason)
    {
        if (!_sessions.TryGetValue(regionId, out BuilderSession session))
        {
            return;
        }

        _sessions.Remove(regionId);

        _context.Reservations.Release(
            session.Region,
            session.Slot,
            CoopReservationKind.PlaceBuilding);

        if (_sessions.Count == 0)
        {
            RestoreTimeScale("last-session-ended");
        }

        OperationalLog.Detail(
            _context.Log,
            "[BF-BUILD] SESSION_END owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " reason=" + BfText.Sanitize(reason));
    }

    private static object? ResolveOwnerFromState(object[] args)
    {
        // OnInteract(StateMachine state): the owning PlayerFarming is on the same GameObject.
        if (args.Length == 0 || args[0] is not Component stateComponent)
        {
            return null;
        }

        return CoopPlayerContracts.ResolvePlayerFromComponent(stateComponent);
    }

    /// <summary>Recovery hook: sessions whose region or owner died are orphans.</summary>
    internal int ValidateRuntimeState()
    {
        int orphans = 0;
        foreach (BuilderSession session in _sessions.Values)
        {
            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Region) ||
                !UnityLiveness.IsAlive(session.Owner))
            {
                orphans++;
            }
        }

        return orphans;
    }

    /// <summary>Recovery hook: end every orphaned session and unfreeze if we left it frozen.</summary>
    internal int ReleaseInvalidState()
    {
        _staleBuffer.Clear();

        foreach (KeyValuePair<int, BuilderSession> pair in _sessions)
        {
            BuilderSession session = pair.Value;
            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Region) ||
                !UnityLiveness.IsAlive(session.Owner))
            {
                _staleBuffer.Add(pair.Key);
            }
        }

        int released = _staleBuffer.Count;
        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            EndSession(_staleBuffer[index], "recovery");
        }

        _staleBuffer.Clear();
        return released;
    }

    internal int ActiveSessionCount => _sessions.Count;

    private enum BuilderMode
    {
        Browse,
        Positioning
    }

    private readonly struct BuilderSession
    {
        internal BuilderSession(object region, object owner, CoopPlayerSlot slot, int generation)
            : this(region, owner, slot, generation, BuilderMode.Browse)
        {
        }

        private BuilderSession(
            object region,
            object owner,
            CoopPlayerSlot slot,
            int generation,
            BuilderMode mode)
        {
            Region = region;
            Owner = owner;
            Slot = slot;
            Generation = generation;
            Mode = mode;
        }

        internal object Region { get; }
        internal object Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal int Generation { get; }
        internal BuilderMode Mode { get; }

        internal BuilderSession WithMode(BuilderMode mode)
        {
            return new BuilderSession(Region, Owner, Slot, Generation, mode);
        }
    }

    private readonly struct BuildCallState
    {
        internal static BuildCallState Inactive => default;

        internal BuildCallState(int regionId, CoopPlayerSlot slot)
        {
            RegionId = regionId;
            Slot = slot;
            Active = true;
        }

        internal int RegionId { get; }
        internal CoopPlayerSlot Slot { get; }
        internal bool Active { get; }
    }
}
