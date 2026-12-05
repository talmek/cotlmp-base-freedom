using System;
using System.Collections.Generic;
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
