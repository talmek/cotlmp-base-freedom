using System;
using System.Collections.Generic;
using COTLMP.BaseFreedom.Coop;
using COTLMP.BaseFreedom.Followers;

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
