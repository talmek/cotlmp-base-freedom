using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using UnityCamera = UnityEngine.Camera;

namespace COTLMP.BaseFreedom.Followers;

internal sealed class FollowerInteractionWheelLayoutController : IDisposable
{
    private const float WheelScale = 0.56f;
    private const float VerticalOffsetPixels = 165.0f;
    private const float EdgeMargin = 28.0f;
    private const float MinimumHorizontalSeparationPixels = 500.0f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<Type, SessionContract> _sessionContracts = new();
    private readonly HashSet<int> _boundWheelIds = new();
    private readonly HashSet<int> _activeWheelIds = new();
    private readonly HashSet<int> _reportedSkipWheelIds = new();
    private readonly List<int> _staleWheelIds = new();
    private readonly List<LayoutEntry> _layoutEntries = new(2);

    private FieldInfo? _activeControllerField;
    private FieldInfo? _sessionsField;
    private bool _started;
    private bool _warnedNoCamera;
    private bool _warnedLayout;

    internal FollowerInteractionWheelLayoutController(
        ManualLogSource log,
        PluginConfig config)
    {
        _log = log;
        _config = config;
    }

    internal void Start()
    {
        if (_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        Type controllerType = typeof(IndependentFollowerInteractionController);
        _activeControllerField = controllerType.GetField("_active", StaticFlags);
        _sessionsField = controllerType.GetField("_sessions", InstanceFlags);

        if (_activeControllerField == null || _sessionsField == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-LAYOUT] START_FAILED reason=session-contract-missing " +
                "fallback=original-wheel-position");
            return;
        }

        Canvas.willRenderCanvases += OnWillRenderCanvases;
        _started = true;
        _log.LogInfo(
            "[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas-world " +
            "phase=will-render-canvases scale=0.56 adaptive-separation=true " +
            "fallback=original-wheel-position");
    }

    /// <summary>
    /// Drops every cached wheel id at a scene boundary. Instance ids are reused by Unity, so a
    /// stale id could otherwise suppress the "bound" log or the skip diagnostics for a brand new
    /// wheel in the next scene.
    /// </summary>
    internal void ReleaseForSceneTransition()
    {
        _boundWheelIds.Clear();
        _activeWheelIds.Clear();
        _reportedSkipWheelIds.Clear();
        _staleWheelIds.Clear();
        _layoutEntries.Clear();
    }

    public void Dispose()
    {
        Canvas.willRenderCanvases -= OnWillRenderCanvases;
        _sessionContracts.Clear();
        _boundWheelIds.Clear();
        _activeWheelIds.Clear();
        _reportedSkipWheelIds.Clear();
        _staleWheelIds.Clear();
        _layoutEntries.Clear();
        _started = false;
        _log.LogInfo("[BF-FOLLOWER-LAYOUT] STOPPED");
    }

    private void OnWillRenderCanvases()
    {
        ApplyLayout();
    }

    private void ApplyLayout()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        object? controller = _activeControllerField?.GetValue(null);
        object? sessionsObject = controller == null ? null : _sessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            ClearTracking();
            return;
        }

        UnityCamera? worldCamera = UnityCamera.main;
        if (worldCamera == null)
        {
            if (!_warnedNoCamera)
            {
                _warnedNoCamera = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-LAYOUT] CAMERA_MISSING fallback=original-wheel-position");
            }

            return;
        }

        _warnedNoCamera = false;
        _activeWheelIds.Clear();
        _layoutEntries.Clear();

        IEnumerable values = sessionsObject is IDictionary dictionary
            ? dictionary.Values
            : sessionsObject as IEnumerable ?? Array.Empty<object>();

        foreach (object? entry in values)
        {
            object? session = sessionsObject is IDictionary
                ? entry
                : ReadDictionaryEntryValue(entry);
            if (session == null)
            {
                continue;
            }

            TryCollectLayoutEntry(session, worldCamera);
            if (_layoutEntries.Count >= 2)
            {
                break;
            }
        }

        ApplyAdaptiveSeparation();
        for (int index = 0; index < _layoutEntries.Count; index++)
        {
            ApplyLayoutEntry(_layoutEntries[index]);
        }

        RemoveStaleTracking();
    }

    private void TryCollectLayoutEntry(object session, UnityCamera worldCamera)
    {
        try
        {
            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable || contract.GlobalFallback.GetValue(session) is true)
            {
                return;
            }

            object? ownerValue = contract.Owner.GetValue(session);
            object? wheelValue = contract.Wheel.GetValue(session);
            if (wheelValue is not UnityEngine.Object wheelObject || wheelObject == null)
            {
                return;
            }

            int wheelId = wheelObject.GetInstanceID();
            if (wheelValue is Component wheelComponent &&
                !wheelComponent.gameObject.activeInHierarchy)
            {
                return;
            }

            Transform? ownerTransform = ResolveTransform(ownerValue);
            Transform? anchor = ResolveTransform(ReadMemberValue(ownerValue, "CameraBone")) ??
                ownerTransform;
            RectTransform? wheelRect = ResolveWheelRectTransform(wheelValue);
            Canvas? canvas = wheelRect?.GetComponentInParent<Canvas>();
            RectTransform? referenceRect = ResolveReferenceRect(wheelRect, canvas);

            if (anchor == null || wheelRect == null || referenceRect == null)
            {
                LogSkipOnce(
                    wheelId,
                    $"contract anchor={BoolText(anchor != null)} wheelRect={BoolText(wheelRect != null)} " +
                    $"referenceRect={BoolText(referenceRect != null)} " +
                    $"immediateParent={Sanitize(wheelRect?.parent?.GetType().FullName)} " +
                    $"wheelType={Sanitize(wheelValue.GetType().FullName)}");
                return;
            }

            Vector3 projected = worldCamera.WorldToScreenPoint(anchor.position);
            if (projected.z <= 0.0f)
            {
                LogSkipOnce(wheelId, "owner-behind-camera");
                return;
            }

            UnityCamera? uiCamera = canvas != null &&
                canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera ?? worldCamera
                : null;

            _layoutEntries.Add(new LayoutEntry(
                ownerValue,
                wheelValue,
                wheelObject,
                wheelRect,
                referenceRect,
                canvas,
                uiCamera,
                new Vector2(projected.x, projected.y + VerticalOffsetPixels),
                wheelId));
        }
        catch (Exception exception)
        {
            if (!_warnedLayout)
            {
                _warnedLayout = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-LAYOUT] COLLECT_FAILED error=" +
                    Sanitize(Unwrap(exception).Message) +
                    " fallback=original-wheel-position");
            }
        }
    }

    private void ApplyAdaptiveSeparation()
    {
        if (_layoutEntries.Count < 2)
        {
            return;
        }

        _layoutEntries.Sort((left, right) =>
            left.ScreenPoint.x.CompareTo(right.ScreenPoint.x));

        LayoutEntry first = _layoutEntries[0];
        LayoutEntry second = _layoutEntries[1];
        float distance = second.ScreenPoint.x - first.ScreenPoint.x;
        if (distance >= MinimumHorizontalSeparationPixels)
        {
            return;
        }

        float midpoint = (first.ScreenPoint.x + second.ScreenPoint.x) * 0.5f;
        float halfSeparation = MinimumHorizontalSeparationPixels * 0.5f;
        first.ScreenPoint = new Vector2(
            midpoint - halfSeparation,
            first.ScreenPoint.y);
        second.ScreenPoint = new Vector2(
            midpoint + halfSeparation,
            second.ScreenPoint.y);
        first.Separated = true;
        second.Separated = true;
    }

    private void ApplyLayoutEntry(LayoutEntry entry)
    {
        try
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    entry.ReferenceRect,
                    entry.ScreenPoint,
                    entry.UiCamera,
                    out Vector2 referenceLocalPoint))
            {
                LogSkipOnce(entry.WheelId, "screen-to-reference-conversion-failed");
                return;
            }

            referenceLocalPoint = ClampToReference(
                entry.ReferenceRect,
                entry.WheelRect,
                referenceLocalPoint);

            entry.WheelRect.position = entry.ReferenceRect.TransformPoint(
                new Vector3(referenceLocalPoint.x, referenceLocalPoint.y, 0.0f));
            entry.WheelRect.localScale = new Vector3(WheelScale, WheelScale, 1.0f);

            _activeWheelIds.Add(entry.WheelId);
            _reportedSkipWheelIds.Remove(entry.WheelId);

            if (_boundWheelIds.Add(entry.WheelId))
            {
                _log.LogInfo(
                    $"[BF-FOLLOWER-LAYOUT] BOUND owner={FormatUnityObject(entry.Owner)} " +
                    $"wheel={FormatUnityObject(entry.Wheel)} mode=screen-to-reference-world " +
                    $"canvas={Sanitize(entry.Canvas?.name)} " +
                    $"renderMode={entry.Canvas?.renderMode.ToString() ?? "none"} " +
                    $"reference={Sanitize(entry.ReferenceRect.name)} " +
                    $"immediateParent={Sanitize(entry.WheelRect.parent?.GetType().FullName)} " +
                    $"separated={BoolText(entry.Separated)} scale=0.56");
            }

            _warnedLayout = false;
        }
        catch (Exception exception)
        {
            if (!_warnedLayout)
            {
                _warnedLayout = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-LAYOUT] POSITION_FAILED error=" +
                    Sanitize(Unwrap(exception).Message) +
                    " fallback=original-wheel-position");
            }
        }
    }

    private static RectTransform? ResolveReferenceRect(
        RectTransform? wheelRect,
        Canvas? canvas)
    {
        if (canvas?.transform is RectTransform canvasRect)
        {
            return canvasRect;
        }

        Transform? current = wheelRect?.parent;
        while (current != null)
        {
            if (current is RectTransform rect)
            {
                return rect;
            }

            current = current.parent;
        }

        return null;
    }

    private static RectTransform? ResolveWheelRectTransform(object wheel)
    {
        Transform? directTransform = ResolveTransform(wheel);
        if (directTransform is RectTransform directRect)
        {
            return directRect;
        }

        for (Type? current = wheel.GetType(); current != null; current = current.BaseType)
        {
            foreach (FieldInfo field in current.GetFields(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (typeof(RectTransform).IsAssignableFrom(field.FieldType) &&
                    field.GetValue(wheel) is RectTransform rect &&
                    rect != null)
                {
                    return rect;
                }
            }

            foreach (PropertyInfo property in current.GetProperties(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters().Length == 0 &&
                    typeof(RectTransform).IsAssignableFrom(property.PropertyType) &&
                    property.GetValue(wheel) is RectTransform rect &&
                    rect != null)
                {
                    return rect;
                }
            }
        }

        return null;
    }

    private static Transform? ResolveTransform(object? instance)
    {
        if (instance is Component component && component != null)
        {
            return component.transform;
        }

        return ReadMemberValue(instance, "transform") as Transform;
    }

    private static Vector2 ClampToReference(
        RectTransform referenceRect,
        RectTransform wheelRect,
        Vector2 position)
    {
        Rect referenceBounds = referenceRect.rect;
        Rect wheelBounds = wheelRect.rect;

        float halfWidth = Math.Max(0.0f, wheelBounds.width * WheelScale * 0.5f);
        float halfHeight = Math.Max(0.0f, wheelBounds.height * WheelScale * 0.5f);

        float minimumX = referenceBounds.xMin + halfWidth + EdgeMargin;
        float maximumX = referenceBounds.xMax - halfWidth - EdgeMargin;
        float minimumY = referenceBounds.yMin + halfHeight + EdgeMargin;
        float maximumY = referenceBounds.yMax - halfHeight - EdgeMargin;

        if (minimumX <= maximumX)
        {
            position.x = Mathf.Clamp(position.x, minimumX, maximumX);
        }

        if (minimumY <= maximumY)
        {
            position.y = Mathf.Clamp(position.y, minimumY, maximumY);
        }

        return position;
    }

    private SessionContract GetSessionContract(Type sessionType)
    {
        if (_sessionContracts.TryGetValue(sessionType, out SessionContract? cached))
        {
            return cached;
        }

        SessionContract contract = new(
            MemberAccessor.Resolve(sessionType, "Owner"),
            MemberAccessor.Resolve(sessionType, "Wheel"),
            MemberAccessor.Resolve(sessionType, "GlobalFallback"));

        _sessionContracts[sessionType] = contract;
        return contract;
    }

    private void LogSkipOnce(int wheelId, string reason)
    {
        if (!_reportedSkipWheelIds.Add(wheelId))
        {
            return;
        }

        _log.LogWarning(
            $"[BF-FOLLOWER-LAYOUT] SKIP wheelId={wheelId.ToString(CultureInfo.InvariantCulture)} " +
            $"reason={Sanitize(reason)} fallback=original-wheel-position");
    }

    private void RemoveStaleTracking()
    {
        _staleWheelIds.Clear();
        foreach (int wheelId in _boundWheelIds)
        {
            if (!_activeWheelIds.Contains(wheelId))
            {
                _staleWheelIds.Add(wheelId);
            }
        }

        for (int index = 0; index < _staleWheelIds.Count; index++)
        {
            int wheelId = _staleWheelIds[index];
            _boundWheelIds.Remove(wheelId);
            _reportedSkipWheelIds.Remove(wheelId);
        }
    }

    private void ClearTracking()
    {
        _activeWheelIds.Clear();
        _boundWheelIds.Clear();
        _reportedSkipWheelIds.Clear();
        _staleWheelIds.Clear();
        _layoutEntries.Clear();
    }

    private static object? ReadDictionaryEntryValue(object? entry)
    {
        if (entry == null)
        {
            return null;
        }

        if (entry is DictionaryEntry dictionaryEntry)
        {
            return dictionaryEntry.Value;
        }

        Type entryType = entry.GetType();
        return entryType.GetProperty("Value", InstanceFlags)?.GetValue(entry) ??
            entryType.GetField("value", InstanceFlags)?.GetValue(entry);
    }

    private static object? ReadMemberValue(object? instance, string memberName)
    {
        if (instance == null)
        {
            return null;
        }

        for (Type? current = instance.GetType(); current != null; current = current.BaseType)
        {
            try
            {
                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(instance);
                }

                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property != null && property.GetIndexParameters().Length == 0)
                {
                    return property.GetValue(instance);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string FormatUnityObject(object? instance)
    {
        if (instance is not UnityEngine.Object unityObject || unityObject == null)
        {
            return "<null-or-destroyed>";
        }

        return $"{Sanitize(instance.GetType().FullName)}:{Sanitize(unityObject.name)}#" +
            unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
    }

    private static string BoolText(bool value)
    {
        return value ? "true" : "false";
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private sealed class LayoutEntry
    {
        internal LayoutEntry(
            object? owner,
            object wheel,
            UnityEngine.Object wheelObject,
            RectTransform wheelRect,
            RectTransform referenceRect,
            Canvas? canvas,
            UnityCamera? uiCamera,
            Vector2 screenPoint,
            int wheelId)
        {
            Owner = owner;
            Wheel = wheel;
            WheelObject = wheelObject;
            WheelRect = wheelRect;
            ReferenceRect = referenceRect;
            Canvas = canvas;
            UiCamera = uiCamera;
            ScreenPoint = screenPoint;
            WheelId = wheelId;
        }

        internal object? Owner { get; }
        internal object Wheel { get; }
        internal UnityEngine.Object WheelObject { get; }
        internal RectTransform WheelRect { get; }
        internal RectTransform ReferenceRect { get; }
        internal Canvas? Canvas { get; }
        internal UnityCamera? UiCamera { get; }
        internal Vector2 ScreenPoint { get; set; }
        internal int WheelId { get; }
        internal bool Separated { get; set; }
    }

    private sealed class SessionContract
    {
        internal SessionContract(
            MemberAccessor owner,
            MemberAccessor wheel,
            MemberAccessor globalFallback)
        {
            Owner = owner;
            Wheel = wheel;
            GlobalFallback = globalFallback;
        }

        internal MemberAccessor Owner { get; }
        internal MemberAccessor Wheel { get; }
        internal MemberAccessor GlobalFallback { get; }
        internal bool IsUsable => Owner.IsUsable && Wheel.IsUsable && GlobalFallback.IsUsable;
    }

    private sealed class MemberAccessor
    {
        private readonly PropertyInfo? _property;
        private readonly FieldInfo? _field;

        private MemberAccessor(PropertyInfo? property, FieldInfo? field)
        {
            _property = property;
            _field = field;
        }

        internal bool IsUsable => _property != null || _field != null;

        internal object? GetValue(object instance)
        {
            return _property?.GetValue(instance) ?? _field?.GetValue(instance);
        }

        internal static MemberAccessor Resolve(Type type, string name)
        {
            PropertyInfo? property = null;
            FieldInfo? field = null;

            for (Type? current = type; current != null; current = current.BaseType)
            {
                property ??= current.GetProperty(
                    name,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                field ??= current.GetField(
                    "<" + name + ">k__BackingField",
                    InstanceFlags | BindingFlags.DeclaredOnly) ??
                    current.GetField(
                        name,
                        InstanceFlags | BindingFlags.DeclaredOnly);

                if (property != null || field != null)
                {
                    break;
                }
            }

            return new MemberAccessor(property, field);
        }
    }
}
