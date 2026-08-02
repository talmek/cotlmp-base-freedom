using System;
using System.Collections.Generic;
using System.Globalization;
using COTLMP.BaseFreedom.Followers;
using COTLMP.BaseFreedom.Planting;
using UnityEngine;
using UnityEngine.UI;
using UiText = UnityEngine.UI.Text;
using BfText = COTLMP.BaseFreedom.Followers.Text;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Marks each cooperative interface with the player who owns it.
///
/// Ownership is read from typed internal APIs — follower sessions, the planting selector view, the
/// prompt feature's per-player target and whatever a module publishes about its own UI — never from
/// reflection over another Base Freedom type's private fields.
///
/// A badge is created once per UI instance and reused. The game pools its overlays, so an instance
/// id that comes back with a different owner has its badge re-tinted rather than rebuilt, and an
/// instance that is destroyed has its badge swept.
/// </summary>
internal sealed class CoopOwnershipIndicatorFeature : ICoopFeature
{
    private const float BadgePixelSize = 34.0f;
    private const float LabelPixelSize = 18.0f;
    private const float OutlineThicknessPixels = 3.0f;
    private const float RefreshIntervalSeconds = 0.15f;

    private readonly BaseFreedomRuntimeContext _context;
    private readonly Dictionary<int, BadgeInstance> _badges = new();
    private readonly List<IndependentPlantingController.SelectorView> _selectorBuffer = new(4);
    private readonly List<int> _staleBuffer = new(8);
    private readonly HashSet<int> _seenThisPass = new();

    private float _nextRefreshAt;
    private bool _loggedAnchorPath;
    private bool _started;

    internal CoopOwnershipIndicatorFeature(BaseFreedomRuntimeContext context)
    {
        _context = context;
    }

    public string FeatureId => "BF-OWNER";

    public bool IsEnabledByConfig => _context.Config.OwnershipIndicatorsEnabled.Value;

    public bool IsStarted => _started;

    public void Start()
    {
        if (!_context.Players.IsBound)
        {
            _context.Log.LogWarning(
                "[BF-OWNER] START_FAILED reason=player-registry-unavailable behavior=no-badges");
            return;
        }

        if (CoopMarkerVisual.Rounded == null)
        {
            _context.Log.LogWarning(
                "[BF-OWNER] START_FAILED reason=badge-sprite-unavailable behavior=no-badges");
            return;
        }

        _started = true;

        _context.Log.LogInfo(
            "[BF-OWNER] STARTED sources=follower-wheels,planting-selectors,builder-cursors " +
            "label=" + BfText.Bool(_context.Config.OwnershipShowPlayerLabel.Value) +
            " outline=" + BfText.Bool(_context.Config.OwnershipShowOwnerOutline.Value) +
            " anchor=adaptive pooling=per-instance raycast=off");
    }

    public void Dispose()
    {
        foreach (BadgeInstance badge in _badges.Values)
        {
            DestroyBadge(badge);
        }

        _badges.Clear();
        _selectorBuffer.Clear();
        _staleBuffer.Clear();
        _seenThisPass.Clear();
        _started = false;
    }

    public void ReleaseForSceneTransition()
    {
        // Instance ids are recycled, so nothing may carry across a scene boundary.
        foreach (BadgeInstance badge in _badges.Values)
        {
            DestroyBadge(badge);
        }

        _badges.Clear();
        _seenThisPass.Clear();
    }

    public void Tick()
    {
        if (!_started)
        {
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextRefreshAt)
        {
            return;
        }

        _nextRefreshAt = now + RefreshIntervalSeconds;

        _seenThisPass.Clear();

        CollectFollowerWheels();
        CollectPlantingSelectors();

        SweepUnseen();
    }

    /// <summary>Badges the follower interaction wheels, one per local session.</summary>
    private void CollectFollowerWheels()
    {
        IndependentFollowerInteractionController? interactions =
            IndependentFollowerInteractionController.Active;
        if (interactions == null)
        {
            return;
        }

        foreach (FollowerLocalSession session in interactions.Sessions)
        {
            if (session.GlobalFallback || session.IsStale)
            {
                continue;
            }

            object? wheel = session.Wheel;
            if (!UnityLiveness.IsActiveComponent(wheel))
            {
                continue;
            }

            CoopPlayerSlot slot = _context.Players.ResolveSlot(session.Owner);
            if (slot == CoopPlayerSlot.None)
            {
                continue;
            }

            ApplyBadge(wheel!, slot, "wheel");
        }
    }

    /// <summary>
    /// Badges the seed and fertiliser selectors. Uses the read-only view the planting controller
    /// publishes, so no private field is reflected.
    /// </summary>
    private void CollectPlantingSelectors()
    {
        IndependentPlantingController? planting = IndependentPlantingController.Active;
        if (planting == null)
        {
            return;
        }

        planting.EnumerateActiveSelectors(_selectorBuffer);

        for (int index = 0; index < _selectorBuffer.Count; index++)
        {
            IndependentPlantingController.SelectorView view = _selectorBuffer[index];

            CoopPlayerSlot slot = _context.Players.ResolveSlot(view.Owner);
            if (slot == CoopPlayerSlot.None)
            {
                continue;
            }

            ApplyBadge(view.Selector, slot, "selector");
        }

        _selectorBuffer.Clear();
    }

    /// <summary>
    /// Public entry so a module can badge its own UI (builder cursor, work overlay) without this
    /// feature having to know that module's internals.
    /// </summary>
    internal void MarkOwnership(object? target, CoopPlayerSlot slot, string kind)
    {
        if (!_started || slot == CoopPlayerSlot.None || !UnityLiveness.IsActiveComponent(target))
        {
            return;
        }

        _seenThisPass.Add(UnityLiveness.GetObjectId(target));
        ApplyBadge(target!, slot, kind);
    }

    private void ApplyBadge(object target, CoopPlayerSlot slot, string kind)
    {
        int targetId = UnityLiveness.GetObjectId(target);
        if (targetId == 0)
        {
            return;
        }

        _seenThisPass.Add(targetId);

        if (_badges.TryGetValue(targetId, out BadgeInstance existing))
        {
            if (existing.Root == null)
            {
                _badges.Remove(targetId);
            }
            else
            {
                // The overlay is pooled: the same instance can come back owned by the other player.
                if (existing.Slot != slot)
                {
                    Retint(existing, slot);
                    _badges[targetId] = existing.WithSlot(slot);
                }

                if (!existing.Root.activeSelf)
                {
                    existing.Root.SetActive(true);
                }

                return;
            }
        }

        if (TryCreateBadge(target, slot, kind, out BadgeInstance created))
        {
            _badges[targetId] = created;
        }
    }

    /// <summary>
    /// Adaptive anchor: walks from the target to its own RectTransform, then to the Canvas it lives
    /// under, and attaches the badge to whichever of those is usable. It never depends on a specific
    /// child name, which is what keeps it working across the game's differing overlay prefabs.
    /// </summary>
    private bool TryCreateBadge(
        object target,
        CoopPlayerSlot slot,
        string kind,
        out BadgeInstance badge)
    {
        badge = default;

        try
        {
            if (target is not Component component)
            {
                return false;
            }

            RectTransform? anchor = ResolveAnchor(component, out string anchorPath);
            if (anchor == null)
            {
                return false;
            }

            if (!_loggedAnchorPath)
            {
                _loggedAnchorPath = true;
                OperationalLog.Detail(
                    _context.Log,
                    "[BF-OWNER] ANCHOR_RESOLVED kind=" + BfText.Sanitize(kind) +
                    " path=" + BfText.Sanitize(anchorPath));
            }

            Color color = CoopMarkerVisual.ColorFor(slot);

            GameObject root = new("BF_OwnerBadge");
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.SetParent(anchor, worldPositionStays: false);
            rootRect.sizeDelta = new Vector2(BadgePixelSize, BadgePixelSize);
            // Top-right of the owning overlay, clear of the stock layout.
            rootRect.anchoredPosition = new Vector2(BadgePixelSize * 1.6f, BadgePixelSize * 1.6f);

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            Image? outline = null;
            if (_context.Config.OwnershipShowOwnerOutline.Value)
            {
                // A slightly larger rounded shape behind the badge reads as an outline without
                // touching any stock Graphic.
                GameObject outlineObject = new("Outline");
                RectTransform outlineRect = outlineObject.AddComponent<RectTransform>();
                outlineRect.SetParent(rootRect, worldPositionStays: false);
                outlineRect.sizeDelta = new Vector2(
                    BadgePixelSize + OutlineThicknessPixels * 2.0f,
                    BadgePixelSize + OutlineThicknessPixels * 2.0f);

                outline = outlineObject.AddComponent<Image>();
                outline.sprite = CoopMarkerVisual.Rounded;
                outline.color = color;
                outline.raycastTarget = false;
            }

            GameObject backgroundObject = new("Background");
            RectTransform backgroundRect = backgroundObject.AddComponent<RectTransform>();
            backgroundRect.SetParent(rootRect, worldPositionStays: false);
            backgroundRect.sizeDelta = new Vector2(BadgePixelSize, BadgePixelSize);

            Image background = backgroundObject.AddComponent<Image>();
            background.sprite = CoopMarkerVisual.Rounded;
            // Dark plate so the label stays readable over any overlay art.
            background.color = new Color(0.06f, 0.06f, 0.08f, 0.85f);
            background.raycastTarget = false;

            UiText? label = null;
            if (_context.Config.OwnershipShowPlayerLabel.Value)
            {
                GameObject labelObject = new("Label");
                RectTransform labelRect = labelObject.AddComponent<RectTransform>();
                labelRect.SetParent(rootRect, worldPositionStays: false);
                labelRect.sizeDelta = new Vector2(BadgePixelSize * 2.0f, LabelPixelSize * 1.6f);

                label = labelObject.AddComponent<UiText>();
                label.text = CoopPlayerRegistry.DescribeSlot(slot);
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
            }

            badge = new BadgeInstance(root, outline, label, slot, target);
            return true;
        }
        catch (Exception exception)
        {
            OperationalLog.Throttled(
                _context.Log,
                "owner-badge-failed",
                "[BF-OWNER] BADGE_FAILED kind=" + BfText.Sanitize(kind) +
                " error=" + BfText.Sanitize(BfText.Unwrap(exception).Message));
            return false;
        }
    }

    private static RectTransform? ResolveAnchor(Component component, out string anchorPath)
    {
        anchorPath = "none";

        // 1. The overlay's own RectTransform is the natural parent.
        if (component.transform is RectTransform own)
        {
            anchorPath = "self";
            return own;
        }

        // 2. Otherwise the Canvas the overlay lives under.
        Canvas? canvas = component.GetComponentInParent<Canvas>();
        if (canvas?.transform is RectTransform canvasRect)
        {
            anchorPath = "canvas";
            return canvasRect;
        }

        // 3. Last resort: any RectTransform ancestor.
        Transform? current = component.transform?.parent;
        while (current != null)
        {
            if (current is RectTransform parentRect)
            {
                anchorPath = "ancestor";
                return parentRect;
            }

            current = current.parent;
        }

        return null;
    }

    private static void Retint(BadgeInstance badge, CoopPlayerSlot slot)
    {
        Color color = CoopMarkerVisual.ColorFor(slot);

        if (badge.Outline != null)
        {
            badge.Outline.color = color;
        }

        if (badge.Label != null)
        {
            badge.Label.text = CoopPlayerRegistry.DescribeSlot(slot);
            badge.Label.color = color;
        }
    }

    /// <summary>
    /// Hides badges whose UI is no longer showing and removes those whose UI was destroyed. Uses a
    /// reusable buffer so the sweep allocates nothing.
    /// </summary>
    private void SweepUnseen()
    {
        if (_badges.Count == 0)
        {
            return;
        }

        _staleBuffer.Clear();

        foreach (KeyValuePair<int, BadgeInstance> pair in _badges)
        {
            BadgeInstance badge = pair.Value;

            if (badge.Root == null || !UnityLiveness.IsAlive(badge.Target))
            {
                _staleBuffer.Add(pair.Key);
                continue;
            }

            if (!_seenThisPass.Contains(pair.Key) && badge.Root.activeSelf)
            {
                // The overlay closed but may be pooled and shown again, so the badge is hidden
                // rather than destroyed.
                badge.Root.SetActive(false);
            }
        }

        for (int index = 0; index < _staleBuffer.Count; index++)
        {
            int key = _staleBuffer[index];
            if (_badges.TryGetValue(key, out BadgeInstance badge))
            {
                DestroyBadge(badge);
                _badges.Remove(key);
            }
        }

        _staleBuffer.Clear();
    }

    private static void DestroyBadge(BadgeInstance badge)
    {
        if (badge.Root == null)
        {
            return;
        }

        try
        {
            UnityEngine.Object.Destroy(badge.Root);
        }
        catch
        {
        }
    }

    /// <summary>Recovery hook: badges whose UI is gone are orphans.</summary>
    internal int ValidateRuntimeState()
    {
        int orphans = 0;
        foreach (BadgeInstance badge in _badges.Values)
        {
            if (badge.Root == null || !UnityLiveness.IsAlive(badge.Target))
            {
                orphans++;
            }
        }

        return orphans;
    }

    /// <summary>Recovery hook: drop every orphaned badge and report how many.</summary>
    internal int ReleaseInvalidState()
    {
        int before = _badges.Count;
        SweepUnseen();
        return before - _badges.Count;
    }

    internal int ActiveBadgeCount => _badges.Count;

    private readonly struct BadgeInstance
    {
        internal BadgeInstance(
            GameObject root,
            Image? outline,
            UiText? label,
            CoopPlayerSlot slot,
            object target)
        {
            Root = root;
            Outline = outline;
            Label = label;
            Slot = slot;
            Target = target;
        }

        internal GameObject? Root { get; }
        internal Image? Outline { get; }
        internal UiText? Label { get; }
        internal CoopPlayerSlot Slot { get; }
        internal object Target { get; }

        internal BadgeInstance WithSlot(CoopPlayerSlot slot)
        {
            return new BadgeInstance(Root!, Outline, Label, slot, Target);
        }
    }
}
