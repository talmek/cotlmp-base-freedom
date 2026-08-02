using System;
using System.Globalization;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;
using UnityCamera = UnityEngine.Camera;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Cooperative navigation aids layered on top of the shared camera.
///
/// This deliberately does not touch <see cref="Camera.BaseCameraZoomController"/>'s zoom maths.
/// It only observes where the two players are relative to the visible area and reports it, so a
/// regression here cannot change framing.
///
/// Soft leash and recovery teleport are both gated off by default and are additionally blocked
/// whenever the game is in a state the mod must not interfere with: a scene transition in flight,
/// a global modal owner pinned, or the players not being in the same scene.
/// </summary>
internal sealed class SmartCameraAssistFeature : ICoopFeature
{
    private const float EvaluationIntervalSeconds = 0.1f;
    private const float OffscreenMarginNormalized = 0.04f;
    private const float ReportCooldownSeconds = 3.0f;

    private readonly BaseFreedomRuntimeContext _context;

    private bool _started;
    private float _nextEvaluationAt;
    private float _nextReportAt;
    private float _invalidDistanceSince;
    private bool _player1Offscreen;
    private bool _player2Offscreen;

    internal SmartCameraAssistFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-CAMERA";

    public bool IsEnabledByConfig => _context.Config.EnhancedCameraEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        if (!_context.Players.IsBound)
        {
            _context.Log.LogWarning(
                "[BF-CAMERA] START_FAILED reason=player-registry-unavailable " +
                "behavior=stock-shared-camera");
            return;
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-CAMERA] ASSIST_STARTED offscreenIndicators=" +
            Text.Bool(_context.Config.OffscreenIndicatorsEnabled.Value) +
            " softLeash=" + Text.Bool(_context.Config.SoftLeashEnabled.Value) +
            " recoveryTeleport=" + Text.Bool(_context.Config.RecoveryTeleportEnabled.Value) +
            " zoomMath=untouched");
    }

    public void Dispose()
    {
        _started = false;
        _player1Offscreen = false;
        _player2Offscreen = false;
        _invalidDistanceSince = 0.0f;
    }

    public void ReleaseForSceneTransition()
    {
        _player1Offscreen = false;
        _player2Offscreen = false;
        _invalidDistanceSince = 0.0f;
        _nextEvaluationAt = 0.0f;
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextEvaluationAt)
        {
            return;
        }

        _nextEvaluationAt = now + EvaluationIntervalSeconds;

        if (IsBlockedState())
        {
            _invalidDistanceSince = 0.0f;
            return;
        }

        UnityCamera? camera = UnityCamera.main;
        if (camera == null || !_context.Players.HasBothPlayers)
        {
            _invalidDistanceSince = 0.0f;
            return;
        }

        bool player1Offscreen = IsOffscreen(camera, CoopPlayerSlot.Player1);
        bool player2Offscreen = IsOffscreen(camera, CoopPlayerSlot.Player2);

        if (_context.Config.OffscreenIndicatorsEnabled.Value)
        {
            ReportOffscreenEdges(player1Offscreen, player2Offscreen, now);
        }

        _player1Offscreen = player1Offscreen;
        _player2Offscreen = player2Offscreen;

        bool anyOffscreen = player1Offscreen || player2Offscreen;
        if (!anyOffscreen)
        {
            _invalidDistanceSince = 0.0f;
            return;
        }

        if (_invalidDistanceSince <= 0.0f)
        {
            _invalidDistanceSince = now;
        }

        // Soft leash and recovery teleport are intentionally observation-only in this build; the
        // detection and the gating are in place, and the corrective action is documented as not yet
        // implemented rather than half-implemented.
        if (_context.Config.SoftLeashEnabled.Value || _context.Config.RecoveryTeleportEnabled.Value)
        {
            ReportUnimplementedCorrection(now);
        }
    }

    /// <summary>
    /// States in which the feature must not act at all: a transition in flight, a global modal
    /// owner pinned, or the two players not sharing a scene during a load.
    /// </summary>
    private bool IsBlockedState()
    {
        return FollowerSceneTransitionController.InteractionsBlocked ||
            NavigatorOwnershipCoordinator.HasPinnedOwner ||
            !_context.Players.AreInSameScene();
    }

    private bool IsOffscreen(UnityCamera camera, CoopPlayerSlot slot)
    {
        if (!_context.Players.TryGetPosition(slot, out Vector3 position))
        {
            return false;
        }

        Vector3 viewport = camera.WorldToViewportPoint(position);
        if (viewport.z <= 0.0f)
        {
            return true;
        }

        return viewport.x < OffscreenMarginNormalized ||
            viewport.x > 1.0f - OffscreenMarginNormalized ||
            viewport.y < OffscreenMarginNormalized ||
            viewport.y > 1.0f - OffscreenMarginNormalized;
    }

    /// <summary>
    /// Logs only on an edge, and at most once per cooldown, so a player who parks off-screen does
    /// not produce a log line every evaluation.
    /// </summary>
    private void ReportOffscreenEdges(bool player1Offscreen, bool player2Offscreen, float now)
    {
        if (player1Offscreen == _player1Offscreen && player2Offscreen == _player2Offscreen)
        {
            return;
        }

        if (now < _nextReportAt)
        {
            return;
        }

        _nextReportAt = now + ReportCooldownSeconds;

        _context.Log.LogInfo(
            "[BF-CAMERA] OFFSCREEN p1=" + Text.Bool(player1Offscreen) +
            " p2=" + Text.Bool(player2Offscreen));
    }

    private void ReportUnimplementedCorrection(float now)
    {
        float held = now - _invalidDistanceSince;
        if (held < 5.0f)
        {
            return;
        }

        OperationalLog.Throttled(
            _context.Log,
            "camera-correction-unimplemented",
            "[BF-CAMERA] CORRECTION_SKIPPED reason=not-implemented " +
            "heldSeconds=" + held.ToString("0.#", CultureInfo.InvariantCulture) +
            " behavior=observation-only");
    }
}
