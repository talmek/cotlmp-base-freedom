using System;
using System.Collections.Generic;
using System.Globalization;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Conservative repair of Base Freedom's own invalid state.
///
/// This only ever touches state the mod itself owns. It never finishes a quest, tutorial, ritual,
/// level-up, story conversation, special event or in-flight transition, and it never writes to a
/// save. A slow interaction or a long stock animation is not a stuck state, so every condition must
/// hold continuously for RecoveryInvalidStateTimeoutSeconds before anything is released.
///
/// Detection runs on an interval, not per frame, and allocates nothing: candidate ids go into a
/// preallocated buffer and the observation table is keyed by a small enum.
/// </summary>
internal sealed class BaseFreedomRecoveryController : ICoopFeature
{

    private readonly BaseFreedomRuntimeContext _context;
    private readonly Dictionary<RecoveryCondition, float> _firstObservedAt = new();
    private readonly List<RecoveryCondition> _clearedBuffer = new(8);
    private readonly List<FollowerLocalSession> _sessionBuffer = new(4);

    private float _nextCheckAt;
    private int _appliedCount;
    private bool _started;

    internal BaseFreedomRecoveryController(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-RECOVERY";

    public bool IsEnabledByConfig =>
        _context.Config.AutomaticRecoveryEnabled.Value ||
        _context.Config.EmergencyRecoveryHotkeyEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        _started = true;

        _context.Log.LogInfo(
            "[BF-RECOVERY] STARTED automatic=" +
            Text.Bool(_context.Config.AutomaticRecoveryEnabled.Value) +
            " hotkey=" + (_context.Config.EmergencyRecoveryHotkeyEnabled.Value ? _context.Config.EmergencyRecoveryKey.Value.ToString(CultureInfo.InvariantCulture) : "off") +
            " interval=" + Format(_context.Config.RecoveryCheckIntervalSeconds.Value) +
            "s timeout=" + Format(_context.Config.RecoveryInvalidStateTimeoutSeconds.Value) +
            "s scope=base-freedom-state-only");
    }

    public void Dispose()
    {
        _firstObservedAt.Clear();
        _clearedBuffer.Clear();
        _sessionBuffer.Clear();
        _started = false;
    }

    public void ReleaseForSceneTransition()
    {
        // A scene change invalidates every pending observation: the objects they referred to are
        // gone, and the transition boundary already performed its own cleanup.
        _firstObservedAt.Clear();
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        if (_context.Config.EmergencyRecoveryHotkeyEnabled.Value &&
            LegacyKeyInput.GetKeyDown(_context.Config.EmergencyRecoveryKey.Value))
        {
            RunManualRecovery();
        }

        if (!_context.Config.AutomaticRecoveryEnabled.Value)
        {
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextCheckAt)
        {
            return;
        }

        _nextCheckAt = now + Math.Max(0.25f, _context.Config.RecoveryCheckIntervalSeconds.Value);
        Evaluate(now);
    }

    /// <summary>
    /// Observes each condition. A condition that is currently true is timestamped on first sight
    /// and only acted on once it has held for the configured timeout; a condition that clears is
    /// forgotten, which is what prevents a slow but healthy interaction from being "recovered".
    /// </summary>
    private void Evaluate(float now)
    {
        float timeout = Math.Max(0.5f, _context.Config.RecoveryInvalidStateTimeoutSeconds.Value);

        Observe(RecoveryCondition.StaleFollowerSession, HasStaleFollowerSession(), now);
        Observe(RecoveryCondition.DestroyedSessionParticipant, HasDestroyedSessionParticipant(), now);
        Observe(RecoveryCondition.NavigatorOwnerInvalid, HasInvalidNavigatorSelectable(), now);

        // The expansion modules own their own state, so recovery asks them rather than reaching
        // into their collections.
        Observe(
            RecoveryCondition.OrphanedBuilderSession,
            _context.TryGetFeature(out CoopBuildingFeature? building) &&
                building!.ValidateRuntimeState() > 0,
            now);

        Observe(
            RecoveryCondition.OrphanedRoutineExecution,
            _context.TryGetFeature(out CoopBaseWorkFeature? work) &&
                work!.ValidateRuntimeState() > 0,
            now);

        Observe(
            RecoveryCondition.OrphanedOwnershipBadge,
            _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators) &&
                indicators!.ValidateRuntimeState() > 0,
            now);

        Observe(
            RecoveryCondition.ExpiredGlobalSurfaceOwner,
            _context.GlobalSurfaces.CountInvalid() > 0,
            now);

        _clearedBuffer.Clear();
        foreach (KeyValuePair<RecoveryCondition, float> pair in _firstObservedAt)
        {
            if (now - pair.Value >= timeout)
            {
                _clearedBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _clearedBuffer.Count; index++)
        {
            Apply(_clearedBuffer[index], now);
        }

        _clearedBuffer.Clear();
    }

    private void Observe(RecoveryCondition condition, bool present, float now)
    {
        if (!present)
        {
            _firstObservedAt.Remove(condition);
            return;
        }

        if (!_firstObservedAt.ContainsKey(condition))
        {
            _firstObservedAt[condition] = now;

            OperationalLog.Detail(
                _context.Log,
                "[BF-RECOVERY] DETECTED condition=" + condition + " awaiting=timeout");
        }
    }

    /// <summary>
    /// A session whose scene generation already expired. The transition boundary normally removes
    /// these; this is the safety net for a transition path that never reached it.
    /// </summary>
    private bool HasStaleFollowerSession()
    {
        IndependentFollowerInteractionController? interactions =
            IndependentFollowerInteractionController.Active;
        if (interactions == null)
        {
            return false;
        }

        foreach (FollowerLocalSession session in interactions.Sessions)
        {
            if (!FollowerSceneGeneration.IsCurrent(session.Generation))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>A session whose owner or follower object no longer exists.</summary>
    private bool HasDestroyedSessionParticipant()
    {
        IndependentFollowerInteractionController? interactions =
            IndependentFollowerInteractionController.Active;
        if (interactions == null)
        {
            return false;
        }

        foreach (FollowerLocalSession session in interactions.Sessions)
        {
            if (session.Ended)
            {
                continue;
            }

            if (!UnityLiveness.IsAlive(session.Owner) ||
                !UnityLiveness.IsAlive(session.Follower) ||
                !UnityLiveness.IsAlive(session.Interaction))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The navigator still points at a selectable that was destroyed or hidden. Left in place it
    /// makes the next stock NavigateToNew dereference a dead object inside an info card.
    /// </summary>
    private bool HasInvalidNavigatorSelectable()
    {
        return NavigatorOwnershipCoordinator.IsBound &&
            NavigatorOwnershipCoordinator.HasInvalidSelectable();
    }

    private void Apply(RecoveryCondition condition, float now)
    {
        _firstObservedAt.Remove(condition);

        // Layered: references first, then ownership, then sessions, then reservations. UI is never
        // closed here, because this controller cannot prove a menu belongs to the invalid state.
        int released = 0;
        string detail = string.Empty;

        switch (condition)
        {
            case RecoveryCondition.StaleFollowerSession:
            case RecoveryCondition.DestroyedSessionParticipant:
            {
                // Delegates to the owner of the state. Setting session.Ended from here would make
                // EndSession a no-op on its first line and leave the session registered forever.
                IndependentFollowerInteractionController? interactions =
                    IndependentFollowerInteractionController.Active;

                if (interactions != null)
                {
                    released = interactions.ReleaseInvalidSessions("recovery", out string sessionDetail);
                    detail = released > 0 ? sessionDetail : "sessions=0";
                }
                else
                {
                    detail = "sessions=0";
                }

                break;
            }

            case RecoveryCondition.NavigatorOwnerInvalid:
                released = NavigatorOwnershipCoordinator.DropInvalidSelectable("recovery") ? 1 : 0;
                detail = "selectable=" + Text.Bool(released > 0);
                break;

            case RecoveryCondition.OrphanedBuilderSession:
                released = _context.TryGetFeature(out CoopBuildingFeature? building)
                    ? building!.ReleaseInvalidState()
                    : 0;
                detail = "builderSessions=" + released.ToString(CultureInfo.InvariantCulture);
                break;

            case RecoveryCondition.OrphanedRoutineExecution:
                released = _context.TryGetFeature(out CoopBaseWorkFeature? work)
                    ? work!.ReleaseInvalidState()
                    : 0;
                detail = "executions=" + released.ToString(CultureInfo.InvariantCulture);
                break;

            case RecoveryCondition.OrphanedOwnershipBadge:
                released = _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators)
                    ? indicators!.ReleaseInvalidState()
                    : 0;
                detail = "badges=" + released.ToString(CultureInfo.InvariantCulture);
                break;

            case RecoveryCondition.ExpiredGlobalSurfaceOwner:
                released = _context.GlobalSurfaces.Tick();
                detail = "surfaces=" + released.ToString(CultureInfo.InvariantCulture);
                break;

            default:
                return;
        }

        released += _context.Reservations.ReleaseAllForScene("recovery");

        if (released == 0)
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-RECOVERY] SKIPPED condition=" + condition + " reason=nothing-left-to-release");
            return;
        }

        _appliedCount++;
        _context.Log.LogInfo(
            "[BF-RECOVERY] APPLIED condition=" + condition +
            " " + detail +
            " totalApplied=" + _appliedCount.ToString(CultureInfo.InvariantCulture) +
            " generation=" + FollowerSceneGeneration.Current.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Manual emergency release. Clears only Base Freedom state: reservations, invalid sessions and
    /// an unusable navigator selectable. It does not cancel quests, does not touch the save and
    /// does not teleport anyone.
    /// </summary>
    private void RunManualRecovery()
    {
        string sessionDetail = string.Empty;
        int sessions = IndependentFollowerInteractionController.Active
            ?.ReleaseInvalidSessions("manual-recovery", out sessionDetail) ?? 0;
        // Every module releases its own state; this controller only coordinates. Modules run first
        // so that the blanket surface and reservation release below has nothing left to strip out
        // from under a record that still believes it is running.
        int builderSessions = _context.TryGetFeature(out CoopBuildingFeature? building)
            ? building!.ForceReleaseForManualRecovery()
            : 0;
        int executions = _context.TryGetFeature(out CoopBaseWorkFeature? work)
            ? work!.ForceReleaseForManualRecovery()
            : 0;
        int badges = _context.TryGetFeature(out CoopOwnershipIndicatorFeature? indicators)
            ? indicators!.ReleaseInvalidState()
            : 0;
        int surfaces = _context.GlobalSurfaces.ReleaseAll("manual-recovery");
        int reservations = _context.Reservations.ReleaseAll("manual-recovery");
        bool selectable = NavigatorOwnershipCoordinator.DropInvalidSelectable("manual-recovery");

        _firstObservedAt.Clear();

        _context.Log.LogInfo(
            "[BF-RECOVERY] APPLIED condition=Manual" +
            " sessions=" + sessions.ToString(CultureInfo.InvariantCulture) +
            " builderSessions=" + builderSessions.ToString(CultureInfo.InvariantCulture) +
            " executions=" + executions.ToString(CultureInfo.InvariantCulture) +
            " badges=" + badges.ToString(CultureInfo.InvariantCulture) +
            " surfaces=" + surfaces.ToString(CultureInfo.InvariantCulture) +
            " reservations=" + reservations.ToString(CultureInfo.InvariantCulture) +
            " selectable=" + Text.Bool(selectable) +
            " scope=base-freedom-state-only save=untouched");
    }

    private static string Format(float value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private enum RecoveryCondition
    {
        StaleFollowerSession,
        DestroyedSessionParticipant,
        NavigatorOwnerInvalid,
        OrphanedBuilderSession,
        OrphanedRoutineExecution,
        OrphanedOwnershipBadge,
        ExpiredGlobalSurfaceOwner
    }
}
