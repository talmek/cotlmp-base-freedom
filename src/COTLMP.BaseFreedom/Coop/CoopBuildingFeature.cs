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
/// The stock contracts this is built on, all read from the decompiled sources:
///
/// <code>
/// // Interaction_PlacementRegion — entry
/// OnInteract(state)  -> state.CURRENT_STATE = InActive; StartCoroutine(OpenBuildMenu())
/// OpenBuildMenu()    -> UIManager.Instance.BuildMenuTemplate.Instantiate&lt;UIBuildMenuController&gt;()
///                       menu.Show(); menu.OnBuildingChosen += PlaceBuilding; menu.OnCancel += Cancel
///                       HUD_Manager.Instance.Hide(false, 0)
///                       Time.timeScale = 0f            // applied AFTER menu.Show returns
/// PlaceBuilding(t)   -> placementRegion.StructureType = t; placementRegion.Play(pos)
///
/// // PlacementRegion — the cursor
/// public static PlacementRegion Instance;              // SINGLETON
/// public Mode CurrentMode;                             // None/Building/Upgrading/Demolishing/Moving
/// private Structure CurrentStructureToMove;
/// public void Play(Vector3 pos)                        // new placement
/// public void PlayMove(Structure structure)            // move existing
/// public static event BuildingEvent OnBuildingPlaced;  // CONFIRMATION
/// private void ClearPrefabs()                          // END: CurrentMode = None,
///                                                      //      CurrentStructureToMove reactivated
/// </code>
///
/// Because the cursor is a singleton, both <c>Play</c> and <c>PlayMove</c> must hold the
/// <see cref="CoopGlobalSurface.BuildCatalog"/> surface. The catalogue window itself is instantiated
/// per interaction, so both players keep browsing independently while only one drives the cursor.
///
/// The owner never comes from counting sessions — with two catalogues open there are two sessions,
/// which is the normal case. It travels through <see cref="BuilderCallbackScope"/>, entered around
/// the menu's own callback invocation.
/// </summary>
internal sealed class CoopBuildingFeature : ICoopFeature
{
    private const string PlacementRegionInteractionTypeName = "Interaction_PlacementRegion";
    private const string PlacementRegionTypeName = "PlacementRegion";
    /// <summary>
    /// Real name from the decompiled sources: <c>namespace Lamb.UI.BuildMenu;</c> — capital M. The
    /// previous constant spelled it "Buildmenu", so AccessTools.TypeByName warned about a type that
    /// does not exist and the short-name fallback is what actually resolved it.
    /// </summary>
    private const string BuildMenuTypeName = "Lamb.UI.BuildMenu.UIBuildMenuController";

    private const BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private const BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static CoopBuildingFeature? _active;

    private readonly BaseFreedomRuntimeContext _context;

    /// <summary>Builder sessions keyed by the interaction region they were opened from.</summary>
    private readonly Dictionary<BuilderSessionKey, BuilderSession> _sessions = new(2);

    /// <summary>Menu instance id to session, so a stock callback resolves its real owner.</summary>
    private readonly Dictionary<int, BuilderSessionKey> _menuToSession = new(2);

    /// <summary>Timescale scope per menu instance, so two menus hold two independent tokens.</summary>
    private readonly Dictionary<int, TimeScaleToken> _timeScaleTokens = new(2);

    private readonly List<int> _staleBuffer = new(4);
    private readonly List<BuilderSessionKey> _sessionKeyBuffer = new(4);

    private CoopPlacementOperation? _operation;
    private Delegate? _placedHandler;
    private EventInfo? _placedEvent;

    private float _capturedTimeScale = 1.0f;
    private int _operationIds;
    private int _patchCount;
    private int _placements;
    private int _refusals;
    private bool _moveSupported;
    private bool _confirmSignalBound;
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
        Type? interactionType = AccessTools.TypeByName(PlacementRegionInteractionTypeName);
        if (interactionType == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=placement-region-type-missing behavior=stock-building");
            return;
        }

        MethodInfo? onInteract = interactionType.GetMethod("OnInteract", InstanceFlags);
        MethodInfo? placeBuilding = interactionType.GetMethod("PlaceBuilding", InstanceFlags);
        MethodInfo? cancel = interactionType.GetMethod("Cancel", InstanceFlags);

        if (onInteract == null || placeBuilding == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=placement-contract-missing behavior=stock-building");
            return;
        }

        _active = this;

        Patch(onInteract, nameof(EnterPrefix), nameof(EnterFinalizer));
        Patch(placeBuilding, nameof(PlaceBuildingPrefix), nameof(PlaceBuildingFinalizer));

        if (cancel != null)
        {
            Patch(cancel, nameof(CatalogCancelPrefix), nameof(CatalogCancelFinalizer));
        }

        PatchCatalogCoroutine(interactionType);
        PatchHudLifecycle();
        PatchMenuLifecycle();
        PatchCursorLifecycle();
        BindConfirmationSignal();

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
            " menu=" + (_catalogCorrelationBound ? "coroutine-context" : "region-only") +
            " menuShow=" + (_menuShowScoped ? "bound" : "UNBOUND") +
            " hud=" + (_hudScoped ? "coop-scoped" : "stock") +
            " catalogs=one-at-a-time-single-ui-navigator" +
            " moveScope=" + (_placementLoopScoped ? "placement-loop" : "callback-only") +
            " owner=callback-scope " +
            "cursor=singleton-serialized-via-BuildCatalog " +
            "confirm=" + (_confirmSignalBound ? "OnBuildingPlaced" : "clear-prefabs-only") +
            " move=" + (_moveSupported ? "PlayMove-patched" : "stock-only") +
            " cost=stock commit=stock save=stock " +
            "unified=" + BfText.Bool(_context.Config.UnifiedBuildEditMode.Value) +
            " timeScale=per-menu-token maxOwners=2");
    }

    public void Dispose()
    {
        // An unconfirmed move must never be left mid-flight, not even on plugin unload.
        EndOperation("dispose", CoopPlacementOperationState.Cancelled, CoopPlacementEndReason.Dispose);

        ReleaseAllTimeScaleTokens("dispose");
        UnbindConfirmationSignal();
        BuilderCallbackScope.Reset();
        BuilderMenuCreationScope.Reset();
        _pendingOpenContext = null;
        _cancelArbiter.Reset();

        _sessions.Clear();
        _menuToSession.Clear();
        _timeScaleTokens.Clear();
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
        // Unconfirmed work is restored, not abandoned mid-move.
        EndOperation("scene-transition", CoopPlacementOperationState.Cancelled, CoopPlacementEndReason.SceneTransition);
        ReleaseAllTimeScaleTokens("scene-transition");
        BuilderCallbackScope.Reset();
        BuilderMenuCreationScope.Reset();
        _pendingOpenContext = null;
        _cancelArbiter.Reset();

        if (_sessions.Count > 0)
        {
            _context.Log.LogInfo(
                "[BF-BUILD] SESSIONS_CLEARED count=" +
                _sessions.Count.ToString(CultureInfo.InvariantCulture) +
                " reason=scene-transition");
        }

        _sessions.Clear();
        _menuToSession.Clear();
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        EnforceTimeScaleTokens();

        if (_operation != null && _operation.IsStale)
        {
            EndOperation("stale", CoopPlacementOperationState.Cancelled, CoopPlacementEndReason.Recovery);
        }

        if (_sessions.Count == 0)
        {
            return;
        }

        _staleBuffer.Clear();

        foreach (KeyValuePair<BuilderSessionKey, BuilderSession> pair in _sessions)
        {
            BuilderSession session = pair.Value;

            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Region) ||
                !UnityLiveness.IsAlive(session.Owner))
            {
                _sessionKeyBuffer.Add(pair.Key);
                continue;
            }

            // The region itself is never reserved, so there is nothing to refresh here: two players
            // may hold a catalogue on the same Build sign at the same time.
        }

        for (int index = 0; index < _sessionKeyBuffer.Count; index++)
        {
            EndSession(_sessionKeyBuffer[index], "stale");
        }

        _sessionKeyBuffer.Clear();
    }

    // ---- patching ---------------------------------------------------------------------------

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
    /// Correlates each catalogue window with the exact opening that produced it.
    ///
    /// <c>OpenBuildMenu</c> is a coroutine, so the window appears frames after <c>OnInteract</c>
    /// returned. Two players interleave their coroutines, which is why the window cannot be matched
    /// against "the session that has no menu yet". Instead:
    ///
    /// <list type="number">
    /// <item><c>OnInteract</c> creates a <see cref="BuilderMenuOpenContext"/>;</item>
    /// <item>the <c>OpenBuildMenu</c> postfix receives the enumerator the stock code just built and
    ///   binds it to that context;</item>
    /// <item>every <c>MoveNext</c> of that enumerator opens the context's scope for the duration of
    ///   the call — never across frames;</item>
    /// <item><c>UIBuildMenuController.Show</c> reads the exact opening from the scope.</item>
    /// </list>
    /// </summary>
    private void PatchCatalogCoroutine(Type interactionType)
    {
        MethodInfo? openBuildMenu = interactionType.GetMethod("OpenBuildMenu", InstanceFlags);
        if (openBuildMenu == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] CATALOG_CORRELATION_UNAVAILABLE reason=open-build-menu-missing " +
                "behavior=menu-binding-falls-back-to-region");
            return;
        }

        try
        {
            _context.Harmony.Patch(
                openBuildMenu,
                postfix: new HarmonyMethod(
                    typeof(CoopBuildingFeature),
                    nameof(CatalogCoroutineCreated)));
            _patchCount++;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] PATCH_FAILED method=OpenBuildMenu error=" +
                BfText.Sanitize(BfText.Unwrap(exception).Message));
            return;
        }

        MethodInfo? moveNext;
        try
        {
            moveNext = AccessTools.EnumeratorMoveNext(openBuildMenu);
        }
        catch
        {
            moveNext = null;
        }

        if (moveNext == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] CATALOG_CORRELATION_PARTIAL reason=coroutine-move-next-missing " +
                "behavior=binding-uses-creation-order-within-frame");
            return;
        }

        Patch(moveNext, nameof(CatalogCoroutineStepPrefix), nameof(CatalogCoroutineStepFinalizer));
        _catalogCorrelationBound = true;
    }

    /// <summary>
    /// The stock code has just built the coroutine's state machine. Binding it here is exact: this
    /// postfix runs inside the same synchronous <c>OnInteract</c> call that created the context.
    /// </summary>
    private static void CatalogCoroutineCreated(object __result)
    {
        CoopBuildingFeature? active = _active;
        BuilderMenuOpenContext? context = active?._pendingOpenContext;

        if (active == null || context == null || __result == null)
        {
            return;
        }

        active._pendingOpenContext = null;
        active._openContexts.Remove(__result);
        active._openContexts.Add(__result, context);
    }

    private static bool CatalogCoroutineStepPrefix(object __instance, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started || __instance == null)
        {
            return true;
        }

        if (!active._openContexts.TryGetValue(__instance, out BuilderMenuOpenContext context))
        {
            return true;
        }

        if (context.IsStale)
        {
            active._openContexts.Remove(__instance);
            return true;
        }

        BuilderMenuCreationScope.Enter(context);
        __state = new BuildCallState(context.RegionId, context.Slot);
        return true;
    }

    private static Exception? CatalogCoroutineStepFinalizer(
        object __instance,
        Exception? __exception,
        BuildCallState __state)
    {
        if (!__state.Active)
        {
            return __exception;
        }

        BuilderMenuCreationScope.Exit();

        CoopBuildingFeature? active = _active;
        if (active != null && __instance != null)
        {
            // The window is bound, or the coroutine threw: either way this opening is over and the
            // table must not keep the state machine alive in spirit.
            if (__exception != null ||
                (active._openContexts.TryGetValue(__instance, out BuilderMenuOpenContext context) &&
                 context.Consumed))
            {
                active._openContexts.Remove(__instance);
            }
        }

        return __exception;
    }

    /// <summary>
    /// Hooks the catalogue window's own lifecycle. <c>Show</c> is where the menu instance becomes
    /// observable and can be bound to the session that opened it; <c>Hide</c> is what releases that
    /// menu's timescale token, and only that menu's.
    /// </summary>
    /// <summary>
    /// Keeps the shared HUD up while a cooperative catalogue is open.
    ///
    /// <c>OpenBuildMenu</c> ends with <c>HUD_Manager.Instance.Hide(Snap: false, 0)</c>. There is one
    /// HUD for both players, so hiding it takes the other player's readouts away for something they
    /// are not doing. With both players present the hide is skipped. The stock <c>Show</c> in the
    /// cancel handler is untouched, so nothing depends on this patch to restore anything.
    /// </summary>
    private void PatchHudLifecycle()
    {
        Type? hudType = AccessTools.TypeByName("HUD_Manager");
        MethodInfo? hide = hudType?.GetMethod("Hide", InstanceFlags);

        if (hide == null)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] HUD_UNSCOPED reason=hud-manager-hide-missing behavior=stock-hud-hide");
            return;
        }

        Patch(hide, nameof(HudHidePrefix), null);
        _hudScoped = true;
    }

    private static bool HudHidePrefix()
    {
        CoopBuildingFeature? active = _active;

        if (active == null ||
            !active._started ||
            active._sessions.Count == 0 ||
            !active._context.Players.HasBothPlayers)
        {
            return true;
        }

        // A cooperative catalogue is open and both players are present: the free player keeps the
        // HUD they are still using.
        OperationalLog.Detail(
            active._context.Log,
            "[BF-BUILD] HUD_HIDE_SUPPRESSED sessions=" +
            active._sessions.Count.ToString(CultureInfo.InvariantCulture) +
            " behavior=other-player-keeps-hud");

        return false;
    }

    /// <summary>
    /// Resolves a menu lifecycle method on the type that actually declares it.
    ///
    /// <c>GetMethod</c> on the concrete controller returns the inherited member reflected through
    /// the derived type, which is what HarmonyX rejects with "you should only patch implemented
    /// methods". Walking up to the declaring type gives the method Harmony wants, and registering
    /// it makes a second module patching the same target visible instead of silent.
    /// </summary>
    private MethodInfo? ResolveDeclaredMenuMethod(Type menuType, string name, Type[] signature)
    {
        MethodInfo? candidate = menuType.GetMethod(
            name,
            InstanceFlags,
            binder: null,
            types: signature,
            modifiers: null);

        if (candidate == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_METHOD_MISSING method=" + name +
                " type=" + menuType.FullName + " behavior=that-step-stays-stock");
            return null;
        }

        MethodInfo declared = candidate.DeclaringType == menuType
            ? candidate
            : candidate.DeclaringType?.GetMethod(
                name,
                InstanceFlags | BindingFlags.DeclaredOnly,
                binder: null,
                types: signature,
                modifiers: null) ?? candidate;

        if (!HarmonyPatchTargets.TryRegister(
                declared,
                out HarmonyPatchTargets.TargetRejection rejection))
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_METHOD_REJECTED method=" +
                HarmonyPatchTargets.Describe(declared) +
                " reason=" + rejection + " behavior=that-step-stays-stock");
            return null;
        }

        OperationalLog.Detail(
            _context.Log,
            "[BF-BUILD] MENU_METHOD_TARGET " + HarmonyPatchTargets.Describe(declared) +
            " scope=" + (declared.DeclaringType == menuType ? "concrete" : "base-with-guard"));

        return declared;
    }

    private void PatchMenuLifecycle()
    {
        // Exact name only. A broad fallback could bind a different menu controller entirely, and
        // this module then attributes the wrong window to a builder session.
        Type? menuType = AccessTools.TypeByName(BuildMenuTypeName);

        if (menuType == null)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] START_FAILED reason=build-menu-type-missing expected=" +
                BuildMenuTypeName + " behavior=stock-building");
            return;
        }

        _context.Log.LogInfo(
            "[BF-BUILD] MENU_TYPE_RESOLVED type=" + menuType.FullName);

        // UIBuildMenuController declares Show(StructureBrain.TYPES) and Show(List<TYPES>) but NO
        // parameterless Show. The stock coroutine's `buildMenuInstance.Show()` therefore binds to
        // UIMenuBase.Show(bool immediate = false) — one parameter, taking its default.
        //
        // Looking for Type.EmptyTypes returned null, so this patch was silently never applied: the
        // catalogue was never bound to its session, no timescale token was ever opened, and the
        // stock `Time.timeScale = 0f` at the end of OpenBuildMenu froze the whole world — which is
        // what stopped the other player from moving. The 0.19.6 log proves it: patched=12, zero
        // MENU_BOUND, zero TIMESCALE_SCOPE_ENTER.
        //
        // Both are declared on UIMenuBase and UIBuildMenuController does not override either, so
        // there is no concrete target to reach: this is deliberately a base-type patch. Resolving
        // it on the declaring type is what removes the HarmonyX warning, and both handlers begin
        // with a guard so an unrelated menu costs one comparison.
        MethodInfo? show = ResolveDeclaredMenuMethod(menuType, "Show", new[] { typeof(bool) });
        MethodInfo? hide = ResolveDeclaredMenuMethod(menuType, "Hide", new[] { typeof(bool) });

        if (show != null)
        {
            Patch(show, null, nameof(MenuShownFinalizer));
            _menuShowScoped = true;
        }
        else
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_SHOW_UNSCOPED reason=show-bool-overload-missing " +
                "behavior=no-menu-binding-no-timescale-token");
        }

        if (hide != null)
        {
            Patch(hide, null, nameof(MenuHiddenFinalizer));
        }

        // The two callbacks the window raises. Scoping them is what lets a stock callback on the
        // shared Interaction_PlacementRegion be attributed to the catalogue that fired it.
        MethodInfo? chosen = menuType.GetMethod("ChosenBuilding", InstanceFlags);
        if (chosen != null)
        {
            Patch(chosen, nameof(MenuCallbackPrefix), nameof(MenuCallbackFinalizer));
            _menuCallbackScoped = true;
        }

        MethodInfo? cancelInput = menuType.GetMethod(
            "OnCancelButtonInput",
            InstanceFlags,
            binder: null,
            types: Type.EmptyTypes,
            modifiers: null);

        if (cancelInput != null)
        {
            Patch(cancelInput, nameof(MenuCallbackPrefix), nameof(MenuCallbackFinalizer));
        }

        if (!_menuCallbackScoped)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_CALLBACK_UNSCOPED reason=chosen-building-missing " +
                "behavior=single-catalog-per-sign");
        }
    }

    private static bool MenuCallbackPrefix(object __instance, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        int menuId = UnityLiveness.GetObjectId(__instance);
        if (menuId == 0 || !active._menuToSession.ContainsKey(menuId))
        {
            return true;
        }

        BuilderMenuScope.Enter(menuId);
        __state = new BuildCallState(menuId, CoopPlayerSlot.None);
        return true;
    }

    private static Exception? MenuCallbackFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (__state.Active)
        {
            BuilderMenuScope.Exit();
        }

        return __exception;
    }

    /// <summary>
    /// Hooks the singleton cursor. <c>PlayMove</c> starts a move; <c>ClearPrefabs</c> is the stock
    /// teardown that resets <c>CurrentMode</c> to <c>None</c> and reactivates the moved structure,
    /// and is therefore the single reliable end signal for both confirm and cancel.
    /// </summary>
    private void PatchCursorLifecycle()
    {
        Type? regionType = AccessTools.TypeByName(PlacementRegionTypeName);
        if (regionType == null)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] CURSOR_UNSCOPED reason=placement-region-missing");
            return;
        }

        MethodInfo? playMove = regionType.GetMethod("PlayMove", InstanceFlags);
        if (playMove != null)
        {
            Patch(playMove, nameof(MovePrefix), nameof(MoveFinalizer));
            _moveSupported = true;
        }

        MethodInfo? clearPrefabs = regionType.GetMethod("ClearPrefabs", InstanceFlags);
        if (clearPrefabs != null)
        {
            Patch(clearPrefabs, null, nameof(CursorClearedFinalizer));
        }

        // Read side of the singleton, used by recovery to tell an idle cursor from one that is
        // still positioning something with no cooperative operation behind it.
        _regionInstanceField = regionType.GetField("Instance", StaticFlags);
        _regionCurrentModeField = regionType.GetField("CurrentMode", InstanceFlags);
        _regionStructureToMoveField = regionType.GetField("CurrentStructureToMove", InstanceFlags);

        PatchPlacementLoop(regionType);
    }

    /// <summary>
    /// Scopes the placement loop to the player who is driving the cursor.
    ///
    /// The real callers of <c>PlayMove</c> are inside <c>PlacementRegion</c>'s own placement
    /// coroutines, in the demolish branch:
    /// <c>ClearPrefabs(); StopAllCoroutines(); PlayMove(hoveredStructure);</c>. Because
    /// <c>ClearPrefabs</c> runs first, the cooperative operation was already closed by the time
    /// <c>PlayMove</c> arrived — which is exactly how a move ended up unattributed.
    ///
    /// Opening the callback scope for the duration of each <c>MoveNext</c> fixes both halves: the
    /// teardown knows it is a hand-off rather than the end of the session, and the new move inherits
    /// the owner of the operation that was holding the cursor. Only one player can be inside this
    /// loop at a time, because the cursor is a singleton, so the attribution is not a guess.
    /// </summary>
    private void PatchPlacementLoop(Type regionType)
    {
        int scoped = 0;

        for (int index = 0; index < PlacementLoopMethodNames.Length; index++)
        {
            MethodInfo? loop = regionType.GetMethod(PlacementLoopMethodNames[index], InstanceFlags);
            if (loop == null)
            {
                continue;
            }

            MethodInfo? moveNext;
            try
            {
                moveNext = AccessTools.EnumeratorMoveNext(loop);
            }
            catch
            {
                moveNext = null;
            }

            if (moveNext == null)
            {
                continue;
            }

            Patch(moveNext, nameof(PlacementLoopStepPrefix), nameof(PlacementLoopStepFinalizer));
            scoped++;
        }

        _placementLoopScoped = scoped > 0;

        if (!_placementLoopScoped)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MOVE_SCOPE_UNAVAILABLE reason=placement-loop-not-found " +
                "behavior=in-cursor-moves-refused");
        }
    }

    /// <summary>Placement coroutines of <c>PlacementRegion</c> that can reach <c>PlayMove</c>.</summary>
    private static readonly string[] PlacementLoopMethodNames =
    {
        "PlaceObject",
        "PlaceObject_o"
    };

    private static bool PlacementLoopStepPrefix(out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        CoopPlacementOperation? operation = active?._operation;

        if (active == null || !active._started || operation == null || operation.IsStale)
        {
            return true;
        }

        if (!active._sessions.TryGetValue(
                new BuilderSessionKey(
                    UnityLiveness.GetObjectId(operation.SourceRegion),
                    operation.Slot),
                out BuilderSession session))
        {
            return true;
        }

        // The scope lives for this one MoveNext only; it never spans frames.
        BuilderCallbackScope.Enter(session);
        __state = new BuildCallState(session.RegionId, session.Slot);
        return true;
    }

    private static Exception? PlacementLoopStepFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (__state.Active)
        {
            BuilderCallbackScope.Exit();
        }

        return __exception;
    }

    /// <summary>
    /// True when <c>PlacementRegion.Instance.CurrentMode</c> is anything other than <c>None</c>,
    /// i.e. the singleton cursor is busy. Returns false when the contract is unavailable, so a
    /// missing field can never make recovery invent work.
    /// </summary>
    private bool IsStockCursorBusy()
    {
        if (_regionInstanceField == null || _regionCurrentModeField == null)
        {
            return false;
        }

        try
        {
            object? instance = _regionInstanceField.GetValue(null);
            if (!UnityLiveness.IsAlive(instance))
            {
                return false;
            }

            object? mode = _regionCurrentModeField.GetValue(instance);
            return mode != null && Convert.ToInt32(mode, CultureInfo.InvariantCulture) != 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Structure the singleton cursor currently holds, or null.</summary>
    private object? ReadStockStructureToMove()
    {
        if (_regionInstanceField == null || _regionStructureToMoveField == null)
        {
            return null;
        }

        try
        {
            object? instance = _regionInstanceField.GetValue(null);
            return !UnityLiveness.IsAlive(instance)
                ? null
                : _regionStructureToMoveField.GetValue(instance);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Subscribes to <c>PlacementRegion.OnBuildingPlaced</c>, the static event the stock code fires
    /// once a placement or move is committed. This is the confirmation signal, so an operation that
    /// ends without it is treated as cancelled and its original pose restored.
    /// </summary>
    private void BindConfirmationSignal()
    {
        try
        {
            Type? regionType = AccessTools.TypeByName(PlacementRegionTypeName);
            _placedEvent = regionType?.GetEvent("OnBuildingPlaced", StaticFlags);

            if (_placedEvent?.EventHandlerType == null)
            {
                return;
            }

            MethodInfo? handler = typeof(CoopBuildingFeature)
                .GetMethod(nameof(OnBuildingPlacedSignal), StaticFlags);

            if (handler == null)
            {
                return;
            }

            _placedHandler = Delegate.CreateDelegate(_placedEvent.EventHandlerType, handler);
            _placedEvent.AddEventHandler(null, _placedHandler);
            _confirmSignalBound = true;
        }
        catch (Exception exception)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] CONFIRM_SIGNAL_UNAVAILABLE error=" +
                BfText.Sanitize(BfText.Unwrap(exception).Message));
        }
    }

    private void UnbindConfirmationSignal()
    {
        if (_placedEvent == null || _placedHandler == null)
        {
            return;
        }

        try
        {
            _placedEvent.RemoveEventHandler(null, _placedHandler);
        }
        catch
        {
        }

        _placedEvent = null;
        _placedHandler = null;
        _confirmSignalBound = false;
    }

    /// <summary>Stock confirmation. Marks the in-flight operation committed.</summary>
    private static void OnBuildingPlacedSignal(int structureId)
    {
        CoopBuildingFeature? active = _active;
        CoopPlacementOperation? operation = active?._operation;

        if (active == null || operation == null)
        {
            return;
        }

        operation.Confirmed = true;
        operation.State = CoopPlacementOperationState.Confirming;

        active._placements++;

        active._context.Log.LogInfo(
            "[BF-BUILD] OPERATION_CONFIRMED id=" +
            operation.OperationId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(operation.Slot) +
            " kind=" + (operation.IsMove ? "move" : "place") +
            " structureId=" + structureId.ToString(CultureInfo.InvariantCulture) +
            " cost=stock save=stock");
    }

    // ---- session lifecycle -------------------------------------------------------------------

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
            return true;
        }

        int regionId = UnityLiveness.GetObjectId(__instance);
        BuilderSessionKey key = new(regionId, slot);

        // No reservation on the region. A Build sign is only an entry point: the catalogue window it
        // opens is instantiated per interaction, so both players can browse the same sign at once.
        // Reserving it here is what made the second player's interaction bounce off with
        // REGION_BUSY. What genuinely cannot be shared is the singleton cursor, and that is claimed
        // later, in PlaceBuilding and PlayMove.
        if (active._sessions.ContainsKey(key))
        {
            // This player already has a catalogue open on this sign; the stock path reopens it.
            return true;
        }

        // One catalogue at a time — a limit of the game, not a policy choice. UINavigatorNew is a
        // singleton with a single _currentSelectable and a single UI input owner, so a second
        // catalogue can be instantiated but never navigated: both windows would fight for the same
        // focus. Refusing here is visible and destroys nothing; the other player keeps walking,
        // keeps their HUD and keeps their own prompt.
        foreach (KeyValuePair<BuilderSessionKey, BuilderSession> pair in active._sessions)
        {
            bool stale = !FollowerSceneGeneration.IsCurrent(pair.Value.Generation) ||
                !UnityLiveness.IsAlive(pair.Value.Owner);

            if (pair.Key.Slot == slot || stale)
            {
                continue;
            }

            active._refusals++;

            active._context.Log.LogInfo(
                "[BF-BUILD] CATALOG_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(pair.Key.Slot) +
                " reason=single-ui-navigator behavior=other-player-keeps-playing");

            active.ShowBusyHint(__instance, pair.Key.Slot);
            return false;
        }

        active._sessions[key] = new BuilderSession(
            key.RegionId,
            __instance,
            owner!,
            slot,
            FollowerSceneGeneration.Current);

        active.PublishWorldOwnership(__instance, slot, "build-region");

        // The context is picked up by the OpenBuildMenu postfix, inside this same synchronous call,
        // and from there travels with the coroutine's own state machine.
        active._pendingOpenContext = new BuilderMenuOpenContext(
            ++active._openContextIds,
            key.RegionId,
            __instance,
            owner!,
            slot);

        active._context.Log.LogInfo(
            "[BF-BUILD] SESSION_BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " region=" + UnityLiveness.Describe(__instance) +
            " context=" + active._openContextIds.ToString(CultureInfo.InvariantCulture) +
            " inputOwner=" + active.DescribeInputOwner() +
            " mode=OpeningCatalog");

        __state = new BuildCallState(regionId, slot);
        return true;
    }

    private static Exception? EnterFinalizer(Exception? __exception, BuildCallState __state)
    {
        CoopBuildingFeature? active = _active;
        if (active != null)
        {
            // A context nobody claimed must not leak into the next opening.
            active._pendingOpenContext = null;
        }

        if (__exception != null && __state.Active)
        {
            active?.EndSession(new BuilderSessionKey(__state.RegionId, __state.Slot), "enter-threw");
        }

        return __exception;
    }

    /// <summary>
    /// The catalogue window became visible. Bind it to the session that has no menu yet — that is
    /// the one whose OpenBuildMenu coroutine just reached Show — and open its timescale token.
    /// </summary>
    private static void MenuShownFinalizer(object __instance)
    {
        // This sits on UIMenuBase.Show(bool), so every menu in the game reaches it. Anything that is
        // not the catalogue our own coroutine is opening right now leaves on this comparison.
        if (!BuilderMenuCreationScope.IsActive)
        {
            return;
        }

        _active?.BindMenuToPendingSession(__instance);
    }

    private void BindMenuToPendingSession(object menu)
    {
        if (!_started || !UnityLiveness.IsAlive(menu))
        {
            return;
        }

        int menuId = UnityLiveness.GetObjectId(menu);
        if (menuId == 0 || _menuToSession.ContainsKey(menuId))
        {
            return;
        }

        // The opening that produced this window is the coroutine step currently executing. There is
        // no search: two interleaved openings each carry their own context.
        BuilderMenuOpenContext? context = BuilderMenuCreationScope.Current;
        if (context == null || context.IsStale)
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_UNATTRIBUTED reason=" +
                (context == null ? "no-open-context" : "stale-open-context") +
                " behavior=menu-left-unbound");
            return;
        }

        int regionId = context.RegionId;
        BuilderSessionKey key = new(regionId, context.Slot);
        if (!_sessions.TryGetValue(key, out BuilderSession session))
        {
            _context.Log.LogWarning(
                "[BF-BUILD] MENU_UNATTRIBUTED reason=session-gone owner=" +
                CoopPlayerRegistry.DescribeSlot(context.Slot) +
                " behavior=menu-left-unbound");
            return;
        }

        context.Consumed = true;

        _sessions[key] = session.WithMenu(menuId, menu).WithMode(CoopBuilderMode.Browse);
        _menuToSession[menuId] = key;

        EnterTimeScaleToken(menuId, menu, session.Slot);
        PublishUiOwnership(menu, session.Slot, "build-menu");

        // The catalogue reads its input from the single UINavigatorNew.AllowInputOnlyFromPlayer, so
        // the window is only really this player's if the navigator says so too. Asserting it here
        // is what stops the indicator naming one player while the other drives the menu.
        bool inputAsserted = NavigatorOwnershipCoordinator.AssertOwner(session.Owner);

        _context.Log.LogInfo(
            "[BF-BUILD] MENU_BOUND owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " context=" + context.ContextId.ToString(CultureInfo.InvariantCulture) +
            " menu=" + UnityLiveness.Describe(menu) +
            " inputOwner=" + DescribeInputOwner() +
            " asserted=" + BfText.Bool(inputAsserted) +
            " resolution=coroutine-context");
    }

    private static void MenuHiddenFinalizer(object __instance)
    {
        // Declared on UIMenuBase, so every menu in the game arrives here. Anything this module never
        // registered leaves on the dictionary lookup inside OnMenuHidden; nothing else is touched.
        CoopBuildingFeature? active = _active;
        if (active == null || active._menuToSession.Count == 0)
        {
            return;
        }

        active.OnMenuHidden(__instance);
    }

    private void OnMenuHidden(object menu)
    {
        int menuId = UnityLiveness.GetObjectId(menu);
        if (menuId == 0)
        {
            return;
        }

        // Only this menu's token. A Hide on an unregistered menu, or a duplicate Hide, is a no-op.
        ExitTimeScaleToken(menuId, "menu-hidden");

        if (!_menuToSession.TryGetValue(menuId, out BuilderSessionKey key))
        {
            return;
        }

        _menuToSession.Remove(menuId);

        // Only this owner's session loses its menu. The other player's catalogue on the same Build
        // sign is a different key and is untouched.
        if (_sessions.TryGetValue(key, out BuilderSession session))
        {
            _sessions[key] = session.WithMenu(0, null);
        }

        RemoveOwnership(menu);
    }

    // ---- placement --------------------------------------------------------------------------

    /// <summary>
    /// A building was chosen in a catalogue. This is where the singleton cursor is claimed, before
    /// the stock body calls <c>PlacementRegion.Play</c>. The owner comes from the session bound to
    /// the region, and the callback scope carries it into the stock call.
    /// </summary>
    private static bool PlaceBuildingPrefix(object __instance, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        // Both players' catalogues call PlaceBuilding on the same Interaction_PlacementRegion, so
        // the instance says nothing about the owner. The menu that fired the callback does.
        if (!active.TryResolveSessionFromMenuScope(
                __instance,
                out BuilderSessionKey key,
                out BuilderSession session))
        {
            return true;
        }

        if (!active.TryClaimCursor(session.Owner, session.Slot, session.Region, null, out CoopPlacementOperation? operation))
        {
            // Refused: the other player is driving the cursor. Their catalogue stays open.
            return false;
        }

        operation!.State = CoopPlacementOperationState.Positioning;
        active._sessions[key] = session.WithMode(CoopBuilderMode.PositionNew);

        BuilderCallbackScope.Enter(session);
        __state = new BuildCallState(key.RegionId, session.Slot);
        return true;
    }

    /// <summary>
    /// Resolves which player's catalogue produced the stock callback currently running.
    ///
    /// The menu instance is the only reliable signal: with two catalogues open on one Build sign,
    /// the interaction instance is shared and the session table has two entries for it.
    /// </summary>
    private bool TryResolveSessionFromMenuScope(
        object region,
        out BuilderSessionKey key,
        out BuilderSession session)
    {
        key = default;
        session = default;

        int menuId = BuilderMenuScope.CurrentMenuId;
        if (menuId != 0 &&
            _menuToSession.TryGetValue(menuId, out key) &&
            _sessions.TryGetValue(key, out session))
        {
            return true;
        }

        // No menu scope: only safe when this region has exactly one session, which is the
        // single-player and one-catalogue case.
        int regionId = UnityLiveness.GetObjectId(region);
        int matches = 0;

        foreach (KeyValuePair<BuilderSessionKey, BuilderSession> pair in _sessions)
        {
            if (pair.Key.RegionId != regionId)
            {
                continue;
            }

            matches++;
            if (matches > 1)
            {
                OperationalLog.Detail(
                    _context.Log,
                    "[BF-BUILD] CALLBACK_OWNER_AMBIGUOUS region=" +
                    regionId.ToString(CultureInfo.InvariantCulture) +
                    " sessions=" + matches.ToString(CultureInfo.InvariantCulture) +
                    " behavior=stock");
                return false;
            }

            key = pair.Key;
            session = pair.Value;
        }

        return matches == 1;
    }

    private static Exception? PlaceBuildingFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (!__state.Active)
        {
            return __exception;
        }

        BuilderCallbackScope.Exit();

        if (__exception != null)
        {
            _active?.EndOperation("place-threw", CoopPlacementOperationState.Failed, CoopPlacementEndReason.Failed);
        }

        return __exception;
    }

    /// <summary>
    /// Moving an existing building. The owner comes from the callback scope when the move was
    /// started from inside a catalogue callback, and otherwise from the single session that owns the
    /// region — never from "there happens to be one session".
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

        if (BuilderCallbackScope.Current is not BuilderSession session)
        {
            // Nothing owns this call. With one player, or with no cooperative session open at all,
            // there is no cooperative flow to protect and the stock path is correct.
            if (!active._context.Players.HasBothPlayers || active._sessions.Count == 0)
            {
                OperationalLog.Detail(
                    active._context.Log,
                    "[BF-BUILD] MOVE_UNSCOPED reason=no-coop-session behavior=stock");
                return true;
            }

            // Two players with a cooperative catalogue open: letting this through would move a
            // building with no cursor claim, no reservation, no captured pose and no owner, so it
            // is refused. Only this attempt is blocked; the structure and both catalogues stay.
            active._refusals++;

            active._context.Log.LogWarning(
                "[BF-BUILD] MOVE_OWNER_UNRESOLVED sessions=" +
                active._sessions.Count.ToString(CultureInfo.InvariantCulture) +
                " scoped=" + BfText.Bool(active._placementLoopScoped) +
                " behavior=move-refused structure=preserved catalog=preserved");

            return false;
        }

        if (!active.TryClaimCursor(
                session.Owner,
                session.Slot,
                session.Region,
                structure,
                out CoopPlacementOperation? operation))
        {
            return false;
        }

        // Capture the exact pose and active state so an unconfirmed end restores it.
        if (structure is Component component && component.transform != null)
        {
            operation!.OriginalPosition = component.transform.position;
            operation.OriginalRotation = component.transform.localRotation;
            operation.OriginalActiveState = component.gameObject != null && component.gameObject.activeSelf;
        }

        operation!.State = CoopPlacementOperationState.Positioning;
        active._sessions[new BuilderSessionKey(session.RegionId, session.Slot)] =
            session.WithMode(CoopBuilderMode.MoveExisting);

        active.PublishWorldOwnership(structure, session.Slot, "build-move");

        active._context.Log.LogInfo(
            "[BF-BUILD] MOVE_BEGIN owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " structure=" + UnityLiveness.Describe(structure) +
            " originalPose=captured validation=stock");

        __state = new BuildCallState(session.RegionId, session.Slot);
        return true;
    }

    private static Exception? MoveFinalizer(Exception? __exception, BuildCallState __state)
    {
        if (__exception != null && __state.Active)
        {
            _active?.EndOperation("move-threw", CoopPlacementOperationState.Failed, CoopPlacementEndReason.Failed);
        }

        return __exception;
    }

    /// <summary>
    /// The stock cursor teardown ran: <c>CurrentMode</c> is back to <c>None</c> and a moved
    /// structure has been reactivated. This is the single end signal for both confirm and cancel,
    /// so the operation closes here and restores the pose when no confirmation was seen.
    /// </summary>
    private static void CursorClearedFinalizer()
    {
        CoopBuildingFeature? active = _active;
        if (active?._operation == null)
        {
            return;
        }

        active.BeginSignalChain();

        bool confirmed = active._operation.Confirmed;

        // This is the one signal the stock code always emits, so it is where a unified session is
        // put back on its catalogue — for a cancelled preview exactly as for a committed one.
        active.EndOperation(
            confirmed ? "confirmed" : "cursor-cleared",
            confirmed
                ? CoopPlacementOperationState.Completed
                : CoopPlacementOperationState.Cancelled,
            confirmed
                ? CoopPlacementEndReason.Confirmed
                : CoopPlacementEndReason.PreviewCancelled);
    }

    /// <summary>
    /// Captures where this cancellation started, before the stock body runs.
    ///
    /// This has to happen in the prefix: by the time the finalizer runs, <c>ClearPrefabs</c> may
    /// already have ended the operation and returned the session to its catalogue, at which point
    /// the state reads exactly like a fresh cancel from the catalogue.
    /// </summary>
    private static bool CatalogCancelPrefix(object __instance, out BuildCallState __state)
    {
        __state = BuildCallState.Inactive;

        CoopBuildingFeature? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        // Which catalogue cancelled: the window that raised OnCancel, not just the shared region.
        if (!active.TryResolveSessionFromMenuScope(
                __instance,
                out BuilderSessionKey key,
                out BuilderSession session))
        {
            return true;
        }

        active.BeginSignalChain();

        // The cursor only belongs to this cancel when the in-flight operation is this owner's.
        bool cursorHeld = active._operation != null &&
            !active._operation.IsStale &&
            active._operation.Slot == session.Slot &&
            UnityLiveness.GetObjectId(active._operation.SourceRegion) == key.RegionId;

        CoopCancelOrigin origin = CoopBuilderCancelArbiter.Classify(session.Mode, cursorHeld);

        __state = new BuildCallState(key.RegionId, session.Slot, origin);
        return true;
    }

    /// <summary>
    /// Acts on the captured origin. One user cancellation reaches here at most once as a real
    /// decision: a signal whose chain already returned this region is inert.
    /// </summary>
    private static Exception? CatalogCancelFinalizer(Exception? __exception, BuildCallState __state)
    {
        CoopBuildingFeature? active = _active;
        if (active == null || !active._started || !__state.Active)
        {
            return __exception;
        }

        int regionId = __state.RegionId;
        BuilderSessionKey key = new(regionId, __state.Slot);
        CoopCancelOutcome outcome = active._cancelArbiter.Resolve(__state.CancelOrigin, key);

        if (outcome == CoopCancelOutcome.AlreadyReturned)
        {
            // ClearPrefabs already handled this cancellation. The session stays open, on its
            // catalogue, with exactly one window.
            OperationalLog.Detail(
                active._context.Log,
                "[BF-BUILD] CANCEL_DUPLICATE_SUPPRESSED owner=" +
                CoopPlayerRegistry.DescribeSlot(__state.Slot) +
                " origin=" + __state.CancelOrigin +
                " behavior=session-kept");
            return __exception;
        }

        bool unified = active._context.Config.UnifiedBuildEditMode.Value;

        if (outcome == CoopCancelOutcome.ReturnToCatalog)
        {
            if (active._sessions.TryGetValue(key, out BuilderSession session))
            {
                active._sessions[key] = session.WithMode(CoopBuilderMode.ReturningToBrowse);
            }

            // An unconfirmed preview always restores; EndOperation is what reopens the catalogue
            // and records the return, so this path never opens a second window.
            active.EndOperation(
                "cancelled",
                CoopPlacementOperationState.Cancelled,
                CoopPlacementEndReason.PreviewCancelled);

            if (unified)
            {
                return __exception;
            }

            active.EndSession(key, "cancelled");
            return __exception;
        }

        // The player was on the catalogue: this cancel closes the session.
        active.EndOperation(
            "catalog-closed",
            CoopPlacementOperationState.Cancelled,
            CoopPlacementEndReason.CatalogClosed);

        active.EndSession(key, "catalog-closed");
        return __exception;
    }

    // ---- singleton cursor arbitration ---------------------------------------------------------

    /// <summary>
    /// Claims the singleton cursor for one player. Both new placement and movement come through
    /// here, so two catalogues can never drive <c>PlacementRegion.Instance</c> at the same time.
    /// </summary>
    private bool TryClaimCursor(
        object owner,
        CoopPlayerSlot slot,
        object region,
        object? movedStructure,
        out CoopPlacementOperation? operation)
    {
        operation = null;

        if (_operation != null && _operation.HoldsCursor && !_operation.IsStale)
        {
            _refusals++;

            _context.Log.LogInfo(
                "[BF-BUILD] CURSOR_BUSY owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " heldBy=" + CoopPlayerRegistry.DescribeSlot(_operation.Slot) +
                " behavior=catalog-stays-open");

            PublishWorldOwnership(region, _operation.Slot, "cursor-busy");
            return false;
        }

        if (!_context.GlobalSurfaces.TryAcquire(
                CoopGlobalSurface.BuildCatalog,
                owner,
                slot,
                movedStructure ?? region))
        {
            _refusals++;
            return false;
        }

        if (movedStructure != null &&
            !_context.Reservations.TryAcquire(
                movedStructure,
                owner,
                slot,
                CoopReservationKind.MoveBuilding,
                CoopReservationPolicy.UntilMenuClose))
        {
            _context.GlobalSurfaces.Release(
                CoopGlobalSurface.BuildCatalog, slot, "move-reservation-refused");
            _refusals++;
            return false;
        }

        operation = new CoopPlacementOperation(
            ++_operationIds,
            owner,
            slot,
            region,
            null,
            movedStructure,
            Time.unscaledTime)
        {
            State = CoopPlacementOperationState.WaitingForCursor
        };

        _operation = operation;

        // PlacementRegion's placement loop reads its buttons through
        // InputManager.Gameplay.Get...(UINavigatorNew.Instance.AllowInputOnlyFromPlayer), so the
        // cursor only answers to this player if the navigator names them. This is what let the
        // owner open the catalogue and then be unable to move the preview.
        bool inputAsserted = NavigatorOwnershipCoordinator.AssertOwner(owner);

        _context.Log.LogInfo(
            "[BF-BUILD] CURSOR_CLAIMED id=" +
            operation.OperationId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " kind=" + (movedStructure != null ? "move" : "place") +
            " inputOwner=" + DescribeInputOwner() +
            " asserted=" + BfText.Bool(inputAsserted));

        return true;
    }

    /// <summary>Player the singleton navigator currently routes UI and cursor input to.</summary>
    private string DescribeInputOwner()
    {
        object? owner = NavigatorOwnershipCoordinator.CurrentInputOwner();
        if (owner == null)
        {
            return "none";
        }

        CoopPlayerSlot slot = _context.Players.ResolveSlot(owner);
        return slot != CoopPlayerSlot.None
            ? CoopPlayerRegistry.DescribeSlot(slot)
            : UnityLiveness.Describe(owner);
    }

    /// <summary>
    /// Ends the in-flight operation. Restores the moved structure's original pose unless the stock
    /// confirmation signal was seen, and always releases the cursor surface and the reservation.
    /// </summary>
    /// <summary>
    /// Ends the in-flight cursor operation.
    ///
    /// The exit path matters, not only whether the placement was confirmed: a preview the player
    /// cancelled and a placement they committed both leave the cursor and both must put a unified
    /// session back on its catalogue, whereas closing the catalogue itself must not reopen it.
    /// </summary>
    private void EndOperation(
        string reason,
        CoopPlacementOperationState finalState,
        CoopPlacementEndReason endReason)
    {
        CoopPlacementOperation? operation = _operation;
        if (operation == null)
        {
            return;
        }

        _operation = null;
        operation.State = finalState;

        bool restore = !operation.Confirmed && operation.IsMove;

        if (restore &&
            UnityLiveness.IsAlive(operation.MovedStructure) &&
            operation.MovedStructure is Component component &&
            component.transform != null)
        {
            try
            {
                component.transform.position = operation.OriginalPosition;
                component.transform.localRotation = operation.OriginalRotation;

                // ClearPrefabs already reactivates the structure, but an abort that never reached it
                // must not leave the building invisible.
                if (component.gameObject != null && !component.gameObject.activeSelf)
                {
                    component.gameObject.SetActive(operation.OriginalActiveState);
                }
            }
            catch
            {
            }
        }

        if (operation.IsMove)
        {
            _context.Reservations.Release(
                operation.MovedStructure, operation.Slot, CoopReservationKind.MoveBuilding);
            RemoveOwnership(operation.MovedStructure);
        }

        _context.GlobalSurfaces.Release(CoopGlobalSurface.BuildCatalog, operation.Slot, reason);

        _context.Log.LogInfo(
            "[BF-BUILD] OPERATION_END id=" +
            operation.OperationId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + CoopPlayerRegistry.DescribeSlot(operation.Slot) +
            " state=" + finalState +
            " endReason=" + endReason +
            " confirmed=" + BfText.Bool(operation.Confirmed) +
            " restored=" + BfText.Bool(restore) +
            " reason=" + BfText.Sanitize(reason));

        // Unified mode keeps the owner in the mode after the cursor is done, whether they committed
        // the placement or cancelled the preview. Closing the catalogue, a scene change, recovery
        // and teardown all end the mode instead.
        bool returns = endReason == CoopPlacementEndReason.Confirmed ||
            endReason == CoopPlacementEndReason.PreviewCancelled;

        if (!returns || !_context.Config.UnifiedBuildEditMode.Value)
        {
            return;
        }

        BuilderSessionKey key = new(UnityLiveness.GetObjectId(operation.SourceRegion), operation.Slot);

        // The stock cancel path emits both ClearPrefabs and Interaction_PlacementRegion.Cancel in
        // the same chain. Recording the return here makes the second signal a no-op, so one
        // cancellation can never open two catalogues nor close the session it just reopened.
        if (!_cancelArbiter.TryRecordReturn(key))
        {
            return;
        }

        ReturnToCatalog(
            key,
            endReason == CoopPlacementEndReason.Confirmed ? "post-confirm" : "post-preview-cancel");
    }

    /// <summary>
    /// Decides what each cancel signal means. Pure logic, so the two-signal sequence is covered by
    /// the smoke tests rather than only by reading the source.
    /// </summary>
    private readonly CoopBuilderCancelArbiter _cancelArbiter = new();

    private void BeginSignalChain()
    {
        _cancelArbiter.BeginChain(Time.frameCount);
    }

    /// <summary>
    /// Puts the owner back on the catalogue after a confirm or a first-level cancel.
    ///
    /// The stock placement path closes the catalogue window, so returning means re-running the
    /// interaction's own OpenBuildMenu rather than flipping an internal enum. If that entry point is
    /// unavailable the session is closed instead, so the mode never claims to be active without UI.
    /// </summary>
    private void ReturnToCatalog(BuilderSessionKey key, string reason)
    {
        if (!_sessions.TryGetValue(key, out BuilderSession session))
        {
            return;
        }

        if (!_context.Config.UnifiedBuildEditMode.Value)
        {
            EndSession(key, reason);
            return;
        }

        // Menu still open: nothing to reopen, just go back to browsing it.
        if (session.MenuId != 0 && UnityLiveness.IsActiveComponent(session.Menu))
        {
            _sessions[key] = session.WithMode(CoopBuilderMode.Browse);
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] MODE_RETAINED owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
                " next=browse reason=" + BfText.Sanitize(reason));
            return;
        }

        if (!TryReopenCatalog(session))
        {
            _context.Log.LogInfo(
                "[BF-BUILD] UNIFIED_EXIT owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
                " reason=catalog-reopen-unavailable behavior=stock-close");
            EndSession(key, "unified-reopen-unavailable");
            return;
        }

        _sessions[key] = session.WithMenu(0, null).WithMode(CoopBuilderMode.OpeningCatalog);

        _context.Log.LogInfo(
            "[BF-BUILD] CATALOG_REOPENED owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " reason=" + BfText.Sanitize(reason));
    }

    /// <summary>
    /// Re-runs the interaction's own catalogue coroutine for this owner, which is the stock way the
    /// window is created. A new menu instance is bound by MenuShownFinalizer as usual.
    /// </summary>
    private bool TryReopenCatalog(BuilderSession session)
    {
        try
        {
            if (!UnityLiveness.IsAlive(session.Region) || !UnityLiveness.IsAlive(session.Owner))
            {
                return false;
            }

            _openBuildMenuMethod ??= AccessTools
                .TypeByName(PlacementRegionInteractionTypeName)
                ?.GetMethod("OpenBuildMenu", InstanceFlags);

            if (_openBuildMenuMethod == null || session.Region is not MonoBehaviour behaviour)
            {
                return false;
            }

            // A reopening is a new opening: it gets its own context, bound to the same session, so
            // the window it produces is attributed exactly like the first one was.
            _pendingOpenContext = new BuilderMenuOpenContext(
                ++_openContextIds,
                session.RegionId,
                session.Region,
                session.Owner,
                session.Slot);

            object? routine = _openBuildMenuMethod.Invoke(session.Region, null);
            if (routine is not System.Collections.IEnumerator enumerator)
            {
                _pendingOpenContext = null;
                return false;
            }

            // The postfix binds the context when the plugin patched OpenBuildMenu; when it did not,
            // this direct binding keeps the reopened window attributable anyway.
            if (_pendingOpenContext != null)
            {
                BuilderMenuOpenContext context = _pendingOpenContext;
                _pendingOpenContext = null;
                _openContexts.Remove(enumerator);
                _openContexts.Add(enumerator, context);
            }

            behaviour.StartCoroutine(enumerator);
            return true;
        }
        catch (Exception exception)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] CATALOG_REOPEN_FAILED error=" +
                BfText.Sanitize(BfText.Unwrap(exception).Message));
            return false;
        }
    }

    private MethodInfo? _openBuildMenuMethod;

    /// <summary>
    /// Coroutine state machine → the opening that created it. A weak table, so a coroutine the game
    /// abandons is collected without this feature holding it alive.
    /// </summary>
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, BuilderMenuOpenContext>
        _openContexts = new();

    private BuilderMenuOpenContext? _pendingOpenContext;
    private int _openContextIds;
    private bool _catalogCorrelationBound;
    private bool _placementLoopScoped;
    private bool _menuCallbackScoped;
    private bool _menuShowScoped;
    private bool _hudScoped;
    private FieldInfo? _regionInstanceField;
    private FieldInfo? _regionCurrentModeField;
    private FieldInfo? _regionStructureToMoveField;

    private void EndSession(BuilderSessionKey key, string reason)
    {
        if (!_sessions.TryGetValue(key, out BuilderSession session))
        {
            return;
        }

        _sessions.Remove(key);

        if (session.MenuId != 0)
        {
            _menuToSession.Remove(session.MenuId);
            ExitTimeScaleToken(session.MenuId, reason);
            RemoveOwnership(session.Menu);
        }

        _context.Reservations.Release(
            session.Region, session.Slot, CoopReservationKind.PlaceBuilding);

        RemoveOwnership(session.Region);

        // Not verbose-gated: the 0.19.5 log had SESSION_BEGIN lines and no way at all to tell
        // whether a session had ended, which is precisely what the reported hand-over needed.
        _context.Log.LogInfo(
            "[BF-BUILD] SESSION_END owner=" + CoopPlayerRegistry.DescribeSlot(session.Slot) +
            " reason=" + BfText.Sanitize(reason) +
            " sessionsLeft=" + _sessions.Count.ToString(CultureInfo.InvariantCulture) +
            " menusLeft=" + _menuToSession.Count.ToString(CultureInfo.InvariantCulture) +
            " tokensLeft=" + _timeScaleTokens.Count.ToString(CultureInfo.InvariantCulture) +
            " inputOwner=" + DescribeInputOwner());
    }

    // ---- timescale tokens ---------------------------------------------------------------------

    /// <summary>
    /// Opens a token for one menu instance. The stock coroutine sets <c>Time.timeScale = 0f</c>
    /// after <c>Show</c> returns, so the value is only corrected from <see cref="Tick"/>, once the
    /// coroutine has had its frame.
    /// </summary>
    private void EnterTimeScaleToken(int menuId, object menu, CoopPlayerSlot slot)
    {
        if (!_context.Players.HasBothPlayers || _timeScaleTokens.ContainsKey(menuId))
        {
            // Single player keeps the stock freeze; re-entry never duplicates a token.
            return;
        }

        if (_timeScaleTokens.Count == 0)
        {
            _capturedTimeScale = Time.timeScale > 0.01f ? Time.timeScale : 1.0f;
        }

        _timeScaleTokens[menuId] = new TimeScaleToken(
            menu, slot, _capturedTimeScale, FollowerSceneGeneration.Current);

        // The stock coroutine sets Time.timeScale = 0f right after Show returns, i.e. after this
        // finalizer. The Tick enforcement is what actually unfreezes the other player; enforcing
        // here as well closes the gap when a freeze was already in place.
        EnforceTimeScaleTokens();

        _context.Log.LogInfo(
            "[BF-BUILD] TIMESCALE_SCOPE_ENTER owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " menu=" + UnityLiveness.Describe(menu) +
            " tokens=" + _timeScaleTokens.Count.ToString(CultureInfo.InvariantCulture) +
            " captured=" + _capturedTimeScale.ToString("0.##", CultureInfo.InvariantCulture));
    }

    private void ExitTimeScaleToken(int menuId, string reason)
    {
        if (!_timeScaleTokens.TryGetValue(menuId, out TimeScaleToken token))
        {
            // Hide on an unregistered menu, or a duplicate Hide, consumes nothing.
            return;
        }

        _timeScaleTokens.Remove(menuId);

        if (_timeScaleTokens.Count > 0)
        {
            // The other player's menu is still open; the world keeps running.
            OperationalLog.Detail(
                _context.Log,
                "[BF-BUILD] TIMESCALE_SCOPE_EXIT owner=" +
                CoopPlayerRegistry.DescribeSlot(token.Slot) +
                " remaining=" + _timeScaleTokens.Count.ToString(CultureInfo.InvariantCulture));
            return;
        }

        RestoreTimeScale(token.CapturedScale, reason, "EXIT");
    }

    private int ReleaseAllTimeScaleTokens(string reason)
    {
        if (_timeScaleTokens.Count == 0)
        {
            return 0;
        }

        int released = _timeScaleTokens.Count;
        _timeScaleTokens.Clear();
        RestoreTimeScale(_capturedTimeScale, reason, "RECOVERED");
        return released;
    }

    private void RestoreTimeScale(float value, string reason, string marker)
    {
        try
        {
            // Only intervene while the freeze is still in place, so a legitimate later change by
            // another system is not overwritten.
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = value;
            }
        }
        catch
        {
        }

        _context.Log.LogInfo(
            "[BF-BUILD] TIMESCALE_SCOPE_" + marker +
            " reason=" + BfText.Sanitize(reason) +
            " restored=" + value.ToString("0.##", CultureInfo.InvariantCulture));
    }

    private void EnforceTimeScaleTokens()
    {
        if (_timeScaleTokens.Count == 0)
        {
            return;
        }

        try
        {
            if (Time.timeScale < 0.01f)
            {
                Time.timeScale = _capturedTimeScale;
            }
        }
        catch
        {
        }
    }

    // ---- ownership ----------------------------------------------------------------------------

    private void PublishUiOwnership(object? target, CoopPlayerSlot slot, string kind)
    {
        if (target != null &&
            _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.PublishUiOwnership(target, slot, kind, FeatureId);
        }
    }

    private void PublishWorldOwnership(object? target, CoopPlayerSlot slot, string kind)
    {
        if (target != null &&
            _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.PublishWorldOwnership(target, slot, kind, FeatureId);
        }
    }

    private void RemoveOwnership(object? target)
    {
        if (target != null &&
            _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.RemovePublication(target);
        }
    }

    /// <summary>Transient "in use by" marker for a refused player. Destroys nothing.</summary>
    private void ShowBusyHint(object? target, CoopPlayerSlot holder)
    {
        if (target != null &&
            _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators))
        {
            indicators!.ShowBusyHint(target, holder, "catalog-busy");
        }
    }

    // ---- recovery -----------------------------------------------------------------------------

    /// <summary>Counts the building invariants a healthy runtime must never violate.</summary>
    internal int ValidateRuntimeState()
    {
        int invalid = 0;

        foreach (BuilderSession session in _sessions.Values)
        {
            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Owner) ||
                !UnityLiveness.IsAlive(session.Region))
            {
                invalid++;
                continue;
            }

            // A session that believes it has a menu whose object is gone.
            if (session.MenuId != 0 && !UnityLiveness.IsAlive(session.Menu))
            {
                invalid++;
            }
        }

        // A token whose menu died, or from a previous generation.
        foreach (KeyValuePair<int, TimeScaleToken> pair in _timeScaleTokens)
        {
            if (!UnityLiveness.IsAlive(pair.Value.Menu) ||
                !FollowerSceneGeneration.IsCurrent(pair.Value.Generation))
            {
                invalid++;
            }
        }

        // A menu registered against a session that no longer exists.
        foreach (KeyValuePair<int, BuilderSessionKey> pair in _menuToSession)
        {
            if (!_sessions.ContainsKey(pair.Value))
            {
                invalid++;
            }
        }

        if (_operation != null && _operation.IsStale)
        {
            invalid++;
        }

        // The cursor surface held with no operation behind it.
        if (_operation == null &&
            _context.GlobalSurfaces.GetHolder(CoopGlobalSurface.BuildCatalog) != CoopPlayerSlot.None)
        {
            invalid++;
        }

        // The stock singleton is positioning something and no cooperative operation claims it. That
        // is exactly the state that used to let the other player start a second placement.
        if (_operation == null && IsStockCursorBusy())
        {
            invalid++;
        }

        // A structure the cursor deactivated while no move is running: it would stay invisible.
        if (_operation is not { IsMove: true } && ReadStockStructureToMove() != null)
        {
            invalid++;
        }

        return invalid;
    }

    /// <summary>Releases exactly the invalid state counted above, restoring unconfirmed work.</summary>
    internal int ReleaseInvalidState()
    {
        int released = 0;

        if (_operation != null && _operation.IsStale)
        {
            EndOperation("recovery", CoopPlacementOperationState.Cancelled, CoopPlacementEndReason.Recovery);
            released++;
        }

        _staleBuffer.Clear();

        foreach (KeyValuePair<int, TimeScaleToken> pair in _timeScaleTokens)
        {
            if (!UnityLiveness.IsAlive(pair.Value.Menu) ||
                !FollowerSceneGeneration.IsCurrent(pair.Value.Generation))
            {
                _staleBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            ExitTimeScaleToken(_staleBuffer[index], "recovery");
            released++;
        }

        _staleBuffer.Clear();

        foreach (KeyValuePair<BuilderSessionKey, BuilderSession> pair in _sessions)
        {
            BuilderSession session = pair.Value;
            if (!FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !UnityLiveness.IsAlive(session.Owner) ||
                !UnityLiveness.IsAlive(session.Region))
            {
                _sessionKeyBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            EndSession(_sessionKeyBuffer[index], "recovery");
            released++;
        }

        _staleBuffer.Clear();

        // Surface held with nothing behind it.
        if (_operation == null)
        {
            CoopPlayerSlot holder = _context.GlobalSurfaces.GetHolder(CoopGlobalSurface.BuildCatalog);
            if (holder != CoopPlayerSlot.None)
            {
                _context.GlobalSurfaces.Release(CoopGlobalSurface.BuildCatalog, holder, "recovery-orphan");
                released++;
            }

            // A busy stock cursor that no cooperative operation claims is reported, not cleared:
            // clearing it would cancel a placement the player is in the middle of, and recovery
            // must never undo work that may already be committed. Releasing the surface above is
            // what unblocks the other player.
            if (IsStockCursorBusy())
            {
                _context.Log.LogWarning(
                    "[BF-BUILD] CURSOR_UNTRACKED reason=stock-cursor-busy-without-operation " +
                    "behavior=surface-released-cursor-left-alone");
            }
        }

        return released;
    }

    /// <summary>
    /// Manual emergency release. Unlike <see cref="ReleaseInvalidState"/> this also ends state that
    /// still looks healthy, because the player pressed the key precisely when something is stuck in
    /// a way the invariants cannot see.
    ///
    /// A placement or move that the stock path already confirmed keeps its new position — the
    /// confirmation flag is what decides that, so recovery never undoes committed work. Anything
    /// unconfirmed is restored to the pose captured before the cursor took it.
    /// </summary>
    internal int ForceReleaseForManualRecovery()
    {
        int released = 0;

        if (_operation != null)
        {
            EndOperation(
                "manual-recovery",
                _operation.Confirmed
                    ? CoopPlacementOperationState.Completed
                    : CoopPlacementOperationState.Cancelled,
                CoopPlacementEndReason.Recovery);
            released++;
        }

        _staleBuffer.Clear();
        foreach (BuilderSessionKey sessionKey in _sessions.Keys)
        {
            _sessionKeyBuffer.Add(sessionKey);
        }

        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            EndSession(_sessionKeyBuffer[index], "manual-recovery");
            released++;
        }

        _staleBuffer.Clear();

        // Any token still open belongs to a menu this release just closed.
        released += ReleaseAllTimeScaleTokens("manual-recovery");

        return released;
    }

    internal int ActiveSessionCount => _sessions.Count;

    internal int ActiveTimeScaleTokenCount => _timeScaleTokens.Count;

    internal bool HasActiveOperation => _operation != null;

    private static object? ResolveOwnerFromState(object[] args)
    {
        if (args.Length == 0 || args[0] is not Component stateComponent)
        {
            return null;
        }

        return CoopPlayerContracts.ResolvePlayerFromComponent(stateComponent);
    }

    private readonly struct TimeScaleToken
    {
        internal TimeScaleToken(object menu, CoopPlayerSlot slot, float capturedScale, int generation)
        {
            Menu = menu;
            Slot = slot;
            CapturedScale = capturedScale;
            Generation = generation;
        }

        internal object Menu { get; }
        internal CoopPlayerSlot Slot { get; }
        internal float CapturedScale { get; }
        internal int Generation { get; }
    }

    private readonly struct BuildCallState
    {
        internal static BuildCallState Inactive => default;

        internal BuildCallState(int regionId, CoopPlayerSlot slot)
            : this(regionId, slot, CoopCancelOrigin.None)
        {
        }

        internal BuildCallState(int regionId, CoopPlayerSlot slot, CoopCancelOrigin cancelOrigin)
        {
            RegionId = regionId;
            Slot = slot;
            CancelOrigin = cancelOrigin;
            Active = true;
        }

        internal int RegionId { get; }
        internal CoopPlayerSlot Slot { get; }

        /// <summary>Where a cancellation started, captured before the stock body ran.</summary>
        internal CoopCancelOrigin CancelOrigin { get; }

        internal bool Active { get; }
    }
}

/// <summary>Where a builder session is in the unified build/edit flow.</summary>
internal enum CoopBuilderMode
{
    Inactive = 0,
    OpeningCatalog = 1,
    Browse = 2,
    WaitingForCursor = 3,
    PositionNew = 4,
    SelectExisting = 5,
    MoveExisting = 6,
    ReturningToBrowse = 7,
    Closing = 8
}

/// <summary>One player's build session, keyed by the region they opened it from.</summary>
internal readonly struct BuilderSession
{
    internal BuilderSession(
        int regionId,
        object region,
        object owner,
        CoopPlayerSlot slot,
        int generation)
        : this(regionId, region, owner, slot, generation, 0, null, CoopBuilderMode.OpeningCatalog)
    {
    }

    private BuilderSession(
        int regionId,
        object region,
        object owner,
        CoopPlayerSlot slot,
        int generation,
        int menuId,
        object? menu,
        CoopBuilderMode mode)
    {
        RegionId = regionId;
        Region = region;
        Owner = owner;
        Slot = slot;
        Generation = generation;
        MenuId = menuId;
        Menu = menu;
        Mode = mode;
    }

    internal int RegionId { get; }
    internal object Region { get; }
    internal object Owner { get; }
    internal CoopPlayerSlot Slot { get; }
    internal int Generation { get; }

    /// <summary>Instance id of this session's catalogue window, or 0 while none is open.</summary>
    internal int MenuId { get; }

    internal object? Menu { get; }
    internal CoopBuilderMode Mode { get; }

    internal BuilderSession WithMenu(int menuId, object? menu)
    {
        return new BuilderSession(RegionId, Region, Owner, Slot, Generation, menuId, menu, Mode);
    }

    internal BuilderSession WithMode(CoopBuilderMode mode)
    {
        return new BuilderSession(RegionId, Region, Owner, Slot, Generation, MenuId, Menu, mode);
    }
}
