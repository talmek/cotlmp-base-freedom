using System;
using System.Globalization;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;
using UnityEngine.UI;
using UnityCamera = UnityEngine.Camera;
using UiText = UnityEngine.UI.Text;
using BfText = COTLMP.BaseFreedom.Followers.Text;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Cooperative navigation aids layered on top of the shared camera.
///
/// The dynamic zoom maths in <see cref="Camera.BaseCameraZoomController"/> is deliberately not
/// touched, so a regression here cannot change framing. What this adds is: an on-screen edge arrow
/// pointing at an off-screen partner, a gradual soft leash that slows a player who keeps walking
/// away, and a last-resort reposition when a player has been unreachable for a configured time.
///
/// Every corrective action is gated on the game being in a state the mod may act in: no scene
/// transition in flight, no global modal owner pinned, both players alive in the same scene, and
/// neither of them in a stock state that owns their movement.
/// </summary>
internal sealed class SmartCameraAssistFeature : ICoopFeature
{
    private const float EvaluationIntervalSeconds = 0.05f;
    private const float OffscreenMarginNormalized = 0.04f;
    private const float EdgeMarginPixels = 60.0f;
    private const float ArrowPixelSize = 40.0f;
    private const float LabelPixelSize = 20.0f;
    private const float ReportCooldownSeconds = 3.0f;

    /// <summary>Separation at which the leash starts to apply, as a fraction of the configured cap.</summary>
    private const float LeashStartFraction = 0.80f;

    /// <summary>Strongest damping the leash may apply to outward movement.</summary>
    private const float LeashMaximumDamping = 0.55f;

    private readonly BaseFreedomRuntimeContext _context;

    private Canvas? _canvas;
    private RectTransform? _canvasRect;
    private EdgeIndicator _player1Indicator;
    private EdgeIndicator _player2Indicator;

    private bool _started;
    private float _nextEvaluationAt;
    private float _nextReportAt;
    private float _unreachableSince;
    private float _lastEvaluationAt;
    private bool _player1Offscreen;
    private bool _player2Offscreen;
    private int _leashApplications;
    private int _teleports;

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

        if (_context.Config.OffscreenIndicatorsEnabled.Value && !EnsureCanvas())
        {
            // The indicator is optional; losing it must not disable the leash and the recovery.
            _context.Log.LogWarning(
                "[BF-CAMERA] INDICATOR_UNAVAILABLE reason=overlay-canvas-failed " +
                "behavior=leash-and-recovery-only");
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-CAMERA] ASSIST_STARTED offscreenIndicators=" +
            BfText.Bool(_context.Config.OffscreenIndicatorsEnabled.Value) +
            " softLeash=" + BfText.Bool(_context.Config.SoftLeashEnabled.Value) +
            " recoveryTeleport=" + BfText.Bool(_context.Config.RecoveryTeleportEnabled.Value) +
            " maxDistance=" + Format(_context.Config.CameraMaximumDistance.Value) +
            " zoomMath=untouched");
    }

    public void Dispose()
    {
        DestroyIndicator(ref _player1Indicator);
        DestroyIndicator(ref _player2Indicator);

        if (_canvas != null)
        {
            try
            {
                UnityEngine.Object.Destroy(_canvas.gameObject);
            }
            catch
            {
            }

            _canvas = null;
            _canvasRect = null;
        }

        _started = false;

        if (_leashApplications > 0 || _teleports > 0)
        {
            _context.Log.LogInfo(
                "[BF-CAMERA] ASSIST_STOPPED leashApplications=" +
                _leashApplications.ToString(CultureInfo.InvariantCulture) +
                " teleports=" + _teleports.ToString(CultureInfo.InvariantCulture));
        }
    }

    public void ReleaseForSceneTransition()
    {
        HideIndicator(ref _player1Indicator);
        HideIndicator(ref _player2Indicator);

        // The player objects are replaced across a scene change, so the physics cache must go too.
        CoopPlayerContracts.ResetCaches();
        _player1Offscreen = false;
        _player2Offscreen = false;
        _unreachableSince = 0.0f;
        _nextEvaluationAt = 0.0f;
        _lastEvaluationAt = 0.0f;
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        if (CoopPlayerContracts.PendingMaskNotice != null)
        {
            _context.Log.LogInfo(
                "[BF-CAMERA] TELEPORT_LAYERS " + CoopPlayerContracts.DrainMaskNotice() +
                " behavior=refuse-teleport-when-unresolved");
        }

        float now = Time.unscaledTime;
        if (now < _nextEvaluationAt)
        {
            return;
        }

        float elapsed = _lastEvaluationAt > 0.0f
            ? Mathf.Clamp(now - _lastEvaluationAt, 0.001f, 0.25f)
            : EvaluationIntervalSeconds;

        _lastEvaluationAt = now;
        _nextEvaluationAt = now + EvaluationIntervalSeconds;

        if (IsBlockedState())
        {
            _unreachableSince = 0.0f;
            HideIndicator(ref _player1Indicator);
            HideIndicator(ref _player2Indicator);
            return;
        }

        UnityCamera? camera = UnityCamera.main;
        if (camera == null || !_context.Players.HasBothPlayers)
        {
            _unreachableSince = 0.0f;
            HideIndicator(ref _player1Indicator);
            HideIndicator(ref _player2Indicator);
            return;
        }

        bool player1Offscreen = IsOffscreen(camera, CoopPlayerSlot.Player1);
        bool player2Offscreen = IsOffscreen(camera, CoopPlayerSlot.Player2);

        if (_context.Config.OffscreenIndicatorsEnabled.Value)
        {
            // Each arrow points at the player who left the view, drawn on the screen edge.
            UpdateIndicator(ref _player1Indicator, CoopPlayerSlot.Player1, camera, player1Offscreen);
            UpdateIndicator(ref _player2Indicator, CoopPlayerSlot.Player2, camera, player2Offscreen);
        }

        ReportOffscreenEdges(player1Offscreen, player2Offscreen, now);
        _player1Offscreen = player1Offscreen;
        _player2Offscreen = player2Offscreen;

        if (!_context.Players.TryGetPosition(CoopPlayerSlot.Player1, out Vector3 first) ||
            !_context.Players.TryGetPosition(CoopPlayerSlot.Player2, out Vector3 second))
        {
            _unreachableSince = 0.0f;
            return;
        }

        float separation = Vector3.Distance(first, second);
        float cap = Mathf.Max(1.0f, _context.Config.CameraMaximumDistance.Value);

        if (_context.Config.SoftLeashEnabled.Value)
        {
            ApplySoftLeash(first, second, separation, cap, elapsed);
        }

        bool unreachable = separation > cap || player1Offscreen || player2Offscreen;
        if (!unreachable)
        {
            _unreachableSince = 0.0f;
            return;
        }

        if (_unreachableSince <= 0.0f)
        {
            _unreachableSince = now;
        }

        if (_context.Config.RecoveryTeleportEnabled.Value &&
            now - _unreachableSince >= Mathf.Max(2.0f, _context.Config.RecoveryTeleportTimeoutSeconds.Value))
        {
            TryRecoveryTeleport(first, second, separation, now);
        }
    }

    /// <summary>
    /// States in which this feature must not act: a transition in flight, a global modal owner
    /// pinned, or the two players not sharing a scene.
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
    /// Gradually damps outward movement once the pair passes most of the configured cap. This
    /// scales the player's own velocity through the stock movement contract rather than teleporting
    /// or hard-clamping the position, so it reads as resistance instead of a wall.
    /// </summary>
    private void ApplySoftLeash(
        Vector3 first,
        Vector3 second,
        float separation,
        float cap,
        float elapsed)
    {
        float leashStart = cap * LeashStartFraction;
        if (separation <= leashStart)
        {
            return;
        }

        // 0 at the start of the leash band, 1 at the cap.
        float intensity = Mathf.Clamp((separation - leashStart) / Mathf.Max(0.01f, cap - leashStart), 0.0f, 1.0f);
        float damping = 1.0f - (intensity * LeashMaximumDamping);

        Vector3 midpoint = (first + second) * 0.5f;

        bool applied = ApplyLeashTo(CoopPlayerSlot.Player1, first, midpoint, damping) |
            ApplyLeashTo(CoopPlayerSlot.Player2, second, midpoint, damping);

        if (applied)
        {
            _leashApplications++;
            OperationalLog.Throttled(
                _context.Log,
                "camera-leash",
                "[BF-CAMERA] SOFT_LEASH separation=" + Format(separation) +
                " cap=" + Format(cap) +
                " damping=" + Format(damping));
        }
    }

    private bool ApplyLeashTo(
        CoopPlayerSlot slot,
        Vector3 position,
        Vector3 midpoint,
        float damping)
    {
        object? player = _context.Players.GetPlayer(slot);
        if (player == null || !CoopPlayerContracts.IsInFreeMovementState(player))
        {
            // A player inside a stock state that owns their movement is never touched.
            return false;
        }

        Vector3 outward = position - midpoint;
        if (outward.sqrMagnitude < 0.0001f)
        {
            return false;
        }

        return CoopPlayerContracts.TryDampOutwardVelocity(player, outward.normalized, damping);
    }

    /// <summary>
    /// Last resort. Reposition the stranded player next to their partner, but only onto a spot the
    /// partner themselves is standing near, validated for ground and clearance.
    /// </summary>
    private void TryRecoveryTeleport(Vector3 first, Vector3 second, float separation, float now)
    {
        // Whoever is further from the camera focus is the one that gets moved.
        UnityCamera? camera = UnityCamera.main;
        if (camera == null)
        {
            return;
        }

        bool moveSecond = IsOffscreen(camera, CoopPlayerSlot.Player2);
        bool moveFirst = IsOffscreen(camera, CoopPlayerSlot.Player1);

        CoopPlayerSlot movedSlot;
        Vector3 anchor;

        if (moveSecond && !moveFirst)
        {
            movedSlot = CoopPlayerSlot.Player2;
            anchor = first;
        }
        else if (moveFirst && !moveSecond)
        {
            movedSlot = CoopPlayerSlot.Player1;
            anchor = second;
        }
        else
        {
            // Both offscreen or both on: no unambiguous stranded player, so do nothing.
            return;
        }

        object? moved = _context.Players.GetPlayer(movedSlot);
        if (moved == null || !CoopPlayerContracts.IsInFreeMovementState(moved))
        {
            return;
        }

        if (!CoopPlayerContracts.HasTeleportContracts)
        {
            OperationalLog.Throttled(
                _context.Log,
                "camera-teleport-nocontract",
                "[BF-CAMERA] RECOVERY_TELEPORT_SKIPPED reason=layer-contracts-unresolved");
            return;
        }

        if (!CoopPlayerContracts.TryFindSafeSpotNear(anchor, out Vector3 destination))
        {
            OperationalLog.Throttled(
                _context.Log,
                "camera-teleport-nospot",
                "[BF-CAMERA] RECOVERY_TELEPORT_SKIPPED reason=no-validated-destination");
            return;
        }

        if (!CoopPlayerContracts.TryReposition(moved, destination))
        {
            OperationalLog.Throttled(
                _context.Log,
                "camera-teleport-failed",
                "[BF-CAMERA] RECOVERY_TELEPORT_SKIPPED reason=reposition-contract-unavailable");
            return;
        }

        _teleports++;
        _unreachableSince = 0.0f;

        _context.Log.LogInfo(
            "[BF-CAMERA] RECOVERY_TELEPORT owner=" + CoopPlayerRegistry.DescribeSlot(movedSlot) +
            " separation=" + Format(separation) +
            " destination=" + Format(destination.x) + "," + Format(destination.z) +
            " validated=ground+clearance reason=unreachable-timeout");
    }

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
            "[BF-CAMERA] OFFSCREEN p1=" + BfText.Bool(player1Offscreen) +
            " p2=" + BfText.Bool(player2Offscreen));
    }

    private bool EnsureCanvas()
    {
        if (_canvas != null)
        {
            return true;
        }

        try
        {
            GameObject root = new("BF_CoopCameraCanvas");
            UnityEngine.Object.DontDestroyOnLoad(root);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Just under the ping markers so a ping is never hidden by a direction arrow.
            canvas.sortingOrder = 490;

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            _canvas = canvas;
            _canvasRect = root.transform as RectTransform;
            return _canvasRect != null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Positions the edge arrow for one player. The indicator objects are built once and reused;
    /// nothing is created per frame.
    /// </summary>
    private void UpdateIndicator(
        ref EdgeIndicator indicator,
        CoopPlayerSlot slot,
        UnityCamera camera,
        bool offscreen)
    {
        if (!offscreen)
        {
            HideIndicator(ref indicator);
            return;
        }

        if (!EnsureIndicator(ref indicator, slot) ||
            !_context.Players.TryGetPosition(slot, out Vector3 position))
        {
            return;
        }

        Vector3 screenPoint = camera.WorldToScreenPoint(position);
        if (screenPoint.z <= 0.0f)
        {
            screenPoint.x = Screen.width - screenPoint.x;
            screenPoint.y = Screen.height - screenPoint.y;
        }

        float clampedX = Mathf.Clamp(screenPoint.x, EdgeMarginPixels, Screen.width - EdgeMarginPixels);
        float clampedY = Mathf.Clamp(screenPoint.y, EdgeMarginPixels, Screen.height - EdgeMarginPixels);

        if (indicator.Rect != null)
        {
            indicator.Rect.position = new Vector3(clampedX, clampedY, 0.0f);
        }

        if (indicator.ArrowRect != null)
        {
            float angle = Mathf.Atan2(screenPoint.y - clampedY, screenPoint.x - clampedX) * Mathf.Rad2Deg - 90.0f;
            indicator.ArrowRect.localRotation = Quaternion.Euler(0.0f, 0.0f, angle);
        }

        if (indicator.DistanceLabel != null &&
            _context.Players.TryGetPosition(
                slot == CoopPlayerSlot.Player1 ? CoopPlayerSlot.Player2 : CoopPlayerSlot.Player1,
                out Vector3 other))
        {
            indicator.DistanceLabel.text = CoopPlayerRegistry.DescribeSlot(slot) + " " +
                Mathf.RoundToInt(Vector3.Distance(position, other)).ToString(CultureInfo.InvariantCulture) + "m";
        }

        if (indicator.Root != null && !indicator.Root.activeSelf)
        {
            indicator.Root.SetActive(true);
        }
    }

    private bool EnsureIndicator(ref EdgeIndicator indicator, CoopPlayerSlot slot)
    {
        if (indicator.Root != null)
        {
            return true;
        }

        if (_canvasRect == null)
        {
            return false;
        }

        try
        {
            Color color = CoopMarkerVisual.ColorFor(slot);

            GameObject root = new("BF_CoopEdge_" + CoopPlayerRegistry.DescribeSlot(slot));
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.SetParent(_canvasRect, worldPositionStays: false);
            rootRect.sizeDelta = new Vector2(ArrowPixelSize, ArrowPixelSize);

            GameObject arrowObject = new("Arrow");
            RectTransform arrowRect = arrowObject.AddComponent<RectTransform>();
            arrowRect.SetParent(rootRect, worldPositionStays: false);
            arrowRect.sizeDelta = new Vector2(ArrowPixelSize, ArrowPixelSize);

            Image arrow = arrowObject.AddComponent<Image>();
            arrow.sprite = CoopMarkerVisual.Arrow;
            arrow.color = color;
            arrow.raycastTarget = false;

            GameObject labelObject = new("Distance");
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.SetParent(rootRect, worldPositionStays: false);
            labelRect.sizeDelta = new Vector2(ArrowPixelSize * 4.0f, LabelPixelSize * 1.6f);
            labelRect.anchoredPosition = new Vector2(0.0f, -ArrowPixelSize * 0.8f);

            UiText label = labelObject.AddComponent<UiText>();
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.fontSize = (int)LabelPixelSize;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;

            try
            {
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            catch
            {
            }

            root.SetActive(false);
            indicator = new EdgeIndicator(root, rootRect, arrowRect, label);
            return true;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-CAMERA] INDICATOR_FAILED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " error=" + BfText.Sanitize(BfText.Unwrap(exception).Message));
            return false;
        }
    }

    private static void HideIndicator(ref EdgeIndicator indicator)
    {
        if (indicator.Root != null && indicator.Root.activeSelf)
        {
            indicator.Root.SetActive(false);
        }
    }

    private static void DestroyIndicator(ref EdgeIndicator indicator)
    {
        if (indicator.Root == null)
        {
            return;
        }

        try
        {
            UnityEngine.Object.Destroy(indicator.Root);
        }
        catch
        {
        }

        indicator = default;
    }

    private static string Format(float value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private struct EdgeIndicator
    {
        internal EdgeIndicator(
            GameObject root,
            RectTransform rect,
            RectTransform arrowRect,
            UiText distanceLabel)
        {
            Root = root;
            Rect = rect;
            ArrowRect = arrowRect;
            DistanceLabel = distanceLabel;
        }

        internal GameObject? Root { get; }
        internal RectTransform? Rect { get; }
        internal RectTransform? ArrowRect { get; }
        internal UiText? DistanceLabel { get; }
    }
}
