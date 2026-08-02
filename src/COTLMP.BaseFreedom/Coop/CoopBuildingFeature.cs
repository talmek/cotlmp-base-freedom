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
/// 1. The build menu is <b>instantiated per interaction</b>, so each player gets their own catalogue
///    window. The placement cursor is NOT per player: <c>PlacementRegion</c> exposes a
///    <c>static Instance</c> with one <c>CurrentMode</c> and one <c>CurrentStructureToMove</c>, so
///    only one placement or move can be in flight at a time. That phase is serialised through the
///    BuildCatalog surface rather than pretended to be concurrent.
/// 2. The blocking global is <c>Time.timeScale = 0f</c> plus the global HUD hide. Left alone, one
///    player opening the menu freezes the other mid-step.
///
/// The feature keeps the stock menu, cursor, cost, validation, commit and save untouched. It scopes
/// the timescale freeze so the other player keeps walking, serialises the singleton placement phase
/// with a named holder, captures a moved building's original pose so a cancel restores it exactly,
/// and keeps the owner in the mode after a placement instead of dropping them back to walking.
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
    private bool _moveSupported;
    private MoveSession _activeMove;
    private int _timeScaleScopes;
    private float _previousTimeScale = 1.0f;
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

        // Moving an existing building. PlacementRegion.PlayMove(Structure) is the stock entry:
        //   CurrentMode = Mode.Moving;
        //   CurrentStructureToMove = structure;
        //   CurrentStructureToMove.gameObject.SetActive(false);
        //   PlacementRegion.OnBuildingBeganMoving?.Invoke(structure.Structure_Info.ID);
        // PlacementRegion is a singleton (static Instance), so only one move can be in flight at a
        // time. That is exactly what the BuildCatalog surface serialises.
        PatchMoveEntry();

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
            " menu=stock-per-instance cursor=stock-singleton-serialized " +
            "cost=stock commit=stock save=stock " +
            "move=" + (_moveSupported ? "play-move-patched" : "stock-only") + " " +
            "unified=" + BfText.Bool(_context.Config.UnifiedBuildEditMode.Value) +
            " timeScaleFreeze=suppressed-while-two-players maxOwners=2");
    }

    public void Dispose()
    {
        RecoverTimeScale("dispose");
        EndMove("dispose", restoreOriginalPose: false);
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
        RecoverTimeScale("scene-transition");
        EndMove("scene-transition", restoreOriginalPose: true);

        if (_sessions.Count > 0)
        {
            _context.Log.LogInfo(
                "[BF-BUILD] SESSIONS_CLEARED count=" +
                _sessions.Count.ToString(CultureInfo.InvariantCulture) +
                " reason=scene-transition");
        }

        _sessions.Clear();
    }

    /// <summary>
    /// Hooks <c>PlacementRegion.PlayMove(Structure)</c>, the stock entry for repositioning an
    /// existing building.
    ///
    /// <c>PlacementRegion</c> exposes a <c>static Instance</c> and a single <c>CurrentMode</c> /
    /// <c>CurrentStructureToMove</c>, so the move cursor is genuinely a singleton: two players
    /// cannot drag two buildings at once no matter which region they started from. This is
    /// serialised through the BuildCatalog surface rather than pretended to be concurrent.
    /// </summary>
    private void PatchMoveEntry()
    {
        Type? regionType = AccessTools.TypeByName("PlacementRegion");
        if (regionType == null)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] MOVE_UNAVAILABLE reason=placement-region-type-missing");
            return;
        }

        const BindingFlags instanceFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        MethodInfo? playMove = regionType.GetMethod("PlayMove", instanceFlags);
        if (playMove == null)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] MOVE_UNAVAILABLE reason=play-move-missing");
            return;
        }

        Patch(playMove, nameof(MovePrefix), nameof(MoveFinalizer));
        _moveSupported = true;
    }

    /// <summary>
    /// Claims the singleton move cursor for one player and records the building's original pose so
    /// a cancel can put it back exactly where it was.
    /// </summary>
    private static bool MovePrefix(object[] __args, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        object? structure = __args.Length > 0 ? __args[0] : null;
        if (!UnityLiveness.IsAlive(structure))
        {
            return true;
        }

        // The move is driven by whichever player currently owns a build session.
        if (!active.TryResolveActiveBuilder(out CoopPlayerSlot slot, out object? owner))
        {
            // Nobody we can attribute it to: leave the stock single-player flow alone.
            return true;
        }

        if (!active._context.GlobalSurfaces.TryAcquire(
                CoopGlobalSurface.BuildCatalog,
                owner,
                slot,
                structure))
        {
            active._refusals++;

            CoopPlayerSlot holder =
                active._context.GlobalSurfaces.GetHolder(CoopGlobalSurface.BuildCatalog);

            active._context.Log.LogInfo(
                "[BF-BUILD] MOVE_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(holder) +
                " behavior=other-player-keeps-moving");

            active.PublishOwnership(structure, holder, "build-move-busy");
            return false;
        }

        if (!active._context.Reservations.TryAcquire(
                structure,
                owner,
                slot,
                CoopReservationKind.MoveBuilding,
                CoopReservationPolicy.UntilMenuClose))
        {
            active._context.GlobalSurfaces.Release(
                CoopGlobalSurface.BuildCatalog,
                slot,
                "move-reservation-refused");
            active._refusals++;
            return false;
        }

        // Capture the exact pose so a cancel restores it rather than leaving the building wherever
        // the preview last was.
        Vector3 originalPosition = default;
        Quaternion originalRotation = Quaternion.identity;

        if (structure is Component structureComponent && structureComponent.transform != null)
        {
            originalPosition = structureComponent.transform.position;
            originalRotation = structureComponent.transform.localRotation;
        }

        active._activeMove = new MoveSession(
            structure!,
            owner!,
            slot,
            originalPosition,
            originalRotation,
            FollowerSceneGeneration.Current);

        active._context.Log.LogInfo(
            "[BF-BUILD] MOVE_BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " structure=" + UnityLiveness.Describe(structure) +
            " originalPose=captured validation=stock");

        active.PublishOwnership(structure, slot, "build-move");

        __state = new BuildCallState(UnityLiveness.GetObjectId(structure), slot);
        return true;
    }

    private static Exception? MoveFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (__exception != null && __state.Active)
        {
            _active?.EndMove("move-threw", restoreOriginalPose: true);
        }

        return __exception;
    }

    /// <summary>
    /// Ends the current move. On cancel the building is put back at the pose captured when the move
    /// began; on confirm the stock path has already written the new one and nothing is touched.
    /// </summary>
    private void EndMove(string reason, bool restoreOriginalPose)
    {
        MoveSession move = _activeMove;
        if (!move.Active)
        {
            return;
        }

        _activeMove = default;

        if (restoreOriginalPose &&
            UnityLiveness.IsAlive(move.Structure) &&
            move.Structure is Component component &&
            component.transform != null)
        {
            try
            {
                component.transform.position = move.OriginalPosition;
                component.transform.localRotation = move.OriginalRotation;
            }
            catch
            {
            }
        }

        _context.Reservations.Release(move.Structure, move.Slot, CoopReservationKind.MoveBuilding);
        _context.GlobalSurfaces.Release(CoopGlobalSurface.BuildCatalog, move.Slot, reason);

        _context.Log.LogInfo(
            "[BF-BUILD] MOVE_END owner=" + CoopPlayerRegistry.DescribeSlot(move.Slot) +
            " reason=" + BfText.Sanitize(reason) +
            " restored=" + BfText.Bool(restoreOriginalPose));
    }

    /// <summary>The player who currently owns a build session, if exactly one does.</summary>
    private bool TryResolveActiveBuilder(out CoopPlayerSlot slot, out object? owner)
    {
        slot = CoopPlayerSlot.None;
        owner = null;

        foreach (BuilderSession session in _sessions.Values)
        {
            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Owner))
            {
                continue;
            }

            if (slot != CoopPlayerSlot.None)
            {
                // Two builders open: the singleton move cursor cannot be attributed unambiguously,
                // so the stock flow is left alone rather than guessing.
                slot = CoopPlayerSlot.None;
                owner = null;
                return false;
            }

            slot = session.Slot;
            owner = session.Owner;
        }

        return slot != CoopPlayerSlot.None;
    }

    /// <summary>Tells the ownership feature which player drives this build region or menu.</summary>
    private void PublishOwnership(object? target, CoopPlayerSlot slot, string kind)
    {
        if (slot == CoopPlayerSlot.None || target == null)
        {
            return;
        }

        if (_context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.MarkOwnership(target, slot, kind);
        }
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        // Runs after the stock build coroutine has applied its freeze for this frame, which is why
        // the scope is enforced here rather than in a finalizer on the menu's Show.
        EnforceTimeScaleScope();

        if (_sessions.Count == 0)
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

        MethodInfo? hide = menuType.GetMethod("Hide", instanceFlags);

        if (hide != null)
        {
            Patch(hide, null, nameof(MenuHiddenFinalizer));
        }
    }

    /// <summary>
    /// Enters a timescale scope for one build menu.
    ///
    /// The 0.17.0 version hooked the finalizer of <c>UIBuildMenuController.Show</c>, but the
    /// decompiled coroutine assigns <c>Time.timeScale = 0f</c> <b>after</b> that call returns, so
    /// the restore happened before the freeze and did nothing. The scope is therefore entered from
    /// the interaction's own entry path and enforced from <see cref="Tick"/>, which runs after the
    /// coroutine has had its frame.
    ///
    /// A counter rather than a boolean: with two menus open, closing one must not restore, and the
    /// captured pre-freeze value must come from the first scope only.
    /// </summary>
    private void EnterTimeScaleScope(CoopPlayerSlot slot)
    {
        if (!_context.Players.HasBothPlayers)
        {
            // Single player: the stock freeze is correct behaviour and is left alone.
            return;
        }

        _timeScaleScopes++;

        if (_timeScaleScopes == 1)
        {
            // Capture whatever the game was legitimately running at, so the restore does not
            // hard-code 1.0 over a slow-motion or paused-by-something-else state.
            _previousTimeScale = Time.timeScale > 0.01f ? Time.timeScale : 1.0f;

            _context.Log.LogInfo(
                "[BF-BUILD] TIMESCALE_SCOPE_ENTER owner=" +
                CoopPlayerRegistry.DescribeSlot(slot) +
                " captured=" + _previousTimeScale.ToString("0.##", CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    /// Leaves one timescale scope. Only the last one restores, so the second player's menu keeps the
    /// world running while the first closes theirs.
    /// </summary>
    private void ExitTimeScaleScope(string reason)
    {
        if (_timeScaleScopes == 0)
        {
            return;
        }

        _timeScaleScopes--;

        if (_timeScaleScopes > 0)
        {
            return;
        }

        try
        {
            // Only intervene if the freeze is still in place. If the stock hide path already
            // restored it, this must not overwrite the game's own value.
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = _previousTimeScale;
            }
        }
        catch
        {
        }

        _context.Log.LogInfo(
            "[BF-BUILD] TIMESCALE_SCOPE_EXIT reason=" + BfText.Sanitize(reason) +
            " restored=" + _previousTimeScale.ToString("0.##", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Hard reset used by the scene boundary and by recovery. Drops every scope and unfreezes.
    /// </summary>
    private void RecoverTimeScale(string reason)
    {
        if (_timeScaleScopes == 0)
        {
            return;
        }

        _timeScaleScopes = 0;

        try
        {
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = _previousTimeScale;
            }
        }
        catch
        {
        }

        _context.Log.LogInfo(
            "[BF-BUILD] TIMESCALE_SCOPE_RECOVERED reason=" + BfText.Sanitize(reason) +
            " restored=" + _previousTimeScale.ToString("0.##", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Keeps the world running while at least one build scope is open. Called from Tick, which is
    /// after the stock coroutine has applied its freeze for the frame.
    /// </summary>
    private void EnforceTimeScaleScope()
    {
        if (_timeScaleScopes == 0)
        {
            return;
        }

        try
        {
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = _previousTimeScale;
            }
        }
        catch
        {
        }
    }

    private static void MenuHiddenFinalizer()
    {
        _active?.ExitTimeScaleScope("menu-hidden");
    }

    private void RestoreTimeScaleLegacy(string reason)
    {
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

        active.EnterTimeScaleScope(slot);
        active.PublishOwnership(__instance, slot, "build-region");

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
        active.EndMove("placed", restoreOriginalPose: false);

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
        _active?.EndMove("cancelled", restoreOriginalPose: true);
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
            ExitTimeScaleScope("last-session-ended");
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

    /// <summary>An in-flight move of an existing building. Only one can exist: the cursor is a singleton.</summary>
    private readonly struct MoveSession
    {
        internal MoveSession(
            object structure,
            object owner,
            CoopPlayerSlot slot,
            Vector3 originalPosition,
            Quaternion originalRotation,
            int generation)
        {
            Structure = structure;
            Owner = owner;
            Slot = slot;
            OriginalPosition = originalPosition;
            OriginalRotation = originalRotation;
            Generation = generation;
            Active = true;
        }

        internal object? Structure { get; }
        internal object? Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal Vector3 OriginalPosition { get; }
        internal Quaternion OriginalRotation { get; }
        internal int Generation { get; }
        internal bool Active { get; }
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
