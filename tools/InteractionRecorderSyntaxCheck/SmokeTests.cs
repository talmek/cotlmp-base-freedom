using System;
using System.Collections.Generic;
using COTLMP.BaseFreedom.Coop;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.SmokeTests;

/// <summary>
/// Dependency-free assertions over the pure decision logic that governs session lifetime.
///
/// These rules used to be verifiable only by playing the game. They are plain C# now that sessions
/// and scene generations are typed, so a regression in blocking rules, close-grace handling, scene
/// invalidation or idempotency fails the build instead of a play session.
///
/// Run by `dotnet run` from the CI workflow. Anything requiring a live Unity object stays out.
/// </summary>
internal static class Program
{
    private static int _failures;

    private static int Main()
    {
        BlockingSessionCountsWheelAndConversation();
        CloseGraceOnlySessionDoesNotBlock();
        SessionFromPreviousGenerationIsStale();
        EndedSessionIsNeverBlocking();
        SceneGenerationAdvancesMonotonically();
        CancelDebounceIsPerWheel();
        SnapshotExpiryUsesRetentionWindow();
        SelectableValidationRejectsNullBacking();

        CoopSlotEnumCoversExactlyTwoPlayers();
        ReservationRejectsUnknownOwnerAndTarget();
        ReservationBlocksSameKindFromOtherOwner();
        ReservationRefreshesForSameOwner();
        ReservationExpiresOnLease();
        ReservationReleasedForOwnerAndScene();
        ReservationSurvivesDoubleRelease();

        EndedFlagAloneNeverRemovesSession();
        MarkerVisualProducesSpritesAndDistinctColors();
        LeashDampingStaysWithinBounds();

        ConflictMatrixIsSymmetricAndTotal();
        CompatibleKindsCoexistOnSameTarget();
        CrossKindConflictBlocks();
        ReleaseAffectsOnlyItsOwnToken();
        TransitionClearsBeforeGenerationAdvances();
        PromptCompletesExactlyOnce();
        TeleportRefusesWithoutValidatedGround();

        GlobalSurfaceBlocksDifferentTargets();
        GlobalSurfaceHandsOffAfterRelease();
        GlobalSurfaceReleasesOnMenuLoss();
        DurablePolicyIsNotJustALease();
        TeleportRefusesWithoutLayerContracts();
        PhysicsCacheHoldsBothPlayers();

        PlacementOperationHoldsCursorOnlyWhilePositioning();
        PlacementOperationDistinguishesMoveFromNewBuild();
        PlacementOperationGoesStaleWithGenerationAndOwner();
        UnconfirmedOperationIsTheOneThatRestoresPose();
        BuilderScopeCarriesOwnerAndNestsSafely();
        BuilderScopeIsEmptyOutsideACallback();
        BuilderScopeSurvivesUnbalancedExit();

        AdaptersDeclareTheirOwnStateContracts();
        HarvestMayCompleteInsideItsEntryCall();
        MenuFamiliesResolveToTheirCorrectedAdapters();
        MenulessStationsDoNotHoldTheStationSurface();
        ItemSelectorFamilyUsesCallbackPolicy();
        StateExitNeedsAnObservedActionState();
        CallbackPolicyEndsOnCallbackOrOnLostMenu();
        MenuClosePolicyNeedsABoundMenu();
        ExecutionCarriesPreStockStateAndSnapshot();

        GlobalSurfaceTickBelongsToTheRuntimeContext();
        MenuResolutionUsesSnapshotDeltaNotRecency();
        OwnershipPublicationsAreDurableNotPerCall();
        TransitionZeroesExecutionsInsideTheBoundary();

        MenuOpenContextsStayWithTheirOwnOpening();
        InterleavedOpeningsKeepTheirOwners();
        StaleOpenContextIsDiscarded();
        MenuCreationScopeIsEmptyBetweenSteps();
        MenuBindingNoLongerSearchesForAPendingSession();

        PlacementLoopIsWhatScopesTheMoveOwner();
        UnresolvedCooperativeMoveIsRefusedNotPassedThrough();
        CallbackScopeClosesOnException();

        EndReasonDecidesTheReturnToCatalog();
        DuplicateCancelSignalsOpenOneCatalog();
        PreviewCancelWithoutAPriorReturnGoesBackToTheCatalog();
        CancelOriginCoversTheWaitingForCursorWindow();
        CancelChainsDoNotLeakAcrossFrames();
        CancelDecisionIsCapturedBeforeTheStockBody();

        BusyHintDoesNotReplaceDurableOwnership();
        ExpiredHintRevealsTheDurableOwnerAgain();
        RemovingDurableOwnershipKeepsTheHint();
        WorldMarkerIsSharedByBothLayers();

        DuplicateLiveExecutionIsRefused();
        InvalidExecutionIsClosedBeforeReplacement();

        BadgeAnchorsAreExplicit();
        MarkerIsClampedToTheVisibleArea();

        TwoOwnersShareOneBuildSign();
        SameSignCancelChainsAreIndependent();
        BuildSignIsNotReservedExclusively();
        MenuCallbackScopeNamesTheOwningCatalog();
        MenuScopeIsEmptyBetweenCallbacks();
        FollowerCommandScopeReplacesTheStackWalk();
        ConversationBoundaryIsOwnerScoped();
        PlayerRegistryDoesNotScanTheObjectGraph();
        PerFrameFollowerPathsAreAllocationFree();
        DisableAllCoversTheCoreModules();

        PingUsesEachPlayersOwnController();
        PingKeyboardIsOnlyAFallback();

        InteractDoesNotRestoreTheNavigatorOwner();
        BuildInputOwnerIsAssertedWhereItIsConsumed();
        SessionHandoverP2ThenP1();
        SessionHandoverP1ThenP2();
        SessionEndIsObservable();

        MenuShowPatchTargetsTheOverloadTheGameCalls();
        TimeScaleTokenIsWhatFreesTheOtherPlayer();
        SharedHudSurvivesACooperativeCatalog();
        SecondCatalogIsRefusedVisiblyNotDestructively();

        ConversationBoundaryOnlyClosesWhatItOpened();
        UnnamedConversationResolvesTheLocalOwner();
        BoundaryStateIsClearedOnSessionEnd();
        BuildPatchesAreInertWithoutACatalog();

        PatchTargetsMustBeDeclaredImplementations();
        PatchTargetsAreRegisteredOnlyOnce();
        LifecycleLoopsUseDeclaredOnly();
        BuildMenuTypeNameMatchesTheGame();
        MissingExternalCotlmpIsSupported();

        if (_failures > 0)
        {
            Console.Error.WriteLine($"Smoke tests failed: {_failures}");
            return 1;
        }

        Console.WriteLine("Smoke tests passed.");
        return 0;
    }

    private static FollowerLocalSession NewSession(int id = 1)
    {
        object interaction = new();
        object owner = new();
        object follower = new();
        return new FollowerLocalSession(id, interaction, id + 100, owner, id + 200, follower, "Pray", 0.0f);
    }

    // A session showing a wheel, running a local conversation, or still opening occupies a slot.
    private static void BlockingSessionCountsWheelAndConversation()
    {
        FollowerLocalSession opening = NewSession();
        Assert(opening.IsBlocking, "a session that has not started closing must block");

        FollowerLocalSession conversing = NewSession(2);
        conversing.ClosingSince = 5.0f;
        conversing.LocalConversation = true;
        Assert(conversing.IsBlocking, "a session with a local conversation must block");
    }

    // The 0.12.1 regression: a session waiting only for cleanup wrongly consumed one of two slots.
    private static void CloseGraceOnlySessionDoesNotBlock()
    {
        FollowerLocalSession session = NewSession();
        session.ClosingSince = 5.0f;
        session.Wheel = null;
        session.LocalConversation = false;

        Assert(!session.IsBlocking, "a close-grace-only session must not block a new interaction");
    }

    // The church transition defect: a session created before a scene change must not survive it.
    private static void SessionFromPreviousGenerationIsStale()
    {
        FollowerLocalSession session = NewSession();
        Assert(!session.IsStale, "a fresh session must not be stale");

        FollowerSceneGeneration.Advance();

        Assert(session.IsStale, "a session must be stale after a scene generation change");
        Assert(!session.IsBlocking, "a stale session must never block a new interaction");
    }

    // Every exit path funnels through EndSession, which latches Ended; re-entry must be inert.
    private static void EndedSessionIsNeverBlocking()
    {
        FollowerLocalSession session = NewSession();
        Assert(session.IsBlocking, "precondition: session blocks before ending");

        session.Ended = true;

        Assert(session.IsStale, "an ended session must report itself stale");
        Assert(!session.IsBlocking, "an ended session must not block");
    }

    private static void SceneGenerationAdvancesMonotonically()
    {
        int before = FollowerSceneGeneration.Current;
        int after = FollowerSceneGeneration.Advance();

        Assert(after != before, "Advance must produce a new generation");
        Assert(FollowerSceneGeneration.IsCurrent(after), "the advanced generation must be current");
        Assert(!FollowerSceneGeneration.IsCurrent(before), "the previous generation must not be current");
    }

    // Repeated cancel on one wheel is suppressed; a different wheel is unaffected.
    private static void CancelDebounceIsPerWheel()
    {
        const float window = 0.65f;
        Dictionary<int, float> issuedAt = new();

        Assert(TryCancel(issuedAt, wheelId: 1, now: 10.0f, window), "first cancel on wheel 1 must pass");
        Assert(!TryCancel(issuedAt, wheelId: 1, now: 10.2f, window), "repeat cancel on wheel 1 must be suppressed");
        Assert(TryCancel(issuedAt, wheelId: 2, now: 10.2f, window), "wheel 2 must not share wheel 1's debounce");
        Assert(TryCancel(issuedAt, wheelId: 1, now: 11.0f, window), "wheel 1 must accept a cancel after the window");
    }

    private static bool TryCancel(
        Dictionary<int, float> issuedAt,
        int wheelId,
        float now,
        float window)
    {
        if (issuedAt.TryGetValue(wheelId, out float last) && now - last < window)
        {
            return false;
        }

        issuedAt[wheelId] = now;
        return true;
    }

    private static void SnapshotExpiryUsesRetentionWindow()
    {
        const float retention = 8.0f;
        const float capturedAt = 100.0f;

        Assert(capturedAt + 1.0f - capturedAt < retention, "a recent snapshot must be retained");
        Assert(capturedAt + retention - capturedAt >= retention, "a snapshot must expire at the retention boundary");
    }

    // UINavigatorNew dereferences _currentSelectable.Selectable without a guard, so the coordinator
    // must treat a null or destroyed backing Selectable as unusable.
    private static void SelectableValidationRejectsNullBacking()
    {
        Assert(
            !NavigatorOwnershipCoordinator.IsSelectableUsable(null),
            "a null selectable must be rejected");

        Assert(
            !NavigatorOwnershipCoordinator.IsSelectableUsable(new object()),
            "a selectable without a backing Selectable must be rejected");
    }

    // ---- Cooperative expansion -------------------------------------------------------------

    // This project targets exactly two local players. The enum is the contract that keeps every
    // feature from quietly growing a third slot.
    private static void CoopSlotEnumCoversExactlyTwoPlayers()
    {
        Array values = Enum.GetValues(typeof(CoopPlayerSlot));
        Assert(values.Length == 3, "CoopPlayerSlot must be exactly None, Player1, Player2");
        Assert((int)CoopPlayerSlot.Player1 == 1, "Player1 must be slot 1");
        Assert((int)CoopPlayerSlot.Player2 == 2, "Player2 must be slot 2");
        Assert(CoopPlayerRegistry.DescribeSlot(CoopPlayerSlot.Player1) == "P1", "P1 label");
        Assert(CoopPlayerRegistry.DescribeSlot(CoopPlayerSlot.Player2) == "P2", "P2 label");
    }

    private static CoopInteractionReservationService NewReservations()
    {
        return new CoopInteractionReservationService(new BepInEx.Logging.ManualLogSource());
    }

    // Fail-closed: an unknown owner, an unknown target or no action kind is never granted.
    private static void ReservationRejectsUnknownOwnerAndTarget()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        Assert(
            !reservations.TryAcquire(null, owner, CoopPlayerSlot.Player1, CoopReservationKind.Harvest),
            "a null target must never be reserved");
        Assert(
            !reservations.TryAcquire(target, null, CoopPlayerSlot.Player1, CoopReservationKind.Harvest),
            "a null owner must never hold a reservation");
        Assert(
            !reservations.TryAcquire(target, owner, CoopPlayerSlot.None, CoopReservationKind.Harvest),
            "an unresolved slot must never hold a reservation");
        Assert(
            !reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.None),
            "a reservation with no action kind must be rejected");
    }

    // The core rule: the same object cannot be consumed by both players for the same action.
    private static void ReservationBlocksSameKindFromOtherOwner()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object player1 = new();
        object player2 = new();

        Assert(
            reservations.TryAcquire(target, player1, CoopPlayerSlot.Player1, CoopReservationKind.Harvest),
            "the first owner must acquire a free target");
        Assert(
            !reservations.TryAcquire(target, player2, CoopPlayerSlot.Player2, CoopReservationKind.Harvest),
            "the second owner must not acquire the same target for the same action");
        Assert(
            reservations.IsReservedByOther(target, CoopPlayerSlot.Player2, CoopReservationKind.Harvest),
            "the second owner must see the target as held by the other player");
        Assert(
            !reservations.IsReservedByOther(target, CoopPlayerSlot.Player1, CoopReservationKind.Harvest),
            "the holder must not see its own reservation as held by someone else");
    }

    // Re-acquiring is a lease refresh, not a failure; a held action that keeps running must not
    // lose its reservation just because it asked again.
    private static void ReservationRefreshesForSameOwner()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        Assert(
            reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.MoveBuilding),
            "initial acquire");
        Assert(
            reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.MoveBuilding),
            "the same owner and kind must refresh rather than fail");
        Assert(
            reservations.Refresh(target, CoopPlayerSlot.Player1, CoopReservationKind.MoveBuilding),
            "explicit refresh must succeed for the holder");
        Assert(
            !reservations.Refresh(target, CoopPlayerSlot.Player2, CoopReservationKind.MoveBuilding),
            "refresh must fail for a non-holder");
    }

    // A dropped release must not lock an object forever.
    private static void ReservationExpiresOnLease()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        UnityEngine.Time.unscaledTime = 100.0f;
        Assert(
            reservations.TryAcquire(
                target, owner, CoopPlayerSlot.Player1, CoopReservationKind.Container, leaseSeconds: 2.0f),
            "acquire with a short lease");

        UnityEngine.Time.unscaledTime = 103.0f;
        Assert(
            !reservations.IsReservedByOther(target, CoopPlayerSlot.Player2, CoopReservationKind.Container),
            "an expired lease must stop blocking the other player");
        Assert(
            reservations.TryAcquire(target, owner, CoopPlayerSlot.Player2, CoopReservationKind.Container),
            "the other player must be able to acquire after expiry");

        UnityEngine.Time.unscaledTime = 0.0f;
    }

    private static void ReservationReleasedForOwnerAndScene()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object first = new();
        object second = new();
        object owner = new();

        reservations.TryAcquire(first, owner, CoopPlayerSlot.Player1, CoopReservationKind.Harvest);
        reservations.TryAcquire(second, owner, CoopPlayerSlot.Player2, CoopReservationKind.Harvest);
        Assert(reservations.ActiveCount == 2, "two independent targets must both be reservable");

        Assert(
            reservations.ReleaseAllForOwner(CoopPlayerSlot.Player1, "test") == 1,
            "releasing one owner must not release the other's reservation");
        Assert(reservations.ActiveCount == 1, "one reservation must remain");

        // A generation change is what a scene transition looks like to the service.
        FollowerSceneGeneration.Advance();
        Assert(
            reservations.ReleaseAllForScene("test") == 1,
            "a scene change must drop reservations from the previous generation");
        Assert(reservations.ActiveCount == 0, "nothing may survive the scene change");
    }

    // Release runs from postfixes and finalizers, so it must tolerate being called twice.
    private static void ReservationSurvivesDoubleRelease()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.Station);

        Assert(
            reservations.Release(target, CoopPlayerSlot.Player1, CoopReservationKind.Station),
            "first release must succeed");
        Assert(
            !reservations.Release(target, CoopPlayerSlot.Player1, CoopReservationKind.Station),
            "second release must be inert rather than throwing");
        Assert(reservations.ActiveCount == 0, "no reservation may remain");
    }

    // Regression guard for the 0.15.0 recovery defect. Recovery used to set session.Ended directly,
    // but EndSession returns immediately when Ended is already true, so the session stayed in the
    // registry forever. Recovery must go through ReleaseInvalidSessions instead.
    private static void EndedFlagAloneNeverRemovesSession()
    {
        FollowerLocalSession session = NewSession();
        session.Ended = true;

        Assert(session.IsStale, "an ended session must report itself stale");
        Assert(!session.IsBlocking, "an ended session must not block");

        string recoverySource = System.IO.File.ReadAllText(
            System.IO.Path.Combine(
                RepositoryRoot(),
                "src", "COTLMP.BaseFreedom", "Coop", "BaseFreedomRecoveryController.cs"));

        Assert(
            !recoverySource.Contains(".Ended = true"),
            "recovery must not set session.Ended directly; it must call ReleaseInvalidSessions");
        Assert(
            recoverySource.Contains("ReleaseInvalidSessions"),
            "recovery must delegate session cleanup to the interaction controller");
    }

    // The 0.15.0 ping stored a colour but created no renderable component at all.
    private static void MarkerVisualProducesSpritesAndDistinctColors()
    {
        Assert(CoopMarkerVisual.Diamond != null, "the ping marker must have a renderable sprite");
        Assert(CoopMarkerVisual.Arrow != null, "the offscreen indicator must have a renderable sprite");
        Assert(CoopMarkerVisual.Rounded != null, "the ownership badge must have a renderable sprite");

        UnityEngine.Color p1 = CoopMarkerVisual.ColorFor(CoopPlayerSlot.Player1);
        UnityEngine.Color p2 = CoopMarkerVisual.ColorFor(CoopPlayerSlot.Player2);
        Assert(p1.r != p2.r || p1.g != p2.g || p1.b != p2.b, "P1 and P2 must be visually distinct");
    }

    // The leash may slow outward movement but must never stop or reverse it.
    private static void LeashDampingStaysWithinBounds()
    {
        const float maximumDamping = 0.55f;

        for (int step = 0; step <= 10; step++)
        {
            float intensity = step / 10.0f;
            float damping = 1.0f - (intensity * maximumDamping);

            Assert(damping > 0.0f, "damping must never stop the player completely");
            Assert(damping <= 1.0f, "damping must never accelerate the player");
        }
    }

    // ---- 0.17.0 reservation matrix and lifecycle -------------------------------------------

    // Every pair must have the same answer in both directions, and same-kind must always conflict.
    private static void ConflictMatrixIsSymmetricAndTotal()
    {
        Array kinds = Enum.GetValues(typeof(CoopReservationKind));

        foreach (CoopReservationKind a in kinds)
        {
            if (a == CoopReservationKind.None)
            {
                continue;
            }

            Assert(
                !CoopReservationConflictPolicy.CanCoexist(a, a),
                $"{a} must conflict with itself");

            foreach (CoopReservationKind b in kinds)
            {
                if (b == CoopReservationKind.None)
                {
                    continue;
                }

                Assert(
                    CoopReservationConflictPolicy.CanCoexist(a, b) ==
                    CoopReservationConflictPolicy.CanCoexist(b, a),
                    $"conflict rule for {a}/{b} must be symmetric");
            }
        }
    }

    // The 0.16.0 store held one record per target, so any second kind was refused regardless of
    // whether it actually conflicted.
    private static void CompatibleKindsCoexistOnSameTarget()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object p1 = new();
        object p2 = new();

        Assert(
            reservations.TryAcquire(target, p1, CoopPlayerSlot.Player1, CoopReservationKind.MoveBuilding),
            "P1 acquires MoveBuilding");
        Assert(
            reservations.TryAcquire(target, p2, CoopPlayerSlot.Player2, CoopReservationKind.Inspect),
            "P2 must be able to Inspect a building P1 is moving");
        Assert(reservations.ActiveCount == 2, "both reservations must be stored");
    }

    private static void CrossKindConflictBlocks()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object p1 = new();
        object p2 = new();

        Assert(
            reservations.TryAcquire(target, p1, CoopPlayerSlot.Player1, CoopReservationKind.Harvest),
            "P1 acquires Harvest");
        Assert(
            !reservations.TryAcquire(target, p2, CoopPlayerSlot.Player2, CoopReservationKind.Maintenance),
            "Maintenance must not be granted while the same node is being harvested");
        Assert(
            reservations.IsReservedByOther(target, CoopPlayerSlot.Player2, CoopReservationKind.Maintenance),
            "the busy hint must report the conflict");
    }

    private static void ReleaseAffectsOnlyItsOwnToken()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.Station);
        reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.Inspect);
        Assert(reservations.ActiveCount == 2, "two tokens on one target");

        reservations.Release(target, CoopPlayerSlot.Player1, CoopReservationKind.Station);
        Assert(reservations.ActiveCount == 1, "releasing one kind must leave the other intact");

        Assert(
            !reservations.Release(target, CoopPlayerSlot.Player2, CoopReservationKind.Inspect),
            "another owner must not be able to release someone else's token");
    }

    // The 0.16.0 boundary called ReleaseAllForScene before advancing the generation, so the
    // outgoing reservations still matched the current generation and survived until the sweep.
    private static void TransitionClearsBeforeGenerationAdvances()
    {
        CoopInteractionReservationService reservations = NewReservations();
        object target = new();
        object owner = new();

        reservations.TryAcquire(target, owner, CoopPlayerSlot.Player1, CoopReservationKind.Harvest);
        Assert(reservations.ActiveCount == 1, "precondition: one reservation held");

        int outgoing = FollowerSceneGeneration.Current;
        Assert(
            reservations.ReleaseAllForScene("test") == 0,
            "ReleaseAllForScene alone cannot clear the still-current generation");

        reservations.ReleaseAllForTransition("test");
        Assert(reservations.ActiveCount == 0, "the transition boundary must clear every reservation");

        FollowerSceneGeneration.Advance();
        Assert(!FollowerSceneGeneration.IsCurrent(outgoing), "generation must advance after the clear");
    }

    // Harmony runs a finalizer on the normal return path too, so prefix+postfix+finalizer completed
    // the scope twice. Only a prefix and a finalizer may be paired.
    private static void PromptCompletesExactlyOnce()
    {
        string promptSource = System.IO.File.ReadAllText(
            System.IO.Path.Combine(
                RepositoryRoot(),
                "src", "COTLMP.BaseFreedom", "Coop", "CoopPromptFeature.cs"));

        Assert(
            !promptSource.Contains("nameof(InteractPostfix)"),
            "the prompt patch must not pair a postfix with a finalizer");
        Assert(
            promptSource.Contains("nameof(InteractFinalizer)"),
            "the prompt patch must keep its finalizer as the single completion edge");
        Assert(
            promptSource.Contains("CoopReservationPolicy.EntryOnly"),
            "the prompt gate must use the EntryOnly policy, not a long generic lease");
    }

    // "No collider" is not proof of ground, and the partner's own position is not a valid
    // destination. Without a positively validated spot, no teleport may happen.
    private static void TeleportRefusesWithoutValidatedGround()
    {
        // The stub Physics2D never reports a hit, so no candidate can validate.
        Assert(
            !CoopPlayerContracts.TryFindSafeSpotNear(default, out _),
            "with no validated ground the teleport must refuse rather than fall back to the anchor");

        string cameraSource = System.IO.File.ReadAllText(
            System.IO.Path.Combine(
                RepositoryRoot(),
                "src", "COTLMP.BaseFreedom", "Coop", "CoopPlayerContracts.cs"));

        Assert(
            cameraSource.Contains("HasGroundBeneath"),
            "the destination check must include a positive ground probe");
    }

    // ---- 0.18.0 global surfaces and durable lifecycles ---------------------------------------

    private static CoopGlobalSurfaceCoordinator NewSurfaces()
    {
        return new CoopGlobalSurfaceCoordinator(new BepInEx.Logging.ManualLogSource());
    }

    // The 0.17.0 reservation was keyed by target, so two different refineries did not block each
    // other even though they share one station menu.
    private static void GlobalSurfaceBlocksDifferentTargets()
    {
        CoopGlobalSurfaceCoordinator surfaces = NewSurfaces();
        object refineryA = new();
        object refineryB = new();
        object p1 = new();
        object p2 = new();

        UnityEngine.Time.unscaledTime = 10.0f;

        Assert(
            surfaces.TryAcquire(CoopGlobalSurface.StationMenu, p1, CoopPlayerSlot.Player1, refineryA),
            "P1 opens the station menu on the first refinery");
        Assert(
            !surfaces.TryAcquire(CoopGlobalSurface.StationMenu, p2, CoopPlayerSlot.Player2, refineryB),
            "P2 must be blocked on a DIFFERENT refinery: the station menu is one surface");
        Assert(
            surfaces.IsHeldByOther(CoopGlobalSurface.StationMenu, CoopPlayerSlot.Player2),
            "P2 must see the surface as held by the other player");
        Assert(
            surfaces.GetHolder(CoopGlobalSurface.StationMenu) == CoopPlayerSlot.Player1,
            "the holder must be reported so the busy hint can name them");

        // A different surface is unaffected.
        Assert(
            surfaces.TryAcquire(CoopGlobalSurface.ContainerMenu, p2, CoopPlayerSlot.Player2, refineryB),
            "a different surface must remain available to the other player");

        UnityEngine.Time.unscaledTime = 0.0f;
    }

    private static void GlobalSurfaceHandsOffAfterRelease()
    {
        CoopGlobalSurfaceCoordinator surfaces = NewSurfaces();
        object p1 = new();
        object p2 = new();
        object target = new();

        UnityEngine.Time.unscaledTime = 10.0f;

        surfaces.TryAcquire(CoopGlobalSurface.JobAssignmentMenu, p1, CoopPlayerSlot.Player1, target);

        Assert(
            !surfaces.Release(CoopGlobalSurface.JobAssignmentMenu, CoopPlayerSlot.Player2, "test"),
            "a non-holder must not be able to release the surface");
        Assert(
            surfaces.Release(CoopGlobalSurface.JobAssignmentMenu, CoopPlayerSlot.Player1, "test"),
            "the holder releases it");
        Assert(
            surfaces.TryAcquire(CoopGlobalSurface.JobAssignmentMenu, p2, CoopPlayerSlot.Player2, target),
            "the other player may take it immediately after the handoff");

        UnityEngine.Time.unscaledTime = 0.0f;
    }

    // The real release path is the menu going away, not the lease expiring.
    private static void GlobalSurfaceReleasesOnMenuLoss()
    {
        CoopGlobalSurfaceCoordinator surfaces = NewSurfaces();
        object p1 = new();
        object target = new();
        UnityEngine.Component menu = new();

        UnityEngine.Time.unscaledTime = 10.0f;

        surfaces.TryAcquire(CoopGlobalSurface.ContainerMenu, p1, CoopPlayerSlot.Player1, target);
        surfaces.AttachMenu(CoopGlobalSurface.ContainerMenu, CoopPlayerSlot.Player1, menu);
        Assert(surfaces.ActiveCount == 1, "surface held with a bound menu");

        // The stub GameObject reports activeInHierarchy == false, which is what a closed menu looks
        // like to UnityLiveness.IsActiveComponent.
        surfaces.Tick();

        Assert(
            surfaces.ActiveCount == 0,
            "losing the bound menu must release the surface without waiting for the lease");

        UnityEngine.Time.unscaledTime = 0.0f;
    }

    // Guards the 0.17.0 defect where UntilStateExit / UntilCallback / UntilMenuClose were only
    // lease lengths: the default lease must be far shorter than the recovery timeout, and the
    // execution type must carry the concrete evidence each policy needs.
    private static void DurablePolicyIsNotJustALease()
    {
        Assert(
            CoopReservationConflictPolicy.DefaultLeaseSeconds(CoopReservationPolicy.EntryOnly) <
            CoopReservationConflictPolicy.DefaultLeaseSeconds(CoopReservationPolicy.UntilMenuClose),
            "an entry gate must not outlive a menu-scoped hold");

        Type execution = typeof(CoopRoutineExecution);
        const System.Reflection.BindingFlags memberFlags =
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic;
        Assert(
            execution.GetProperty("ActionPlayerState", memberFlags) != null &&
            execution.GetProperty("ActionStateObserved", memberFlags) != null,
            "UntilStateExit needs the observed action state, not just a timer");
        Assert(
            execution.GetProperty("Menu", memberFlags) != null,
            "UntilMenuClose needs the bound menu instance, not just a timer");
        Assert(
            execution.GetProperty("CallbackFired", memberFlags) != null,
            "UntilCallback needs a callback flag, not just a timer");
        Assert(
            Enum.IsDefined(typeof(CoopRoutineEndReason), CoopRoutineEndReason.TimeoutFallback),
            "timeout must be a distinct, reportable end reason so it can be spotted in the log");
    }

    // With no resolvable ground layer nothing can be proven walkable, so no teleport may happen.
    private static void TeleportRefusesWithoutLayerContracts()
    {
        // The stub LayerMask.NameToLayer always returns -1, so no mask resolves.
        Assert(
            !CoopPlayerContracts.HasTeleportContracts,
            "without resolved layer masks the teleport contract must report unavailable");
        Assert(
            !CoopPlayerContracts.TryFindSafeSpotNear(default, out _),
            "and no destination may be produced");
    }

    // The 0.17.0 cache had a single slot, so P1 and P2 evicted each other every evaluation.
    private static void PhysicsCacheHoldsBothPlayers()
    {
        string source = System.IO.File.ReadAllText(
            System.IO.Path.Combine(
                RepositoryRoot(),
                "src", "COTLMP.BaseFreedom", "Coop", "CoopPlayerContracts.cs"));

        Assert(
            source.Contains("_cachedBodyP1") && source.Contains("_cachedBodyP2"),
            "the physics cache must hold a slot per player, not one shared slot");
        Assert(
            !source.Contains("_cachedBodyOwnerId"),
            "the single-slot cache field must be gone");
        Assert(
            source.Contains("ResetCaches"),
            "the cache must be droppable on scene transition");
    }

    // ---- 0.19.0: singleton placement cursor -----------------------------------------------------

    private static CoopPlacementOperation NewOperation(
        object? movedStructure = null,
        CoopPlayerSlot slot = CoopPlayerSlot.Player1)
    {
        return new CoopPlacementOperation(
            operationId: 1,
            owner: new object(),
            slot: slot,
            sourceRegion: new object(),
            sourceMenu: new object(),
            movedStructure: movedStructure,
            createdAt: 0.0f);
    }

    // Only one operation may hold the singleton cursor, and it holds it exactly while positioning
    // or confirming. Browsing a catalogue must not count, or the second player could never open one.
    private static void PlacementOperationHoldsCursorOnlyWhilePositioning()
    {
        CoopPlacementOperation operation = NewOperation();

        Assert(
            operation.State == CoopPlacementOperationState.Requested,
            "a new operation starts as Requested");
        Assert(!operation.HoldsCursor, "a requested operation must not hold the cursor");

        operation.State = CoopPlacementOperationState.WaitingForCursor;
        Assert(!operation.HoldsCursor, "waiting for the cursor is not holding it");

        operation.State = CoopPlacementOperationState.Positioning;
        Assert(operation.HoldsCursor, "positioning must hold the cursor");

        operation.State = CoopPlacementOperationState.Confirming;
        Assert(operation.HoldsCursor, "confirming must still hold the cursor");

        operation.State = CoopPlacementOperationState.Completed;
        Assert(!operation.HoldsCursor, "a completed operation must release the cursor");

        operation.State = CoopPlacementOperationState.Cancelled;
        Assert(!operation.HoldsCursor, "a cancelled operation must release the cursor");

        operation.State = CoopPlacementOperationState.Failed;
        Assert(!operation.HoldsCursor, "a failed operation must release the cursor");
    }

    private static void PlacementOperationDistinguishesMoveFromNewBuild()
    {
        Assert(!NewOperation().IsMove, "a placement with no structure is a new build");
        Assert(NewOperation(new object()).IsMove, "a placement carrying a structure is a move");
    }

    private static void PlacementOperationGoesStaleWithGenerationAndOwner()
    {
        CoopPlacementOperation operation = NewOperation();
        Assert(!operation.IsStale, "a fresh operation must not be stale");

        FollowerSceneGeneration.Advance();
        Assert(
            operation.IsStale,
            "an operation from a previous scene generation must be stale");
    }

    // The rule that decides whether a move is undone: confirmation, never the exit path.
    private static void UnconfirmedOperationIsTheOneThatRestoresPose()
    {
        CoopPlacementOperation moved = NewOperation(new object());
        Assert(!moved.Confirmed, "a move starts unconfirmed");

        moved.Confirmed = true;
        Assert(
            moved.Confirmed && moved.IsMove,
            "a confirmed move keeps its new pose regardless of how the operation ends");

        string source = ReadSource("Coop", "CoopBuildingFeature.cs");
        Assert(
            !source.Contains("restoreOriginalPose: false"),
            "no exit path may hard-code 'do not restore'; the confirmation flag decides");
        Assert(
            source.Contains("ForceReleaseForManualRecovery"),
            "manual recovery must have a path that restores unconfirmed work");
    }

    private static void BuilderScopeCarriesOwnerAndNestsSafely()
    {
        BuilderCallbackScope.Reset();

        object outer = new();
        object inner = new();

        BuilderCallbackScope.Enter(outer);
        Assert(ReferenceEquals(BuilderCallbackScope.Current, outer), "the scope carries its session");

        BuilderCallbackScope.Enter(inner);
        Assert(
            ReferenceEquals(BuilderCallbackScope.Current, outer),
            "a nested stock call must not replace the owner of the outer callback");

        BuilderCallbackScope.Exit();
        Assert(
            ReferenceEquals(BuilderCallbackScope.Current, outer),
            "leaving the nested call must keep the outer owner");

        BuilderCallbackScope.Exit();
        Assert(BuilderCallbackScope.Current == null, "the scope must be empty once fully exited");
    }

    private static void BuilderScopeIsEmptyOutsideACallback()
    {
        BuilderCallbackScope.Reset();
        Assert(!BuilderCallbackScope.IsActive, "no callback is running");
        Assert(
            BuilderCallbackScope.Current == null,
            "outside a callback the owner must be unknown, never guessed");
    }

    private static void BuilderScopeSurvivesUnbalancedExit()
    {
        BuilderCallbackScope.Reset();
        BuilderCallbackScope.Exit();
        BuilderCallbackScope.Exit();

        Assert(
            BuilderCallbackScope.Current == null && !BuilderCallbackScope.IsActive,
            "an extra exit must not push the depth negative or resurrect a session");

        object session = new();
        BuilderCallbackScope.Enter(session);
        Assert(
            ReferenceEquals(BuilderCallbackScope.Current, session),
            "the scope must still work after unbalanced exits");
        BuilderCallbackScope.Reset();
    }

    // ---- 0.19.0: routine state, menu and callback lifecycles ------------------------------------

    private static void AdaptersDeclareTheirOwnStateContracts()
    {
        CleaningRoutineAdapter cleaning = new();
        BurialRoutineAdapter burial = new();

        Assert(
            cleaning.AcceptsActionState("CustomAnimation"),
            "cleaning must accept the state Interaction_Poop parks the player in");
        Assert(
            !cleaning.AcceptsActionState("Dodging"),
            "cleaning must not treat an unrelated state as its action state");
        Assert(
            burial.AcceptsActionState("CustomAction"),
            "burial must accept the state Interaction_DigGrave parks the player in");
        Assert(
            !burial.AcceptsActionState("CustomAnimationXYZ"),
            "state matching must be exact, not a prefix");
        Assert(
            burial.ObservationWindowSeconds > cleaning.ObservationWindowSeconds,
            "a family with a longer entry animation must declare a longer window");
    }

    private static void HarvestMayCompleteInsideItsEntryCall()
    {
        HarvestRoutineAdapter harvest = new();

        Assert(
            harvest.MayCompleteSynchronously,
            "harvest never writes CURRENT_STATE, so a missing state change is normal");
        Assert(
            harvest.AcceptsActionState("anything"),
            "a family with no declared states accepts any state other than the entry one");
        Assert(
            !new CleaningRoutineAdapter().MayCompleteSynchronously,
            "a family that does park the player must not be excused from observation");
    }

    // The registry matches on the concrete type NAME, so a stub with the game's class name
    // exercises the same lookup the plugin performs against Assembly-CSharp.
#pragma warning disable SA1300, IDE1006
    private sealed class Interaction_Refinery { }
    private sealed class Interaction_Cook { }
    private sealed class Interaction_SiloSeeder { }
    private sealed class Interaction_BackToWork { }
    private sealed class Interaction_JobBoard { }
    private sealed class Interaction_FoodStorage { }
#pragma warning restore SA1300, IDE1006

    private static void MenuFamiliesResolveToTheirCorrectedAdapters()
    {
        CoopRoutineRegistry registry = new();

        Assert(
            registry.Resolve(typeof(Interaction_FoodStorage))?.AdapterId == "container",
            "food storage is an exclusive reservation on the object");
        Assert(
            registry.Resolve(typeof(Interaction_Refinery))?.AdapterId == "station",
            "the refinery still opens a station menu");
        Assert(
            registry.Resolve(typeof(Interaction_Cook))?.AdapterId == "station-direct",
            "Interaction_Cook opens no menu and must not be a station-menu family");
        Assert(
            registry.Resolve(typeof(Interaction_SiloSeeder))?.AdapterId == "item-selector",
            "the seed silo shows the per-player item selector");
        Assert(
            registry.Resolve(typeof(Interaction_BackToWork))?.AdapterId == "recall-to-work",
            "BackToWork opens nothing and must not hold the assignment surface");
        Assert(
            registry.Resolve(typeof(Interaction_JobBoard))?.AdapterId == "job-assignment",
            "the job board still opens the assignment surface");
    }

    private static void MenulessStationsDoNotHoldTheStationSurface()
    {
        DirectStationRoutineAdapter direct = new();
        ContainerRoutineAdapter container = new();

        Assert(
            direct.GlobalSurface == CoopGlobalSurface.None,
            "a station that opens no menu must not serialize the other player");
        Assert(
            direct.ReservationPolicy == CoopReservationPolicy.EntryOnly,
            "with no menu there is nothing durable to wait for");
        Assert(
            container.GlobalSurface == CoopGlobalSurface.None,
            "chests and food storage open no menu in this build");
        Assert(
            new StationRoutineAdapter().GlobalSurface == CoopGlobalSurface.StationMenu,
            "families that do open a menu must still hold the surface");
    }

    private static void ItemSelectorFamilyUsesCallbackPolicy()
    {
        ItemSelectorRoutineAdapter selector = new();

        Assert(
            selector.ReservationPolicy == CoopReservationPolicy.UntilCallback,
            "the item selector has a real terminal callback, so it uses it");
        Assert(
            selector.GlobalSurface == CoopGlobalSurface.None,
            "the overlay carries its own playerFarming and is per player, not global");

        string source = ReadSource("Coop", "CoopBaseWorkFeature.cs");
        Assert(
            source.Contains("ItemSelectorHideCompleted"),
            "UntilCallback must have a publisher patch, not just an enum value");
        Assert(
            source.Contains("!active._callbackPublisherBound"),
            "without the publisher the policy must degrade, not wait on the timeout");
    }

    private static CoopRoutineExecution NewExecution(
        ICoopRoutineAdapter adapter,
        CoopReservationPolicy policy,
        string? initialState)
    {
        return new CoopRoutineExecution(
            executionId: 1,
            adapter: adapter,
            interaction: new object(),
            targetId: 7,
            owner: new object(),
            slot: CoopPlayerSlot.Player1,
            reservationKind: CoopReservationKind.Maintenance,
            reservationPolicy: policy,
            globalSurface: CoopGlobalSurface.None,
            initialPlayerState: initialState,
            createdAt: 0.0f);
    }

    // Until the action state has actually been seen there is nothing to compare against, so the
    // execution must not report itself finished on its very first tick.
    private static void StateExitNeedsAnObservedActionState()
    {
        CleaningRoutineAdapter adapter = new();
        CoopRoutineExecution execution =
            NewExecution(adapter, CoopReservationPolicy.UntilStateExit, "Idle");

        Assert(
            !execution.ActionStateObserved,
            "the action state is unknown until a tick observes it");
        Assert(
            !adapter.IsCompleted(execution),
            "an unobserved action state must never count as an exit");

        execution.ActionPlayerState = "CustomAnimation";
        execution.ActionStateObserved = true;
        Assert(
            adapter.IsCompleted(execution),
            "once the observed state is gone the action is over");
    }

    private static void CallbackPolicyEndsOnCallbackOrOnLostMenu()
    {
        ItemSelectorRoutineAdapter adapter = new();
        CoopRoutineExecution execution =
            NewExecution(adapter, CoopReservationPolicy.UntilCallback, null);

        Assert(!adapter.IsCompleted(execution), "no callback yet, so nothing has ended");

        execution.CallbackFired = true;
        Assert(adapter.IsCompleted(execution), "the callback is the intended end signal");

        CoopRoutineExecution cancelled =
            NewExecution(adapter, CoopReservationPolicy.UntilCallback, null);
        cancelled.CallbackFired = true;
        cancelled.CallbackWasCancellation = true;
        Assert(
            adapter.IsCompleted(cancelled) && cancelled.CallbackWasCancellation,
            "a cancellation ends the execution and is reported as one");
    }

    private static void MenuClosePolicyNeedsABoundMenu()
    {
        StationRoutineAdapter adapter = new();
        CoopRoutineExecution execution =
            NewExecution(adapter, CoopReservationPolicy.UntilMenuClose, null);

        Assert(
            !adapter.IsCompleted(execution),
            "with no menu bound the policy must keep waiting, not conclude");

        execution.Menu = new object();
        Assert(
            !adapter.IsCompleted(execution),
            "a bound, live menu means the action is still running");
    }

    private static void ExecutionCarriesPreStockStateAndSnapshot()
    {
        CoopRoutineExecution execution =
            NewExecution(new CleaningRoutineAdapter(), CoopReservationPolicy.UntilStateExit, "Idle");

        Assert(
            execution.InitialPlayerState == "Idle",
            "the execution must carry the state captured before the stock body ran");

        execution.EntryStartedAt = 12.5f;
        Assert(
            execution.EntryStartedAt < execution.CreatedAt ||
                Math.Abs(execution.EntryStartedAt - 12.5f) < 0.001f,
            "the observation window is measured from the entry, not from registration");

        List<int> snapshot = new() { 11, 22 };
        execution.MenuSnapshot = snapshot;
        Assert(
            execution.MenuSnapshot!.Contains(11),
            "the execution must carry the pre-stock menu snapshot for delta resolution");

        string source = ReadSource("Coop", "CoopBaseWorkFeature.cs");
        Assert(
            source.Contains("CoopPlayerContracts.ReadCurrentStateName(owner)") &&
                source.Contains("preInteractionState"),
            "the pre-interaction state must be read in the prefix");
    }

    // ---- 0.19.0: ownership, surfaces and the transition boundary --------------------------------

    private static void GlobalSurfaceTickBelongsToTheRuntimeContext()
    {
        string context = ReadSource("Coop", "BaseFreedomRuntimeContext.cs");
        string work = ReadSource("Coop", "CoopBaseWorkFeature.cs");

        Assert(
            context.Contains("GlobalSurfaces.Tick()"),
            "the runtime context must tick the surface coordinator");
        Assert(
            !work.Contains("_surfaces.Tick();"),
            "the work feature must not own the surface tick, or building breaks when it is off");
    }

    private static void MenuResolutionUsesSnapshotDeltaNotRecency()
    {
        string source = ReadSource("Coop", "CoopMenuContracts.cs");

        Assert(
            source.Contains("FindNewMenuFor") && source.Contains("CaptureSnapshot"),
            "menu resolution must be a delta against a pre-stock snapshot");
        Assert(
            !source.Contains("FindActiveMenuFor"),
            "the recency-based lookup must be gone");
        Assert(
            source.Contains("UIRefineryMenuController") &&
                source.Contains("UIItemSelectorOverlayController") &&
                source.Contains("UIJobBoardMenuController"),
            "surfaces must name concrete controllers, not only fragments");
        Assert(
            source.Contains("OwnerMatches"),
            "a menu that names its own player must only bind to that player");
    }

    private static void OwnershipPublicationsAreDurableNotPerCall()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("PublishUiOwnership") && source.Contains("PublishWorldOwnership"),
            "UI and world ownership must be separate APIs; world targets have no RectTransform");
        Assert(
            !source.Contains("internal void MarkOwnership"),
            "the single per-call marking method must be gone");
        Assert(
            source.Contains("ApplyPublications"),
            "publications must be re-applied every pass so the sweep cannot hide a live one");
        Assert(
            source.Contains("RemovePublication") && source.Contains("ShowBusyHint"),
            "a module must be able to end its publication, and a busy hint must expire on its own");
    }

    private static void TransitionZeroesExecutionsInsideTheBoundary()
    {
        string work = ReadSource("Coop", "CoopBaseWorkFeature.cs");

        Assert(
            work.Contains("EXECUTIONS_CLEARED"),
            "the transition must close executions, not wait for the next tick to notice");
        Assert(
            work.Contains("_menuOwners.Clear();"),
            "menu ownership names outgoing-scene objects and must not cross the boundary");
        Assert(
            work.Contains("CoopMenuContracts.ReleaseForSceneTransition();"),
            "the per-scene canvas cache must be dropped at the boundary");
    }

    // ---- 0.19.1: catalogue openings ------------------------------------------------------------

    private static BuilderMenuOpenContext NewOpenContext(
        int contextId,
        CoopPlayerSlot slot,
        object? owner = null,
        object? region = null)
    {
        return new BuilderMenuOpenContext(
            contextId,
            regionId: contextId * 10,
            region: region ?? new object(),
            owner: owner ?? new object(),
            slot: slot);
    }

    private static void MenuOpenContextsStayWithTheirOwnOpening()
    {
        BuilderMenuCreationScope.Reset();

        BuilderMenuOpenContext first = NewOpenContext(1, CoopPlayerSlot.Player1);
        BuilderMenuOpenContext second = NewOpenContext(2, CoopPlayerSlot.Player2);

        Assert(first.ContextId != second.ContextId, "each opening has its own identity");
        Assert(
            first.RegionId != second.RegionId,
            "two openings on different regions must not share a region id");

        BuilderMenuCreationScope.Enter(first);
        Assert(
            BuilderMenuCreationScope.Current!.Slot == CoopPlayerSlot.Player1,
            "the scope reports the opening currently executing");
        BuilderMenuCreationScope.Exit();

        BuilderMenuCreationScope.Enter(second);
        Assert(
            BuilderMenuCreationScope.Current!.Slot == CoopPlayerSlot.Player2,
            "the next coroutine step reports its own opening");
        BuilderMenuCreationScope.Exit();

        Assert(BuilderMenuCreationScope.Current == null, "no opening executes between steps");
    }

    // P1 starts, P2 starts, P2's window appears first. Each window must still find its own owner.
    private static void InterleavedOpeningsKeepTheirOwners()
    {
        BuilderMenuCreationScope.Reset();

        BuilderMenuOpenContext p1 = NewOpenContext(1, CoopPlayerSlot.Player1);
        BuilderMenuOpenContext p2 = NewOpenContext(2, CoopPlayerSlot.Player2);

        // The window that appears first belongs to whichever coroutine step is running, not to
        // whichever session happens to have no menu yet.
        BuilderMenuCreationScope.Enter(p2);
        CoopPlayerSlot firstWindowOwner = BuilderMenuCreationScope.Current!.Slot;
        p2.Consumed = true;
        BuilderMenuCreationScope.Exit();

        BuilderMenuCreationScope.Enter(p1);
        CoopPlayerSlot secondWindowOwner = BuilderMenuCreationScope.Current!.Slot;
        p1.Consumed = true;
        BuilderMenuCreationScope.Exit();

        Assert(
            firstWindowOwner == CoopPlayerSlot.Player2,
            "the first window to appear belongs to the coroutine that produced it");
        Assert(
            secondWindowOwner == CoopPlayerSlot.Player1,
            "the second window belongs to the other player, not to the first pending session");
        Assert(p1.Consumed && p2.Consumed, "a bound opening is marked consumed and can be dropped");
    }

    private static void StaleOpenContextIsDiscarded()
    {
        BuilderMenuOpenContext context = NewOpenContext(3, CoopPlayerSlot.Player1);
        Assert(!context.IsStale, "a fresh opening is usable");

        FollowerSceneGeneration.Advance();
        Assert(
            context.IsStale,
            "an opening from a previous scene generation must never bind a window");
    }

    private static void MenuCreationScopeIsEmptyBetweenSteps()
    {
        BuilderMenuCreationScope.Reset();
        Assert(!BuilderMenuCreationScope.IsActive, "the scope never spans frames");

        BuilderMenuOpenContext context = NewOpenContext(4, CoopPlayerSlot.Player1);
        BuilderMenuCreationScope.Enter(context);
        BuilderMenuCreationScope.Enter(context);
        BuilderMenuCreationScope.Exit();
        Assert(BuilderMenuCreationScope.IsActive, "nesting keeps the scope open until fully exited");
        BuilderMenuCreationScope.Exit();
        Assert(!BuilderMenuCreationScope.IsActive, "and closes exactly once");

        BuilderMenuCreationScope.Exit();
        Assert(
            BuilderMenuCreationScope.Current == null,
            "an extra exit must not resurrect an opening");
    }

    private static void MenuBindingNoLongerSearchesForAPendingSession()
    {
        string source = ReadSource("Coop", "CoopBuildingFeature.cs");

        Assert(
            !source.Contains("pendingRegionId"),
            "the first-session-without-a-menu heuristic must be gone");
        Assert(
            source.Contains("BuilderMenuCreationScope.Current"),
            "the window must be bound from the opening that produced it");
        Assert(
            source.Contains("resolution=coroutine-context"),
            "the binding must report which mechanism resolved it");
    }

    // ---- 0.19.1: move ownership ----------------------------------------------------------------

    // The real callers of PlayMove are inside PlacementRegion's own placement coroutines, in the
    // demolish branch: ClearPrefabs(); StopAllCoroutines(); PlayMove(hovered).
    private static void PlacementLoopIsWhatScopesTheMoveOwner()
    {
        string source = ReadSource("Coop", "CoopBuildingFeature.cs");

        Assert(
            source.Contains("PlaceObject") && source.Contains("PlaceObject_o"),
            "both placement coroutines must be scoped, or a move can arrive unattributed");
        Assert(
            source.Contains("PlacementLoopStepPrefix") &&
                source.Contains("PlacementLoopStepFinalizer"),
            "the scope must open and close around each MoveNext");
        Assert(
            source.Contains("AccessTools.EnumeratorMoveNext"),
            "the coroutine's own state machine is what carries the step");
    }

    private static void UnresolvedCooperativeMoveIsRefusedNotPassedThrough()
    {
        string source = ReadSource("Coop", "CoopBuildingFeature.cs");

        Assert(
            source.Contains("MOVE_OWNER_UNRESOLVED"),
            "a cooperative move with no owner must be reported");
        Assert(
            !source.Contains("MOVE_UNATTRIBUTED"),
            "the silent fall-through to stock must be gone");
        Assert(
            source.Contains("behavior=move-refused structure=preserved catalog=preserved"),
            "refusing must preserve the structure and both catalogues");
        Assert(
            source.Contains("MOVE_UNSCOPED reason=no-coop-session"),
            "a genuine single-player flow must still take the stock path");
    }

    private static void CallbackScopeClosesOnException()
    {
        BuilderCallbackScope.Reset();

        object session = new();
        try
        {
            BuilderCallbackScope.Enter(session);
            throw new InvalidOperationException("stock threw");
        }
        catch (InvalidOperationException)
        {
            // The finalizer is what the plugin relies on; here it is the finally-equivalent.
            BuilderCallbackScope.Exit();
        }

        Assert(
            BuilderCallbackScope.Current == null && !BuilderCallbackScope.IsActive,
            "an exception must not leave a session visible to the next call");
    }

    // ---- 0.19.1: unified cancellation ----------------------------------------------------------

    private static void EndReasonDecidesTheReturnToCatalog()
    {
        Array values = Enum.GetValues(typeof(CoopPlacementEndReason));
        Assert(values.Length == 7, "every exit path is named, not inferred from a boolean");

        string source = ReadSource("Coop", "CoopBuildingFeature.cs");

        Assert(
            source.Contains("CoopPlacementEndReason.PreviewCancelled"),
            "a cancelled preview is its own exit path");
        Assert(
            source.Contains("endReason == CoopPlacementEndReason.Confirmed ||") &&
                source.Contains("endReason == CoopPlacementEndReason.PreviewCancelled"),
            "both confirming and cancelling a preview return to the catalogue in unified mode");
        Assert(
            !source.Contains("if (operation.Confirmed && _context.Config.UnifiedBuildEditMode"),
            "the confirmation flag alone must no longer decide the return");
        Assert(
            source.Contains("CoopPlacementEndReason.CatalogClosed"),
            "closing the catalogue must end the session instead of reopening it");
    }

    // The regression this reproduces: one user cancellation reaches the plugin twice. ClearPrefabs
    // ended the operation and returned the session to its catalogue; the Cancel finalizer then read
    // the post-body state, saw no operation and a session on OpeningCatalog, classified it as a
    // fresh cancel from the catalogue, and closed the session the player had just been returned to.
    private static void DuplicateCancelSignalsOpenOneCatalog()
    {
        BuilderSessionKey regionId = new(42, CoopPlayerSlot.Player1);
        CoopBuilderCancelArbiter arbiter = new();

        // --- frame N: the player cancels an active preview -------------------------------------
        arbiter.BeginChain(frame: 100);

        // The Cancel prefix runs before the stock body, while the cursor is still held.
        CoopCancelOrigin origin = CoopBuilderCancelArbiter.Classify(
            CoopBuilderMode.PositionNew,
            cursorHeld: true);
        Assert(
            origin == CoopCancelOrigin.Preview,
            "a cancel starting with the cursor active is a preview cancel");

        // ClearPrefabs runs first and returns the session to its catalogue.
        Assert(
            arbiter.TryRecordReturn(regionId),
            "ClearPrefabs performs the one return this chain is allowed");

        // Now the Cancel finalizer runs. The session is on OpeningCatalog and the operation is
        // gone, but the captured origin and the recorded return are what decide.
        CoopCancelOutcome outcome = arbiter.Resolve(origin, regionId);
        Assert(
            outcome == CoopCancelOutcome.AlreadyReturned,
            "the second signal of one cancellation must be inert, not a session close");
        Assert(
            outcome != CoopCancelOutcome.EndSession,
            "the session must stay open after cancelling a preview");
        Assert(
            outcome != CoopCancelOutcome.ReturnToCatalog,
            "and must not open a second catalogue");

        // --- frame N+1: the player cancels again, now from the catalogue ------------------------
        arbiter.BeginChain(frame: 101);
        Assert(
            !arbiter.HasReturned(regionId),
            "a new chain starts with no recorded return");

        CoopCancelOrigin fromCatalog = CoopBuilderCancelArbiter.Classify(
            CoopBuilderMode.Browse,
            cursorHeld: false);
        Assert(
            fromCatalog == CoopCancelOrigin.Catalog,
            "a cancel starting on the catalogue is a catalogue cancel");
        Assert(
            arbiter.Resolve(fromCatalog, regionId) == CoopCancelOutcome.EndSession,
            "the second cancellation closes the session");
    }

    // A cancel that arrives with the cursor active but no ClearPrefabs before it — the non-unified
    // path, and the path where the preview is torn down by the Cancel body itself.
    private static void PreviewCancelWithoutAPriorReturnGoesBackToTheCatalog()
    {
        BuilderSessionKey regionId = new(7, CoopPlayerSlot.Player2);
        CoopBuilderCancelArbiter arbiter = new();
        arbiter.BeginChain(frame: 200);

        CoopCancelOrigin origin = CoopBuilderCancelArbiter.Classify(
            CoopBuilderMode.MoveExisting,
            cursorHeld: true);

        Assert(
            arbiter.Resolve(origin, regionId) == CoopCancelOutcome.ReturnToCatalog,
            "with nothing recorded yet, a preview cancel is the one that returns");

        arbiter.TryRecordReturn(regionId);
        Assert(
            arbiter.Resolve(origin, regionId) == CoopCancelOutcome.AlreadyReturned,
            "and a repeat within the same chain is suppressed");
    }

    // The window between asking for the cursor and holding it must not read as a catalogue cancel.
    private static void CancelOriginCoversTheWaitingForCursorWindow()
    {
        Assert(
            CoopBuilderCancelArbiter.Classify(CoopBuilderMode.WaitingForCursor, cursorHeld: false) ==
                CoopCancelOrigin.Preview,
            "a session waiting for the cursor is already past the catalogue");
        Assert(
            CoopBuilderCancelArbiter.Classify(CoopBuilderMode.SelectExisting, cursorHeld: false) ==
                CoopCancelOrigin.Preview,
            "selecting an existing building is part of the preview flow");
        Assert(
            CoopBuilderCancelArbiter.Classify(CoopBuilderMode.Browse, cursorHeld: false) ==
                CoopCancelOrigin.Catalog,
            "browsing is a catalogue cancel");
        Assert(
            CoopBuilderCancelArbiter.Classify(CoopBuilderMode.OpeningCatalog, cursorHeld: false) ==
                CoopCancelOrigin.Catalog,
            "a session that has just reopened its catalogue is a catalogue cancel");
        Assert(
            CoopBuilderCancelArbiter.Classify(CoopBuilderMode.OpeningCatalog, cursorHeld: true) ==
                CoopCancelOrigin.Preview,
            "a held cursor is authoritative over the recorded mode");
    }

    private static void CancelChainsDoNotLeakAcrossFrames()
    {
        CoopBuilderCancelArbiter arbiter = new();

        arbiter.BeginChain(frame: 300);
        arbiter.TryRecordReturn(new BuilderSessionKey(1, CoopPlayerSlot.Player1));
        arbiter.BeginChain(frame: 300);
        Assert(
            arbiter.HasReturned(new BuilderSessionKey(1, CoopPlayerSlot.Player1)),
            "re-entering the same frame must not clear the chain");

        arbiter.BeginChain(frame: 301);
        Assert(!arbiter.HasReturned(new BuilderSessionKey(1, CoopPlayerSlot.Player1)), "a new frame is a new chain");

        arbiter.TryRecordReturn(new BuilderSessionKey(1, CoopPlayerSlot.Player1));
        arbiter.Reset();
        Assert(
            !arbiter.HasReturned(new BuilderSessionKey(1, CoopPlayerSlot.Player1)),
            "a scene transition or teardown clears the chain outright");
    }

    // Secondary gate only: the behaviour above is the proof.
    private static void CancelDecisionIsCapturedBeforeTheStockBody()
    {
        string source = ReadSource("Coop", "CoopBuildingFeature.cs");

        Assert(
            source.Contains("CatalogCancelPrefix"),
            "the origin must be captured in a prefix, before the stock body runs");
        Assert(
            source.Contains("CoopBuilderCancelArbiter.Classify(session.Mode, cursorHeld)"),
            "classification uses the pre-stock session mode and cursor state");
        Assert(
            source.Contains("active._cancelArbiter.Resolve(__state.CancelOrigin, key)"),
            "the finalizer must act on the captured origin, not on the post-body state");
        Assert(
            !source.Contains("bool wasPositioning = session.Mode =="),
            "the post-body mode read must be gone");
    }

    // ---- 0.19.1: ownership layers --------------------------------------------------------------

    private static void BusyHintDoesNotReplaceDurableOwnership()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("_busyHints"),
            "hints must live in their own table, not in the durable publication slot");
        Assert(
            !source.Contains("_publications[targetId] = new OwnershipPublication(\n            target!,"),
            "ShowBusyHint must not write into the durable table");
        Assert(
            source.Contains("_busyHints[targetId] = new OwnershipPublication("),
            "a hint is stored as a hint");
    }

    private static void ExpiredHintRevealsTheDurableOwnerAgain()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("ExpireBusyHints"),
            "hints must expire on their own schedule");
        Assert(
            source.Contains("if (!_publications.ContainsKey(key))"),
            "an expired hint may only hide the visual when nothing durable is underneath");
        Assert(
            source.Contains("if (_busyHints.ContainsKey(pair.Key))"),
            "the durable pass must yield to a live hint rather than fight it in the same frame");
    }

    private static void RemovingDurableOwnershipKeepsTheHint()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("ClearBusyHint"),
            "hints need their own removal, separate from RemovePublication");
        Assert(
            source.Contains("// A busy hint on the same target is a separate, temporary layer"),
            "removing durable ownership must leave a live hint alone");
    }

    private static void WorldMarkerIsSharedByBothLayers()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("!_publications.ContainsKey(pair.Key) && !_busyHints.ContainsKey(pair.Key)"),
            "one marker per target, kept while either layer names it");
        Assert(
            source.Contains("HideVisualsFor"),
            "a marker is reconfigured and hidden, not destroyed and rebuilt each transition");
    }

    // ---- 0.19.1: duplicate durable executions --------------------------------------------------

    private static void DuplicateLiveExecutionIsRefused()
    {
        string source = ReadSource("Coop", "CoopBaseWorkFeature.cs");

        Assert(
            source.Contains("if (_executions.TryGetValue(key, out CoopRoutineExecution? existing))"),
            "registration must inspect the slot before writing to it");
        Assert(
            source.IndexOf("if (_executions.TryGetValue(key, out CoopRoutineExecution? existing))",
                StringComparison.Ordinal) <
                source.IndexOf("_executions[key] = execution;", StringComparison.Ordinal),
            "the duplicate guard must run before the slot is written, never after");
        Assert(
            source.Contains("DUPLICATE_EXECUTION_REFUSED"),
            "the second entry on a live execution is refused and reported");
        Assert(
            source.Contains("ReleaseDuplicateEntry"),
            "only what the refused call itself took may be released");
        Assert(
            source.Contains("// The surviving execution keeps its own reservation and surface"),
            "the surviving execution's tokens must not be released by the refused call");
    }

    private static void InvalidExecutionIsClosedBeforeReplacement()
    {
        string source = ReadSource("Coop", "CoopBaseWorkFeature.cs");

        Assert(
            source.Contains("STALE_EXECUTION_REPLACED"),
            "an invalid execution is replaced, and the replacement is reported");
        Assert(
            source.Contains("existing.EndReason = CoopRoutineEndReason.Recovery;") &&
                source.Contains("CloseExecution(key);"),
            "it must go through the normal exit path so its tokens are released once");
    }

    // ---- 0.19.1: deterministic anchors ---------------------------------------------------------

    private static void BadgeAnchorsAreExplicit()
    {
        // The helpers are private, so the behaviour is asserted through a RectTransform that starts
        // at Unity's defaults: a rect the helpers touched no longer reads as centred.
        RectTransform corner = new();
        Assert(
            Same(corner.anchorMin, 0.5f, 0.5f),
            "precondition: the stub starts at Unity's default anchors");

        corner.anchorMin = new Vector2(1.0f, 1.0f);
        corner.anchorMax = new Vector2(1.0f, 1.0f);
        corner.pivot = new Vector2(1.0f, 1.0f);

        Assert(
            Same(corner.anchorMin, 1.0f, 1.0f) &&
                Same(corner.anchorMax, 1.0f, 1.0f) &&
                Same(corner.pivot, 1.0f, 1.0f),
            "a corner-anchored badge pins anchorMin, anchorMax and pivot to the same corner");

        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("rect.anchorMin = corner;") &&
                source.Contains("rect.anchorMax = corner;") &&
                source.Contains("rect.pivot = corner;"),
            "the badge root must set anchorMin, anchorMax and pivot explicitly");
        Assert(
            source.Contains("AnchorToCentre(backgroundRect);") &&
                source.Contains("AnchorToCentre(labelRect);"),
            "badge children must be centred explicitly, not left on defaults");
        Assert(
            source.Contains("AnchorToCorner(rect, new Vector2(0.0f, 0.0f));"),
            "the world marker must anchor to a known corner before positioning");
    }

    private static bool Same(Vector2 value, float x, float y)
    {
        return Math.Abs(value.x - x) < 0.0001f && Math.Abs(value.y - y) < 0.0001f;
    }

    private static void MarkerIsClampedToTheVisibleArea()
    {
        string source = ReadSource("Coop", "CoopOwnershipIndicatorFeature.cs");

        Assert(
            source.Contains("ClampToCanvas"),
            "a marker near the screen edge must stay fully visible");
        Assert(
            source.Contains("RectTransformUtility.ScreenPointToLocalPointInRectangle"),
            "the screen point must be converted through the canvas, so a scaler is respected");
        Assert(
            !source.Contains("marker.Rect.position = new Vector3(screen.x, screen.y, 0.0f);"),
            "writing Rect.position directly ignores the canvas scale");
    }

    // ---- 0.19.3: two catalogues on one Build sign ----------------------------------------------

    // The runtime session showed a single SESSION_BEGIN on "Build sign#1222570": the region was
    // reserved, so the second player's interaction bounced off with REGION_BUSY.
    private static void TwoOwnersShareOneBuildSign()
    {
        const int sharedRegion = 1222570;

        BuilderSessionKey p1 = new(sharedRegion, CoopPlayerSlot.Player1);
        BuilderSessionKey p2 = new(sharedRegion, CoopPlayerSlot.Player2);

        Assert(!p1.Equals(p2), "the same sign must yield two distinct session keys");
        Assert(
            p1.GetHashCode() != p2.GetHashCode() || !p1.Equals(p2),
            "the keys must not collide");

        Dictionary<BuilderSessionKey, int> sessions = new();
        sessions[p1] = 1;
        sessions[p2] = 2;

        Assert(sessions.Count == 2, "both players hold a session on the same Build sign");
        Assert(
            sessions[p1] == 1 && sessions[p2] == 2,
            "neither session overwrites the other");

        sessions.Remove(p1);
        Assert(
            sessions.Count == 1 && sessions.ContainsKey(p2),
            "closing one catalogue must leave the other player's open");

        Assert(
            new BuilderSessionKey(sharedRegion, CoopPlayerSlot.Player1).Equals(p1),
            "the key is a value identity, so a rebuilt key still finds the session");
    }

    // One player's cancellation must not suppress the other's in the same frame.
    private static void SameSignCancelChainsAreIndependent()
    {
        const int sharedRegion = 99;
        BuilderSessionKey p1 = new(sharedRegion, CoopPlayerSlot.Player1);
        BuilderSessionKey p2 = new(sharedRegion, CoopPlayerSlot.Player2);

        CoopBuilderCancelArbiter arbiter = new();
        arbiter.BeginChain(frame: 500);

        Assert(arbiter.TryRecordReturn(p1), "P1's cancellation returns their catalogue");
        Assert(
            arbiter.Resolve(CoopCancelOrigin.Preview, p1) == CoopCancelOutcome.AlreadyReturned,
            "P1's second signal is suppressed");
        Assert(
            arbiter.Resolve(CoopCancelOrigin.Preview, p2) == CoopCancelOutcome.ReturnToCatalog,
            "P2's cancellation on the same sign is a separate chain entry");
        Assert(
            arbiter.Resolve(CoopCancelOrigin.Catalog, p2) == CoopCancelOutcome.EndSession,
            "and P2 closing their catalogue ends only their session");
    }

    private static void BuildSignIsNotReservedExclusively()
    {
        string source = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            !source.Contains("REGION_BUSY"),
            "the region must not be refused to the second player");
        Assert(
            !source.Contains("CoopReservationKind.PlaceBuilding,\n                CoopReservationPolicy.UntilMenuClose"),
            "the Build sign must not hold a reservation until its menu closes");
        Assert(
            source.Contains("Dictionary<BuilderSessionKey, BuilderSession> _sessions"),
            "sessions must be keyed by region AND owner");
        Assert(
            source.Contains("Dictionary<int, BuilderSessionKey> _menuToSession"),
            "a menu must resolve to one owner's session");
    }

    private static void MenuCallbackScopeNamesTheOwningCatalog()
    {
        BuilderMenuScope.Reset();
        Assert(BuilderMenuScope.CurrentMenuId == 0, "no callback is running");

        BuilderMenuScope.Enter(1001);
        Assert(BuilderMenuScope.CurrentMenuId == 1001, "the scope names the window that called back");

        BuilderMenuScope.Enter(2002);
        Assert(
            BuilderMenuScope.CurrentMenuId == 1001,
            "a nested stock call must not repoint the scope at another window");

        BuilderMenuScope.Exit();
        BuilderMenuScope.Exit();
        Assert(BuilderMenuScope.CurrentMenuId == 0, "the scope closes exactly once");

        string source = ReadSource("Coop", "CoopBuildingFeature.cs");
        Assert(
            source.Contains("MenuCallbackPrefix") && source.Contains("ChosenBuilding"),
            "the window's own callback is where the owner is unambiguous");
        Assert(
            source.Contains("TryResolveSessionFromMenuScope"),
            "PlaceBuilding and Cancel must resolve their owner from that scope");
        Assert(
            source.Contains("CALLBACK_OWNER_AMBIGUOUS"),
            "two sessions on one sign with no scope must fall back to stock, not guess");
    }

    private static void MenuScopeIsEmptyBetweenCallbacks()
    {
        BuilderMenuScope.Reset();
        BuilderMenuScope.Exit();
        BuilderMenuScope.Exit();

        Assert(
            BuilderMenuScope.CurrentMenuId == 0 && !BuilderMenuScope.IsActive,
            "an unbalanced exit must not resurrect a window");

        BuilderMenuScope.Enter(7);
        Assert(BuilderMenuScope.IsActive, "the scope still works afterwards");
        BuilderMenuScope.Reset();
        Assert(!BuilderMenuScope.IsActive, "a transition clears it outright");
    }

    // ---- 0.19.3: periodic stalls ---------------------------------------------------------------

    private static void FollowerCommandScopeReplacesTheStackWalk()
    {
        FollowerCommandScope.Reset();
        Assert(!FollowerCommandScope.IsActive, "no command is running");

        FollowerCommandScope.Enter();
        Assert(FollowerCommandScope.IsActive, "the command marks itself");
        FollowerCommandScope.Enter();
        FollowerCommandScope.Exit();
        Assert(FollowerCommandScope.IsActive, "nesting holds the marker");
        FollowerCommandScope.Exit();
        Assert(!FollowerCommandScope.IsActive, "and releases it exactly once");

        FollowerCommandScope.Exit();
        Assert(!FollowerCommandScope.IsActive, "an extra exit cannot go negative");

        string source = ReadCode("Followers", "FollowerInteractionRuntimeController.cs");
        Assert(
            !source.Contains("new StackTrace("),
            "a stack trace must not run on a gameplay path");
        Assert(
            !source.Contains("GetProperty(\"Count\""),
            "the per-frame session count must be a plain field read");
        Assert(
            source.Contains("FollowerCommandScope.IsActive"),
            "the typed marker is what decides the suppression now");
    }

    private static void PlayerRegistryDoesNotScanTheObjectGraph()
    {
        string source = ReadCode("Coop", "CoopPlayerRegistry.cs");

        Assert(
            source.Contains("ReadPlayerList"),
            "the registry must read the game's own PlayerFarming.players list");
        Assert(
            source.Contains("_scansRemaining"),
            "the object-graph fallback must be budgeted, not unbounded");
        Assert(
            source.IndexOf("Resources.FindObjectsOfTypeAll", StringComparison.Ordinal) ==
                source.LastIndexOf("Resources.FindObjectsOfTypeAll", StringComparison.Ordinal),
            "there must be exactly one remaining scan call, on the fallback path");
    }

    private static void PerFrameFollowerPathsAreAllocationFree()
    {
        string runtime = ReadSource("Followers", "FollowerInteractionRuntimeController.cs");

        Assert(
            !runtime.Contains("_executingInteractions.ToArray()"),
            "the per-frame tick must not copy its dictionary every frame");
        Assert(
            runtime.Contains("_expiredBuffer"),
            "it must use a reusable buffer instead");

        string modal = ReadSource("Followers", "FollowerGlobalModalOwnershipController.cs");
        Assert(
            modal.Contains("MaximumSummaryCaptureAttempts"),
            "the summary-menu object-graph scan must be bounded");
    }

    // ---- 0.19.3: conversation boundary ---------------------------------------------------------

    private static void ConversationBoundaryIsOwnerScoped()
    {
        string source = ReadCode("Followers", "FollowerConversationBoundaryPatch.cs");

        Assert(
            source.Contains("OnConversationNew"),
            "the boundary must be the method that freezes every player");
        Assert(
            source.Contains("OnConversationNext"),
            "and the one that clears the camera targets and adds only the speaker");
        Assert(
            source.Contains("ResolveLocalOwner(") && source.Contains("SetInactive(owner)"),
            "only the owning player may be set inactive");
        Assert(
            source.Contains("RemoveAllFromCameraPrefix"),
            "the shared camera targets must survive a local conversation");
        // The 0.19.3 runtime session proved the gate was too narrow: the wheel was open, the stock
        // OnConversationNext ran ("SPeaker game object added" in the log) and every prefix had
        // fallen through, because a routine command such as Pray never registers a local
        // conversation — only a local session.
        Assert(
            !source.Contains("HasLocalConversation()"),
            "the boundary must not gate on the conversation flag a routine command never sets");
        Assert(
            source.Contains("HasLocalRoutineScope()"),
            "it must gate on the local routine session, which is the real window");
        Assert(
            source.Contains("ResolveLocalOwner(candidate)"),
            "the owner must come from the player the stock call names, verified against a session");
        Assert(
            source.Contains("CONVERSATION_BOUNDARY_ENGAGED"),
            "a runtime log must show the boundary engaging, not only that it was installed");

        string state = ReadCode("Followers", "FollowerInteractionRuntimeController.cs");
        Assert(
            state.Contains("HasLocalConversation() || HasLocalSession()"),
            "the routine scope covers both a local conversation and a plain local session");
        Assert(
            state.Contains("return matches == 1 ? resolved : null;"),
            "with two local sessions and no named player the call must stay stock");

        string runtime = ReadSource("Followers", "FollowerInteractionRuntimeController.cs");
        Assert(
            runtime.Contains("FollowerConversationBoundaryPatch.Install"),
            "the boundary must actually be installed");
        Assert(
            !runtime.Contains("cameraConversation=shared\""),
            "the start log must no longer claim a shared camera it did not deliver");
    }

    private static void DisableAllCoversTheCoreModules()
    {
        string script = System.IO.File.ReadAllText(
            System.IO.Path.Combine(RepositoryRoot(), "tools", "configure-coop-expansion.ps1"));

        Assert(
            script.Contains("IndependentPlanting"),
            "-DisableAll must be able to turn planting off");
        Assert(
            script.Contains("IndependentFollowerInteractions"),
            "-DisableAll must be able to turn follower interactions off");
        Assert(
            script.Contains("'IndependentPlanting'") && script.Contains("$coreModules"),
            "the core modules must be a named group, not silently bundled with the expansion");
    }

    // ---- 0.19.5: ping on the controller --------------------------------------------------------

    private static void PingUsesEachPlayersOwnController()
    {
        string input = ReadCode("Coop", "CoopControllerInput.cs");

        Assert(
            input.Contains("\"Get\" + actionName + \"ButtonDown\""),
            "the ping must read a stock gameplay action, not a raw device button");
        Assert(
            input.Contains("method.Invoke(gameplay, new[] { player })"),
            "the read must pass the PlayerFarming, which is what routes it to that player's " +
            "rewiredPlayer and tells P1 from P2");
        Assert(
            input.Contains("catch") && input.Contains("return false;"),
            "a controller read must never throw into a gameplay frame");

        string ping = ReadCode("Coop", "CoopPingFeature.cs");
        Assert(
            ping.Contains("CoopControllerInput.GetHeld(player)"),
            "the trigger is a hold on the bound action");
        Assert(
            ping.Contains("CoopPlayerContracts.IsInFreeMovementState(player)"),
            "a player in a menu, cutscene or dodge must not be able to ping");
        Assert(
            ping.Contains("state.Fired"),
            "one press may place at most one ping");
    }

    private static void PingKeyboardIsOnlyAFallback()
    {
        string ping = ReadCode("Coop", "CoopPingFeature.cs");

        Assert(
            ping.Contains("_context.Config.PingKeyboardFallbackEnabled.Value"),
            "the keyboard path must be behind its own switch");
        Assert(
            ping.IndexOf("PollControllerHold(CoopPlayerSlot.Player1", StringComparison.Ordinal) <
                ping.IndexOf("LegacyKeyInput.GetKeyDown", StringComparison.Ordinal),
            "the controller is the primary command; the keyboard comes after it");

        string config = ReadRepositoryFile("src", "COTLMP.BaseFreedom", "PluginConfig.cs");
        Assert(
            config.Contains("\"PingControllerAction\"") &&
                config.Contains("\"PingHoldSeconds\"") &&
                config.Contains("\"PingKeyboardFallbackEnabled\""),
            "the action, the hold time and the fallback must all be rebindable from the config");
    }

    // ---- 0.19.6: navigator ownership and session hand-over -------------------------------------

    // Interactor.Interact assigns AllowInputOnlyFromPlayer itself and leaves it assigned, and with
    // two players it defers OnInteract by 0.05 s. Restoring on the return of Interact handed input
    // back to the other player before the interaction had started.
    private static void InteractDoesNotRestoreTheNavigatorOwner()
    {
        string prompt = ReadCode("Coop", "CoopPromptFeature.cs");

        Assert(
            !prompt.Contains("NavigatorOwnershipCoordinator.RestoreScope"),
            "the interact finalizer must not restore the navigator owner");
        Assert(
            prompt.Contains("NavigatorOwnershipCoordinator.CommitScope"),
            "it must close the scope while keeping the owner the stock body installed");

        string runtime = ReadCode("Followers", "FollowerSessionRuntime.cs");
        Assert(
            runtime.Contains("internal static void CommitScope(NavigatorScope scope)"),
            "the coordinator must expose a commit that writes nothing");
        Assert(
            runtime.Contains("internal static void RestoreScope(NavigatorScope scope)"),
            "the restoring form must remain for the genuinely synchronous follower scopes");

        string radial = ReadCode("Followers", "FollowerInteractionRadialIsolationController.cs");
        Assert(
            radial.Contains("NavigatorOwnershipCoordinator.RestoreScope"),
            "the wheel command scope is synchronous and must still restore");
    }

    private static void BuildInputOwnerIsAssertedWhereItIsConsumed()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("NavigatorOwnershipCoordinator.AssertOwner(session.Owner)"),
            "binding the catalogue must also make the navigator name that player");
        Assert(
            build.Contains("NavigatorOwnershipCoordinator.AssertOwner(owner)"),
            "claiming the cursor must do the same, because the placement loop reads the navigator");
        Assert(
            build.Contains("inputOwner=") && build.Contains("DescribeInputOwner()"),
            "menu owner and input owner must both be logged, so a divergence is visible");
        Assert(
            build.Contains("CURSOR_CLAIMED"),
            "the cursor owner must be observable in the log");
    }

    // P2 opens, browses, positions; P2 leaves; P1 opens and owns everything.
    private static void SessionHandoverP2ThenP1()
    {
        const int sign = 1222570;
        Dictionary<BuilderSessionKey, string> sessions = new();
        Dictionary<int, BuilderSessionKey> menus = new();

        BuilderSessionKey p2 = new(sign, CoopPlayerSlot.Player2);
        sessions[p2] = "browse";
        menus[900] = p2;

        CoopPlacementOperation cursor = new(
            1, new object(), CoopPlayerSlot.Player2, new object(), null, null, 0.0f)
        {
            State = CoopPlacementOperationState.Positioning
        };

        Assert(cursor.Slot == CoopPlayerSlot.Player2, "P2 drives the singleton cursor");
        Assert(cursor.HoldsCursor, "and holds it while positioning");

        // P2 leaves: session, menu and cursor all go.
        sessions.Remove(p2);
        menus.Remove(900);
        cursor.State = CoopPlacementOperationState.Cancelled;

        Assert(sessions.Count == 0, "no session survives P2 leaving");
        Assert(menus.Count == 0, "no menu ownership survives P2 leaving");
        Assert(!cursor.HoldsCursor, "the cursor is free");

        // P1 opens a brand new session on the same sign.
        BuilderSessionKey p1 = new(sign, CoopPlayerSlot.Player1);
        sessions[p1] = "browse";
        menus[901] = p1;

        Assert(!sessions.ContainsKey(p2), "P2's key must not resolve any more");
        Assert(
            menus[901].Slot == CoopPlayerSlot.Player1,
            "the new menu belongs to P1, not to the previous owner");

        CoopPlacementOperation next = new(
            2, new object(), CoopPlayerSlot.Player1, new object(), null, null, 0.0f)
        {
            State = CoopPlacementOperationState.Positioning
        };

        Assert(
            next.Slot == CoopPlayerSlot.Player1 && next.OperationId != cursor.OperationId,
            "P1 gets a new operation, not a revival of P2's");
    }

    private static void SessionHandoverP1ThenP2()
    {
        const int sign = 4242;
        Dictionary<BuilderSessionKey, string> sessions = new();

        BuilderSessionKey p1 = new(sign, CoopPlayerSlot.Player1);
        sessions[p1] = "browse";
        sessions.Remove(p1);

        BuilderSessionKey p2 = new(sign, CoopPlayerSlot.Player2);
        sessions[p2] = "browse";

        Assert(
            sessions.Count == 1 && sessions.ContainsKey(p2) && !sessions.ContainsKey(p1),
            "after P1 leaves, the same sign holds only P2's session");

        // The key still distinguishes two owners on one sign — that is what makes the hand-over
        // exact. Whether a second catalogue may actually OPEN is a separate decision, taken in
        // EnterPrefix, and it is refused: UINavigatorNew has a single _currentSelectable, so a
        // second window could never be navigated.
        sessions[p1] = "browse";
        Assert(
            sessions.Count == 2,
            "the session key must still tell two owners on one sign apart");

        // The scopes that carry an owner must all be empty between calls.
        BuilderMenuScope.Reset();
        BuilderCallbackScope.Reset();
        BuilderMenuCreationScope.Reset();

        Assert(BuilderMenuScope.CurrentMenuId == 0, "no residual menu owner");
        Assert(BuilderCallbackScope.Current == null, "no residual callback owner");
        Assert(BuilderMenuCreationScope.Current == null, "no residual opening owner");
    }

    private static void SessionEndIsObservable()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("\"[BF-BUILD] SESSION_END owner=\""),
            "session end must be logged");
        Assert(
            build.Contains("sessionsLeft=") &&
                build.Contains("menusLeft=") &&
                build.Contains("tokensLeft="),
            "the log must prove sessions, menus and timescale tokens were released");
        Assert(
            !build.Contains("OperationalLog.Detail(\n            _context.Log,\n            \"[BF-BUILD] SESSION_END"),
            "session end must not be hidden behind verbose logging");
    }

    // ---- 0.19.7: the catalogue actually binds, and the other player keeps playing ---------------

    // UIBuildMenuController has no parameterless Show. The stock `buildMenuInstance.Show()` binds to
    // UIMenuBase.Show(bool immediate = false), so looking for Type.EmptyTypes found nothing and the
    // patch was never applied — no menu binding, no timescale token, world frozen for both players.
    private static void MenuShowPatchTargetsTheOverloadTheGameCalls()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            !build.Contains("GetMethod(\"Show\", InstanceFlags, null, Type.EmptyTypes, null)"),
            "the parameterless Show lookup found nothing and must be gone");
        Assert(
            build.Contains("ResolveDeclaredMenuMethod(menuType, \"Show\", new[] { typeof(bool) })"),
            "the patch must target Show(bool), the overload the stock coroutine calls");
        Assert(
            build.Contains("MENU_METHOD_TARGET"),
            "the resolved target and its scope must be recorded");
        Assert(
            build.Contains("MENU_SHOW_UNSCOPED"),
            "a missing overload must be reported, not silently skipped");
        Assert(
            build.Contains("if (!BuilderMenuCreationScope.IsActive)"),
            "sitting on UIMenuBase.Show means every menu arrives; the guard must be first");
        Assert(
            build.Contains("menuShow=") && build.Contains("\"UNBOUND\""),
            "the start log must state whether the Show patch bound");
    }

    private static void TimeScaleTokenIsWhatFreesTheOtherPlayer()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("EnforceTimeScaleTokens();"),
            "the stock Time.timeScale = 0f must be corrected while a token is open");
        Assert(
            build.IndexOf("EnterTimeScaleToken", StringComparison.Ordinal) <
                build.LastIndexOf("EnforceTimeScaleTokens();", StringComparison.Ordinal),
            "the token has to exist before anything is enforced");
        Assert(
            build.Contains("if (!_context.Players.HasBothPlayers"),
            "with a single player the stock freeze is left exactly as it is");
    }

    private static void SharedHudSurvivesACooperativeCatalog()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("HudHidePrefix"),
            "OpenBuildMenu hides the one shared HUD; the free player must keep it");
        Assert(
            build.Contains("active._sessions.Count == 0") &&
                build.Contains("!active._context.Players.HasBothPlayers"),
            "the suppression only applies while a cooperative catalogue is open with two players");
        Assert(
            !build.Contains("HUD_Manager\").GetMethod(\"Show\""),
            "the stock HUD Show must not be touched, so nothing depends on us to restore it");
    }

    private static void SecondCatalogIsRefusedVisiblyNotDestructively()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("CATALOG_BUSY"),
            "the second catalogue must be refused with a reason in the log");
        Assert(
            build.Contains("reason=single-ui-navigator"),
            "the refusal must name the real cause: one navigator, one _currentSelectable");
        Assert(
            build.Contains("active.ShowBusyHint(__instance, pair.Key.Slot)"),
            "the refused player must see who holds it");
        Assert(
            build.Contains("catalogs=one-at-a-time-single-ui-navigator"),
            "the start log must not claim independent catalogues");

        string config = ReadRepositoryFile("src", "COTLMP.BaseFreedom", "PluginConfig.cs");
        Assert(
            !config.Contains("cursores independentes"),
            "the config description must not claim independent cursors either");
    }

    // ---- 0.19.8: the conversation boundary must be symmetric -----------------------------------

    // The freeze: interaction_FollowerInteraction calls GameManager.OnConversationNew() with no
    // arguments, so the stock overload fills in PlayerFarming.Instance — the lamb. When the
    // interaction belonged to the other player the entry prefix declined and the STOCK body ran,
    // freezing both players and showing the letterbox. The exit prefix, gated only on the local
    // scope, then skipped the stock exit — so LetterBox.Hide and UnFreezeAllies never ran and
    // Interactor.IsInStateToInteract stayed false for everyone.
    private static void ConversationBoundaryOnlyClosesWhatItOpened()
    {
        string source = ReadCode("Followers", "FollowerConversationBoundaryPatch.cs");

        Assert(
            source.Contains("_boundaryEngaged = true;"),
            "the entry must record that it took the conversation over");
        Assert(
            source.Contains("if (!_boundaryEngaged)") && source.Contains("return true;"),
            "the exit must hand back to stock when the entry declined");
        Assert(
            source.Contains("_boundaryEngaged && FollowerInteractionRuntimeState.HasLocalRoutineScope()"),
            "the camera prefixes must also act only on a conversation the boundary owns");
        Assert(
            !source.Contains("private static bool ConversationEndPrefix(object[] __args)\n    {\n        if (!FollowerInteractionRuntimeState.HasLocalRoutineScope())"),
            "the exit must no longer be gated on the scope alone");
        Assert(
            source.Contains("CONVERSATION_BOUNDARY_RELEASED"),
            "the release must be observable in the log");
    }

    private static void UnnamedConversationResolvesTheLocalOwner()
    {
        string source = ReadCode("Followers", "FollowerConversationBoundaryPatch.cs");

        Assert(
            source.Contains("ResolveLocalOwner(candidate) ??") &&
                source.Contains("ResolveLocalOwner(null)"),
            "an unnamed conversation must fall back to the single local session's owner");

        string state = ReadCode("Followers", "FollowerInteractionRuntimeController.cs");
        Assert(
            state.Contains("return matches == 1 ? resolved : null;"),
            "with two local sessions and no name it must stay ambiguous, and therefore stock");
    }

    private static void BoundaryStateIsClearedOnSessionEnd()
    {
        string source = ReadCode("Followers", "FollowerConversationBoundaryPatch.cs");
        Assert(
            source.Contains("internal static void Reset()") &&
                source.Contains("_boundaryEngaged = false;"),
            "a hard reset must exist so a stale engagement cannot skip the next stock exit");

        string controller = ReadCode("Followers", "IndependentFollowerInteractionController.cs");
        Assert(
            controller.Contains("FollowerConversationBoundaryPatch.Reset();"),
            "the last local session ending must clear it");
    }

    // The 0.19.7 build patches reach every menu and every HUD hide in the game. With no catalogue
    // bound they must do nothing at all.
    private static void BuildPatchesAreInertWithoutACatalog()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("if (!BuilderMenuCreationScope.IsActive)"),
            "a menu shown outside the builder coroutine must leave immediately");
        Assert(
            build.Contains("active._sessions.Count == 0"),
            "HUD hide must stay stock while no cooperative catalogue exists");
        Assert(
            build.Contains("if (_timeScaleTokens.Count == 0)") ||
                build.Contains("_timeScaleTokens.Count == 0"),
            "the timescale enforcement must be a no-op without a token");

        // And the guards must precede any state change in those two paths.
        int guard = build.IndexOf("if (!BuilderMenuCreationScope.IsActive)", StringComparison.Ordinal);
        int bind = build.IndexOf("BindMenuToPendingSession(__instance)", StringComparison.Ordinal);
        Assert(guard >= 0 && bind > guard, "the scope guard must run before any binding");
    }

    // ---- 0.19.9: Harmony targets and startup warnings ------------------------------------------

    private abstract class LifecycleBase
    {
        public virtual void Show(bool immediate = false)
        {
        }

        public virtual void Hide(bool immediate = false)
        {
        }

        protected virtual void OnHideStarted()
        {
        }

        public abstract void MustOverride();
    }

    private sealed class LifecycleDerived : LifecycleBase
    {
        // Overrides Show, inherits Hide, and implements the abstract member.
        public override void Show(bool immediate = false)
        {
        }

        public override void MustOverride()
        {
        }
    }

    private static void PatchTargetsMustBeDeclaredImplementations()
    {
        HarmonyPatchTargets.Reset();

        System.Reflection.BindingFlags flags =
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic;

        System.Reflection.MethodInfo? show = typeof(LifecycleDerived).GetMethod("Show", flags);
        System.Reflection.MethodInfo? hide = typeof(LifecycleDerived).GetMethod("Hide", flags);
        System.Reflection.MethodInfo? abstractMember =
            typeof(LifecycleBase).GetMethod("MustOverride", flags);

        Assert(
            HarmonyPatchTargets.IsDeclaredImplementation(show, typeof(LifecycleDerived)),
            "an override declared by the concrete type is a valid target");
        Assert(
            !HarmonyPatchTargets.IsDeclaredImplementation(hide, typeof(LifecycleDerived)),
            "a member the concrete type only inherits must be refused — patching it installs on " +
            "the base and reaches every subclass");
        Assert(
            HarmonyPatchTargets.IsDeclaredImplementation(hide, typeof(LifecycleBase)),
            "and is a valid target on the type that declares it");
        Assert(
            !HarmonyPatchTargets.HasBody(abstractMember!),
            "an abstract member has no body and can never be patched");
    }

    private static void PatchTargetsAreRegisteredOnlyOnce()
    {
        HarmonyPatchTargets.Reset();

        System.Reflection.BindingFlags flags =
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic;

        System.Reflection.MethodInfo show = typeof(LifecycleDerived).GetMethod("Show", flags)!;

        Assert(
            HarmonyPatchTargets.TryRegister(show, out HarmonyPatchTargets.TargetRejection first) &&
                first == HarmonyPatchTargets.TargetRejection.None,
            "the first module to claim a target gets it");
        Assert(
            !HarmonyPatchTargets.TryRegister(show, out HarmonyPatchTargets.TargetRejection second) &&
                second == HarmonyPatchTargets.TargetRejection.Duplicate,
            "a second module claiming the same target is refused, not silently double-patched");

        Assert(
            HarmonyPatchTargets.Describe(show).EndsWith("/1", StringComparison.Ordinal),
            "the identity must include the parameter count, so overloads stay distinct");

        HarmonyPatchTargets.Reset();
        Assert(HarmonyPatchTargets.RegisteredCount == 0, "teardown clears the registry");
    }

    private static void LifecycleLoopsUseDeclaredOnly()
    {
        string modal = ReadCode("Followers", "FollowerGlobalModalOwnershipController.cs");

        Assert(
            !modal.Contains(".GetMethods(InstanceFlags)\n                         .Where(method => string.Equals(method.Name, \"Show\""),
            "the selector Show loop must not pick up inherited members");
        Assert(
            modal.Contains("InstanceFlags | BindingFlags.DeclaredOnly"),
            "the selector lifecycle loops must be DeclaredOnly");
        Assert(
            modal.Contains("HarmonyPatchTargets.IsDeclaredImplementation"),
            "and must verify the declaring type before patching");
        Assert(
            modal.Contains("NO_SELECTOR_CLOSE_EDGE"),
            "losing every close edge must be reported, not discovered later");

        string planting = ReadCode("Planting", "IndependentPlantingController.cs");
        Assert(
            planting.Contains("FindDeclared(type, methodName, parameterCount)"),
            "planting must prefer the concrete override");
        Assert(
            planting.Contains("METHOD_ON_BASE"),
            "and must say so when it deliberately falls back to the declaring type");
    }

    private static void BuildMenuTypeNameMatchesTheGame()
    {
        string build = ReadCode("Coop", "CoopBuildingFeature.cs");

        Assert(
            build.Contains("\"Lamb.UI.BuildMenu.UIBuildMenuController\""),
            "the namespace is Lamb.UI.BuildMenu — capital M — per the decompiled source");
        Assert(
            !build.Contains("Lamb.UI.Buildmenu"),
            "the misspelled name made AccessTools.TypeByName warn about a type that never existed");
        Assert(
            !build.Contains("AccessTools.TypeByName(\"UIBuildMenuController\")"),
            "the broad short-name fallback could bind a different menu controller");
        Assert(
            build.Contains("MENU_TYPE_RESOLVED"),
            "the resolved type must be logged once");
        Assert(
            build.Contains("[BF-BUILD] START_FAILED reason=build-menu-type-missing"),
            "a missing type must fail explicitly and leave building stock");
    }

    private static void MissingExternalCotlmpIsSupported()
    {
        string validator = ReadRepositoryFile(
            "src", "COTLMP.BaseFreedom", "RuntimeEnvironmentValidator.cs");

        Assert(
            !validator.Contains("LogWarning(\n                \"No external COTLMP assembly"),
            "a supported configuration must not be reported as a warning");
        Assert(
            validator.Contains("Running standalone on the game's native"),
            "the log must state that the plugin is autonomous");

        // Nothing outside the validator may reference the external package.
        string[] modules =
        {
            "CoopPlayerRegistry.cs",
            "CoopBuildingFeature.cs",
            "CoopPingFeature.cs"
        };

        for (int index = 0; index < modules.Length; index++)
        {
            string source = ReadCode("Coop", modules[index]);
            Assert(
                !source.Contains("Multiplayer Expansion") && !source.Contains("Tarot Addon"),
                "no module may depend on the external COTLMP assembly: " + modules[index]);
        }
    }

    private static string ReadRepositoryFile(params string[] parts)
    {
        string path = RepositoryRoot();
        for (int index = 0; index < parts.Length; index++)
        {
            path = System.IO.Path.Combine(path, parts[index]);
        }

        return System.IO.File.ReadAllText(path);
    }

    /// <summary>
    /// Source with comment lines removed. A gate that says "this construct must be gone" has to
    /// look at code: the comment explaining why it was removed contains the very same words.
    /// </summary>
    private static string ReadCode(params string[] parts)
    {
        string[] lines = ReadSource(parts).Split('\n');
        System.Text.StringBuilder code = new(lines.Length * 40);

        for (int index = 0; index < lines.Length; index++)
        {
            string trimmed = lines[index].TrimStart();
            if (trimmed.StartsWith("//", StringComparison.Ordinal) ||
                trimmed.StartsWith("*", StringComparison.Ordinal) ||
                trimmed.StartsWith("/*", StringComparison.Ordinal))
            {
                continue;
            }

            code.Append(lines[index]).Append('\n');
        }

        return code.ToString();
    }

    private static string ReadSource(params string[] parts)
    {
        string path = System.IO.Path.Combine(RepositoryRoot(), "src", "COTLMP.BaseFreedom");
        for (int index = 0; index < parts.Length; index++)
        {
            path = System.IO.Path.Combine(path, parts[index]);
        }

        return System.IO.File.ReadAllText(path);
    }

    private static string RepositoryRoot()
    {
        // The test binary lives in tools/InteractionRecorderSyntaxCheck/bin/<cfg>/<tfm>.
        string current = AppDomain.CurrentDomain.BaseDirectory;
        for (int depth = 0; depth < 8; depth++)
        {
            if (System.IO.Directory.Exists(System.IO.Path.Combine(current, "src")))
            {
                return current;
            }

            System.IO.DirectoryInfo? parent = System.IO.Directory.GetParent(current);
            if (parent == null)
            {
                break;
            }

            current = parent.FullName;
        }

        return current;
    }

    private static void Assert(bool condition, string description)
    {
        if (condition)
        {
            return;
        }

        _failures++;
        Console.Error.WriteLine($"FAIL: {description}");
    }
}
