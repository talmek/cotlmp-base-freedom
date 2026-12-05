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
/// Temporary world markers each player can place for the other.
///
/// Exactly one marker per player is alive at a time, so a new ping reuses that player's existing
/// objects. The pool is therefore two markers for the whole session: nothing is instantiated per
/// ping, per frame or per scene, and the shared sprites are generated once by
/// <see cref="CoopMarkerVisual"/>.
///
/// The marker is a screen-space overlay driven from the world position, which keeps it readable at
/// any camera zoom and gives the offscreen edge indicator for free. Raycasting is disabled so a
/// ping can never intercept an interaction, and nothing is written to the save.
/// </summary>
internal sealed class CoopPingFeature : ICoopFeature
{
    private const float MarkerWorldHeight = 2.0f;
    private const float MarkerPixelSize = 46.0f;
    private const float LabelPixelSize = 22.0f;
    private const float EdgeMarginPixels = 54.0f;
    private const float TargetSearchRadius = 6.0f;

    private readonly BaseFreedomRuntimeContext _context;
    private PingMarker _player1;
    private PingMarker _player2;
    private Canvas? _canvas;
    private RectTransform? _canvasRect;
    private bool _controllerBound;
    private HoldState _player1Hold;
    private HoldState _player2Hold;
    private bool _started;

    internal CoopPingFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-PING";

    public bool IsEnabledByConfig => _context.Config.CoopPingEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        if (!_context.Players.IsBound)
        {
            _context.Log.LogWarning(
                "[BF-PING] START_FAILED reason=player-registry-unavailable behavior=no-pings");
            return;
        }

        if (!EnsureCanvas())
        {
            _context.Log.LogWarning(
                "[BF-PING] START_FAILED reason=overlay-canvas-unavailable behavior=no-pings");
            return;
        }

        _started = true;

        string action = _context.Config.PingControllerAction.Value;
        _controllerBound = CoopControllerInput.BindAction(action) &&
            CoopControllerInput.SupportsHold;

        if (!_controllerBound)
        {
            _context.Log.LogWarning(
                "[BF-PING] CONTROLLER_UNAVAILABLE action=" + BfText.Sanitize(action) +
                " reason=" + BfText.Sanitize(CoopControllerInput.UnavailableReason ?? "no-hold-accessor") +
                " behavior=keyboard-fallback-only");
        }

        _context.Log.LogInfo(
            "[BF-PING] STARTED input=" +
            (_controllerBound
                ? "hold-" + BfText.Sanitize(action) + "-" +
                  Format(_context.Config.PingHoldSeconds.Value) + "s-per-controller"
                : "controller-unavailable") +
            " keyboardFallback=" + BfText.Bool(_context.Config.PingKeyboardFallbackEnabled.Value) +
            "(" + _context.Config.PingKeyPlayer1.Value + "/" +
            _context.Config.PingKeyPlayer2.Value + ") duration=" +
            Format(_context.Config.PingDurationSeconds.Value) +
            "s cooldown=" + Format(_context.Config.PingCooldownSeconds.Value) +
            "s visual=diamond+label+offscreen-arrow markers=pooled maxActive=2 " +
            "raycast=off save=untouched");
    }

    public void Dispose()
    {
        DestroyMarker(ref _player1);
        DestroyMarker(ref _player2);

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
    }

    public void ReleaseForSceneTransition()
    {
        // A ping must never point at a position in a scene that no longer exists.
        Hide(ref _player1, "scene-transition");
        Hide(ref _player2, "scene-transition");
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        float now = Time.unscaledTime;

        PollControllerHold(CoopPlayerSlot.Player1, ref _player1Hold, now);
        PollControllerHold(CoopPlayerSlot.Player2, ref _player2Hold, now);

        if (_context.Config.PingKeyboardFallbackEnabled.Value)
        {
            // Diagnostic fallback only; both players normally use their controllers.
            if (LegacyKeyInput.GetKeyDown(_context.Config.PingKeyPlayer1.Value))
            {
                TryPing(CoopPlayerSlot.Player1, now);
            }

            if (LegacyKeyInput.GetKeyDown(_context.Config.PingKeyPlayer2.Value))
            {
                TryPing(CoopPlayerSlot.Player2, now);
            }
        }

        UnityCamera? camera = UnityCamera.main;
        UpdateMarker(ref _player1, camera, now);
        UpdateMarker(ref _player2, camera, now);
    }

    /// <summary>
    /// Long press of the bound stock action on this player's own controller.
    ///
    /// A short press is left entirely alone, so the stock action — a bleat by default — still does
    /// what it always did. Only holding past the threshold places a ping, and only once per press.
    ///
    /// The read goes through the player's own <c>rewiredPlayer</c>, so P1 and P2 are told apart by
    /// the game's own binding rather than by a keyboard key, and the context gate means a player
    /// inside a menu, a cutscene or a dodge cannot ping by accident.
    /// </summary>
    private void PollControllerHold(CoopPlayerSlot slot, ref HoldState state, float now)
    {
        if (!_controllerBound)
        {
            return;
        }

        object? player = _context.Players.GetPlayer(slot);
        if (player == null)
        {
            state = default;
            return;
        }

        if (!CoopControllerInput.GetHeld(player))
        {
            state = default;
            return;
        }

        if (state.PressedAt <= 0.0f)
        {
            // Only start timing while the player is genuinely free: this is what keeps the stock
            // action, menus and scripted sequences untouched.
            if (!CoopPlayerContracts.IsInFreeMovementState(player))
            {
                return;
            }

            state = new HoldState(now, false);
            return;
        }

        if (state.Fired || now - state.PressedAt < _context.Config.PingHoldSeconds.Value)
        {
            return;
        }

        state = new HoldState(state.PressedAt, true);
        TryPing(slot, now);
    }

    private readonly struct HoldState
    {
        internal HoldState(float pressedAt, bool fired)
        {
            PressedAt = pressedAt;
            Fired = fired;
        }

        internal float PressedAt { get; }
        internal bool Fired { get; }
    }

    /// <summary>
    /// Screen-space overlay canvas shared by both markers. Created once, kept across scenes, and
    /// destroyed only on dispose.
    /// </summary>
    private bool EnsureCanvas()
    {
        if (_canvas != null)
        {
            return true;
        }

        try
        {
            GameObject root = new("BF_CoopPingCanvas");
            UnityEngine.Object.DontDestroyOnLoad(root);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Above normal gameplay HUD but below the game's modal menus.
            canvas.sortingOrder = 500;

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            _canvas = canvas;
            _canvasRect = root.transform as RectTransform;
            return _canvasRect != null;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-PING] CANVAS_FAILED error=" +
                BfText.Sanitize(BfText.Unwrap(exception).Message));
            return false;
        }
    }

    private void TryPing(CoopPlayerSlot slot, float now)
    {
        ref PingMarker marker = ref GetMarker(slot);

        float cooldown = Math.Max(0.0f, _context.Config.PingCooldownSeconds.Value);
        if (marker.LastIssuedAt > 0.0f && now - marker.LastIssuedAt < cooldown)
        {
            return;
        }

        if (!TryResolveTarget(slot, out Vector3 position, out string targetName))
        {
            OperationalLog.Detail(
                _context.Log,
                "[BF-PING] SKIPPED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " reason=player-not-bound");
            return;
        }

        if (!EnsureMarker(ref marker, slot))
        {
            return;
        }

        marker.WorldPosition = position;
        marker.ExpiresAt = now + Math.Max(0.5f, _context.Config.PingDurationSeconds.Value);
        marker.LastIssuedAt = now;
        marker.Generation = FollowerSceneGeneration.Current;
        marker.Root!.SetActive(true);

        if (marker.TargetLabel != null)
        {
            marker.TargetLabel.text = targetName;
            marker.TargetLabel.gameObject.SetActive(targetName.Length > 0);
        }

        _context.Log.LogInfo(
            "[BF-PING] PLACED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " position=" + FormatVector(position) +
            " target=" + (targetName.Length > 0 ? BfText.Sanitize(targetName) : "<ground>") +
            " duration=" + Format(_context.Config.PingDurationSeconds.Value) + "s");
    }

    /// <summary>
    /// Resolves what the player is marking. Priority: the interaction the player's own Interactor
    /// currently has targeted (which is the same object the stock prompt is offering them), then
    /// the nearest registered interaction in front of the player, then the ground ahead.
    ///
    /// This reads <c>Interactor.CurrentInteraction</c>, which the game already maintains per player,
    /// rather than running a raycast of our own every ping.
    /// </summary>
    private bool TryResolveTarget(CoopPlayerSlot slot, out Vector3 position, out string targetName)
    {
        position = default;
        targetName = string.Empty;

        object? player = _context.Players.GetPlayer(slot);
        if (player is not Component component)
        {
            return false;
        }

        Transform playerTransform = component.transform;
        if (playerTransform == null)
        {
            return false;
        }

        Vector3 origin = playerTransform.position;

        if (CoopInteractionContracts.TryGetCurrentInteraction(player, out object? interaction) &&
            interaction is Component interactionComponent &&
            interactionComponent.gameObject != null)
        {
            Vector3 interactionPosition = interactionComponent.transform.position;
            if ((interactionPosition - origin).sqrMagnitude <= TargetSearchRadius * TargetSearchRadius)
            {
                position = interactionPosition;
                position.y += MarkerWorldHeight;
                targetName = CoopInteractionContracts.DescribeInteraction(interaction);
                return true;
            }
        }

        // No targeted interaction: mark a point genuinely ahead of the player. The facing comes from
        // the sprite flip the game already maintains, so the marker lands where the player is
        // looking rather than on their own feet.
        Vector3 forward = CoopPlayerContracts.GetFacingDirection(player, playerTransform);
        Vector3 ahead = origin + (forward * Math.Max(1.0f, _context.Config.PingForwardDistance.Value));

        // Prefer a spot with no blocking collider, so the marker is not planted inside a wall.
        position = CoopPlayerContracts.IsSpotClear(ahead) ? ahead : origin + (forward * 1.0f);
        position.y += MarkerWorldHeight;
        return true;
    }

    private ref PingMarker GetMarker(CoopPlayerSlot slot)
    {
        if (slot == CoopPlayerSlot.Player2)
        {
            return ref _player2;
        }

        return ref _player1;
    }

    /// <summary>Builds the marker hierarchy once per player and reuses it for every later ping.</summary>
    private bool EnsureMarker(ref PingMarker marker, CoopPlayerSlot slot)
    {
        if (marker.Root != null)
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
            string label = CoopPlayerRegistry.DescribeSlot(slot);

            GameObject root = new("BF_CoopPing_" + label);
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.SetParent(_canvasRect, worldPositionStays: false);
            rootRect.sizeDelta = new Vector2(MarkerPixelSize, MarkerPixelSize);

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            // Diamond body, tinted with the owner's colour.
            Image body = CreateImage(rootRect, "Body", CoopMarkerVisual.Diamond, color, MarkerPixelSize);

            // Owner label sitting above the diamond.
            UiText ownerLabel = CreateLabel(rootRect, "Owner", label, color);
            ownerLabel.rectTransform.anchoredPosition = new Vector2(0.0f, MarkerPixelSize * 0.75f);

            // Optional short target name below the diamond.
            UiText targetLabel = CreateLabel(rootRect, "Target", string.Empty, color);
            targetLabel.rectTransform.anchoredPosition = new Vector2(0.0f, -MarkerPixelSize * 0.75f);
            targetLabel.gameObject.SetActive(false);

            // Edge arrow, shown only while the marked position is offscreen.
            GameObject arrowObject = new("Arrow");
            RectTransform arrowRect = arrowObject.AddComponent<RectTransform>();
            arrowRect.SetParent(rootRect, worldPositionStays: false);
            arrowRect.sizeDelta = new Vector2(MarkerPixelSize * 0.7f, MarkerPixelSize * 0.7f);
            Image arrow = arrowObject.AddComponent<Image>();
            arrow.sprite = CoopMarkerVisual.Arrow;
            arrow.color = color;
            arrow.raycastTarget = false;
            arrowObject.SetActive(false);

            root.SetActive(false);

            marker = new PingMarker(root, rootRect, group, body, arrow, arrowRect, ownerLabel, targetLabel)
            {
                LastIssuedAt = marker.LastIssuedAt
            };

            return true;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-PING] MARKER_FAILED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " error=" + BfText.Sanitize(BfText.Unwrap(exception).Message) +
                " behavior=no-marker-for-this-player");
            return false;
        }
    }

    private static Image CreateImage(
        RectTransform parent,
        string name,
        Sprite? sprite,
        Color color,
        float size)
    {
        GameObject child = new(name);
        RectTransform rect = child.AddComponent<RectTransform>();
        rect.SetParent(parent, worldPositionStays: false);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = Vector2.zero;

        Image image = child.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static UiText CreateLabel(RectTransform parent, string name, string content, Color color)
    {
        GameObject child = new(name);
        RectTransform rect = child.AddComponent<RectTransform>();
        rect.SetParent(parent, worldPositionStays: false);
        rect.sizeDelta = new Vector2(MarkerPixelSize * 4.0f, LabelPixelSize * 1.6f);

        UiText text = child.AddComponent<UiText>();
        text.text = content;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = (int)LabelPixelSize;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        // Arial is the built-in Unity font and always resolvable; no external asset is required.
        try
        {
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        catch
        {
        }

        return text;
    }

    /// <summary>
    /// Projects the marked world position to screen space, clamps it to the safe area when it is
    /// offscreen and shows the direction arrow. Runs every frame but only touches two markers and
    /// performs no allocation.
    /// </summary>
    private void UpdateMarker(ref PingMarker marker, UnityCamera? camera, float now)
    {
        if (marker.Root == null || !marker.Root.activeSelf)
        {
            return;
        }

        if (!FollowerSceneGeneration.IsCurrent(marker.Generation))
        {
            Hide(ref marker, "stale-generation");
            return;
        }

        float remaining = marker.ExpiresAt - now;
        if (remaining <= 0.0f || camera == null || _canvasRect == null)
        {
            if (remaining <= 0.0f)
            {
                Hide(ref marker, "expired");
            }

            return;
        }

        if (marker.Group != null)
        {
            // Fade over the final second so the marker stays fully readable before that.
            marker.Group.alpha = remaining >= 1.0f ? 1.0f : Mathf.Max(0.0f, remaining);
        }

        Vector3 screenPoint = camera.WorldToScreenPoint(marker.WorldPosition);
        bool behindCamera = screenPoint.z <= 0.0f;
        if (behindCamera)
        {
            // Mirror the point so a marker behind the camera still produces a sensible direction.
            screenPoint.x = Screen.width - screenPoint.x;
            screenPoint.y = Screen.height - screenPoint.y;
        }

        float clampedX = Mathf.Clamp(screenPoint.x, EdgeMarginPixels, Screen.width - EdgeMarginPixels);
        float clampedY = Mathf.Clamp(screenPoint.y, EdgeMarginPixels, Screen.height - EdgeMarginPixels);
        bool offscreen = behindCamera ||
            Mathf.Abs(clampedX - screenPoint.x) > 0.5f ||
            Mathf.Abs(clampedY - screenPoint.y) > 0.5f;

        if (marker.Rect != null)
        {
            marker.Rect.position = new Vector3(clampedX, clampedY, 0.0f);
        }

        if (marker.ArrowObject != null && marker.ArrowRect != null)
        {
            if (offscreen != marker.ArrowObject.activeSelf)
            {
                marker.ArrowObject.SetActive(offscreen);
            }

            if (offscreen)
            {
                float dx = screenPoint.x - clampedX;
                float dy = screenPoint.y - clampedY;
                float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg - 90.0f;
                marker.ArrowRect.localRotation = Quaternion.Euler(0.0f, 0.0f, angle);
            }
        }

        if (marker.Body != null)
        {
            // Gentle pulse so the marker reads as a live ping rather than static UI.
            float pulse = 1.0f + (Mathf.Sin(now * 6.0f) * 0.08f);
            marker.Body.rectTransform.localScale = new Vector3(pulse, pulse, 1.0f);
        }
    }

    private void Hide(ref PingMarker marker, string reason)
    {
        if (marker.Root == null || !marker.Root.activeSelf)
        {
            return;
        }

        marker.Root.SetActive(false);
        marker.ExpiresAt = 0.0f;

        OperationalLog.Detail(_context.Log, "[BF-PING] CLEARED reason=" + BfText.Sanitize(reason));
    }

    private static void DestroyMarker(ref PingMarker marker)
    {
        if (marker.Root == null)
        {
            return;
        }

        try
        {
            UnityEngine.Object.Destroy(marker.Root);
        }
        catch
        {
        }

        marker = default;
    }

    private static string Format(float value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static string FormatVector(Vector3 value)
    {
        return value.x.ToString("0.#", CultureInfo.InvariantCulture) + "," +
            value.y.ToString("0.#", CultureInfo.InvariantCulture) + "," +
            value.z.ToString("0.#", CultureInfo.InvariantCulture);
    }

    private struct PingMarker
    {
        internal PingMarker(
            GameObject root,
            RectTransform rect,
            CanvasGroup group,
            Image body,
            Image arrow,
            RectTransform arrowRect,
            UiText ownerLabel,
            UiText targetLabel)
        {
            Root = root;
            Rect = rect;
            Group = group;
            Body = body;
            Arrow = arrow;
            ArrowRect = arrowRect;
            ArrowObject = arrow != null ? arrow.gameObject : null;
            OwnerLabel = ownerLabel;
            TargetLabel = targetLabel;
            WorldPosition = default;
            ExpiresAt = 0.0f;
            LastIssuedAt = 0.0f;
            Generation = FollowerSceneGeneration.Current;
        }

        internal GameObject? Root { get; }
        internal RectTransform? Rect { get; }
        internal CanvasGroup? Group { get; }
        internal Image? Body { get; }
        internal Image? Arrow { get; }
        internal RectTransform? ArrowRect { get; }
        internal GameObject? ArrowObject { get; }
        internal UiText? OwnerLabel { get; }
        internal UiText? TargetLabel { get; }
        internal Vector3 WorldPosition { get; set; }
        internal float ExpiresAt { get; set; }
        internal float LastIssuedAt { get; set; }
        internal int Generation { get; set; }
    }
}
