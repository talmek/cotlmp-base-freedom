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
    private const float WheelScale = 0.72f;
    private const float VerticalOffsetPixels = 145.0f;
    private const float EdgeMargin = 24.0f;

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
            "[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas " +
            "phase=will-render-canvases clamp=canvas-bounds fallback=original-position");
    }

    internal void Tick()
    {
        ApplyLayout();
    }

    public void Dispose()
    {
        Canvas.willRenderCanvases -= OnWillRenderCanvases;
        _sessionContracts.Clear();
        _boundWheelIds.Clear();
        _activeWheelIds.Clear();
        _reportedSkipWheelIds.Clear();
        _staleWheelIds.Clear();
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

            PositionSessionWheel(session, worldCamera);
        }

        RemoveStaleTracking();
    }

    private void PositionSessionWheel(object session, UnityCamera worldCamera)
    {
        try
        {
            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable)
            {
                return;
            }

            if (contract.GlobalFallback.GetValue(session) is true)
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
            Transform? anchor = ResolveTransform(ReadMemberValue(ownerValue, "CameraBone")) ?? ownerTransform;
            RectTransform? wheelRect = ResolveWheelRectTransform(wheelValue);
            RectTransform? parentRect = wheelRect?.parent as RectTransform;

            if (anchor == null || wheelRect == null || parentRect == null)
            {
                LogSkipOnce(
                    wheelId,
                    $"contract anchor={BoolText(anchor != null)} wheelRect={BoolText(wheelRect != null)} " +
                    $"parentRect={BoolText(parentRect != null)} wheelType={Sanitize(wheelValue.GetType().FullName)}");
                return;
            }

            Vector3 screenPoint3 = worldCamera.WorldToScreenPoint(anchor.position);
            if (screenPoint3.z <= 0.0f)
            {
                LogSkipOnce(wheelId, "owner-behind-camera");
                return;
            }

            Canvas? canvas = wheelRect.GetComponentInParent<Canvas>();
            UnityCamera? uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera ?? worldCamera
                : null;

            Vector2 screenPoint = new(
                screenPoint3.x,
                screenPoint3.y + VerticalOffsetPixels);

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    screenPoint,
                    uiCamera,
                    out Vector2 parentLocalPoint))
            {
                LogSkipOnce(wheelId, "screen-to-parent-conversion-failed");
                return;
            }

            parentLocalPoint = ClampToParent(parentRect, wheelRect, parentLocalPoint);
            wheelRect.anchoredPosition = parentLocalPoint;
            wheelRect.localScale = new Vector3(WheelScale, WheelScale, 1.0f);

            _activeWheelIds.Add(wheelId);
            _reportedSkipWheelIds.Remove(wheelId);

            if (_boundWheelIds.Add(wheelId))
            {
                _log.LogInfo(
                    $"[BF-FOLLOWER-LAYOUT] BOUND owner={FormatUnityObject(ownerValue)} " +
                    $"wheel={FormatUnityObject(wheelValue)} mode=screen-to-anchored-position " +
                    $"canvas={Sanitize(canvas?.name)} renderMode={canvas?.renderMode.ToString() ?? "none"} " +
                    $"parent={Sanitize(parentRect.name)}");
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
                if (!typeof(RectTransform).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                if (field.GetValue(wheel) is RectTransform rect && rect != null)
                {
                    return rect;
                }
            }

            foreach (PropertyInfo property in current.GetProperties(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters().Length != 0 ||
                    !typeof(RectTransform).IsAssignableFrom(property.PropertyType))
                {
                    continue;
                }

                if (property.GetValue(wheel) is RectTransform rect && rect != null)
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

    private static Vector2 ClampToParent(
        RectTransform parentRect,
        RectTransform wheelRect,
        Vector2 position)
    {
        Rect parentBounds = parentRect.rect;
        Rect wheelBounds = wheelRect.rect;

        float halfWidth = Math.Max(0.0f, wheelBounds.width * WheelScale * 0.5f);
        float halfHeight = Math.Max(0.0f, wheelBounds.height * WheelScale * 0.5f);

        float minimumX = parentBounds.xMin + halfWidth + EdgeMargin;
        float maximumX = parentBounds.xMax - halfWidth - EdgeMargin;
        float minimumY = parentBounds.yMin + halfHeight + EdgeMargin;
        float maximumY = parentBounds.yMax - halfHeight - EdgeMargin;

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
