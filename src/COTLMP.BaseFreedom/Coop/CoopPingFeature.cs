using System;
using System.Globalization;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Temporary world markers each player can place for the other.
///
/// Exactly one ping per player is alive at a time, so a new ping replaces that player's previous
/// one. This keeps the marker pool at two objects for the whole session: nothing is instantiated
/// per ping, per frame or per scene, and the markers are created lazily on first use.
///
/// The marker is a plain runtime GameObject with a world-space canvas; no external asset is
/// required and nothing is written to the save. Raycasting is disabled so a ping can never
/// intercept an interaction.
/// </summary>
internal sealed class CoopPingFeature : ICoopFeature
{
    private const int Player1PingKey = CoopKeyCodes.F6;
    private const int Player2PingKey = CoopKeyCodes.F7;
    private const float MarkerWorldHeight = 2.2f;
    private const float MarkerScale = 0.02f;

    private static readonly Color Player1Color = new(0.30f, 0.72f, 1.00f, 1.0f);
    private static readonly Color Player2Color = new(1.00f, 0.62f, 0.26f, 1.0f);

    private readonly BaseFreedomRuntimeContext _context;
    private PingMarker _player1Marker;
    private PingMarker _player2Marker;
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
        // The only contract this needs is the player registry, which is bound by the context.
        if (!_context.Players.IsBound)
        {
            _context.Log.LogWarning(
                "[BF-PING] START_FAILED reason=player-registry-unavailable behavior=no-pings");
            return;
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-PING] STARTED input=F6(P1)/F7(P2) duration=" +
            Format(_context.Config.PingDurationSeconds.Value) +
            "s cooldown=" + Format(_context.Config.PingCooldownSeconds.Value) +
            "s markers=pooled maxActive=2 raycast=off save=untouched");
    }

    public void Dispose()
    {
        DestroyMarker(ref _player1Marker);
        DestroyMarker(ref _player2Marker);
        _started = false;
    }

    public void ReleaseForSceneTransition()
    {
        // A ping must never point at a position in a scene that no longer exists.
        HideMarker(ref _player1Marker, "scene-transition");
        HideMarker(ref _player2Marker, "scene-transition");
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        float now = Time.unscaledTime;

        if (LegacyKeyInput.GetKeyDown(Player1PingKey))
        {
            TryPing(CoopPlayerSlot.Player1, now);
        }

        if (LegacyKeyInput.GetKeyDown(Player2PingKey))
        {
            TryPing(CoopPlayerSlot.Player2, now);
        }

        UpdateMarker(ref _player1Marker, now);
        UpdateMarker(ref _player2Marker, now);
    }

    private void TryPing(CoopPlayerSlot slot, float now)
    {
        ref PingMarker marker = ref GetMarker(slot);

        float cooldown = Math.Max(0.0f, _context.Config.PingCooldownSeconds.Value);
        if (marker.LastIssuedAt > 0.0f && now - marker.LastIssuedAt < cooldown)
        {
            return;
        }

        if (!_context.Players.TryGetPosition(slot, out Vector3 origin))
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

        Vector3 position = origin;
        position.y += MarkerWorldHeight;

        marker.Root!.transform.position = position;
        marker.Root.SetActive(true);
        marker.ExpiresAt = now + Math.Max(0.5f, _context.Config.PingDurationSeconds.Value);
        marker.LastIssuedAt = now;
        marker.Generation = FollowerSceneGeneration.Current;

        _context.Log.LogInfo(
            "[BF-PING] PLACED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " position=" + FormatVector(position) +
            " duration=" + Format(_context.Config.PingDurationSeconds.Value) + "s");
    }

    /// <summary>
    /// Fades the marker over its lifetime and retires it. Runs every frame but touches only two
    /// structs and, at most, one CanvasGroup alpha write per active marker.
    /// </summary>
    private void UpdateMarker(ref PingMarker marker, float now)
    {
        if (marker.Root == null || !marker.Root.activeSelf)
        {
            return;
        }

        if (!FollowerSceneGeneration.IsCurrent(marker.Generation))
        {
            HideMarker(ref marker, "stale-generation");
            return;
        }

        float remaining = marker.ExpiresAt - now;
        if (remaining <= 0.0f)
        {
            HideMarker(ref marker, "expired");
            return;
        }

        if (marker.Group != null)
        {
            // Fade only over the final second, so the marker stays fully readable before that.
            marker.Group.alpha = remaining >= 1.0f ? 1.0f : Mathf.Max(0.0f, remaining);
        }
    }

    private ref PingMarker GetMarker(CoopPlayerSlot slot)
    {
        if (slot == CoopPlayerSlot.Player2)
        {
            return ref _player2Marker;
        }

        return ref _player1Marker;
    }

    /// <summary>
    /// Creates the marker once, on the first ping for that player. Subsequent pings reuse it.
    /// </summary>
    private bool EnsureMarker(ref PingMarker marker, CoopPlayerSlot slot)
    {
        if (marker.Root != null)
        {
            return true;
        }

        try
        {
            GameObject root = new("BF_CoopPing_" + CoopPlayerRegistry.DescribeSlot(slot));
            UnityEngine.Object.DontDestroyOnLoad(root);
            root.SetActive(false);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            root.transform.localScale = new Vector3(MarkerScale, MarkerScale, MarkerScale);

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.alpha = 1.0f;
            // A ping must never intercept an interaction.
            group.interactable = false;
            group.blocksRaycasts = false;

            marker = new PingMarker(root, group, slot == CoopPlayerSlot.Player2 ? Player2Color : Player1Color)
            {
                LastIssuedAt = marker.LastIssuedAt
            };

            return true;
        }
        catch (Exception exception)
        {
            _context.Log.LogWarning(
                "[BF-PING] MARKER_FAILED owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
                " error=" + Text.Sanitize(Text.Unwrap(exception).Message) +
                " behavior=no-marker-for-this-player");
            return false;
        }
    }

    private void HideMarker(ref PingMarker marker, string reason)
    {
        if (marker.Root == null || !marker.Root.activeSelf)
        {
            return;
        }

        marker.Root.SetActive(false);
        marker.ExpiresAt = 0.0f;

        OperationalLog.Detail(_context.Log, "[BF-PING] CLEARED reason=" + Text.Sanitize(reason));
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
        internal PingMarker(GameObject root, CanvasGroup group, Color color)
        {
            Root = root;
            Group = group;
            Color = color;
            ExpiresAt = 0.0f;
            LastIssuedAt = 0.0f;
            Generation = FollowerSceneGeneration.Current;
        }

        internal GameObject? Root { get; }
        internal CanvasGroup? Group { get; }
        internal Color Color { get; }
        internal float ExpiresAt { get; set; }
        internal float LastIssuedAt { get; set; }
        internal int Generation { get; set; }
    }
}
