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

        _started = true;
        _log.LogInfo(
            "[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas " +
            "phase=late-update clamp=canvas-bounds fallback=original-position");
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        object? controller = _activeControllerField?.GetValue(null);
        if (controller == null || _sessionsField?.GetValue(controller) is not IEnumerable sessions)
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

        foreach (object? entry in sessions)
        {
            object? session = ReadDictionaryEntryValue(entry);
            if (session == null)
            {
                continue;
            }

            PositionSessionWheel(session, worldCamera);
        }

        RemoveStaleTracking();
    }

    public void Dispose()
    {
        _sessionContracts.Clear();
        _boundWheelIds.Clear();
        _activeWheelIds.Clear();
        _staleWheelIds.Clear();
        _started = false;
        _log.LogInfo("[BF-FOLLOWER-LAYOUT] STOPPED");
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

            if (contract.GlobalFallback?.GetValue(session) is true)
            {
                return;
            }

            object? ownerValue = contract.Owner?.GetValue(session);
            object? wheelValue = contract.Wheel?.GetValue(session);

            if (ownerValue is not Component owner ||
                wheelValue is not Component wheel ||
                owner == null ||
                wheel == null ||
                !wheel.gameObject.activeInHierarchy ||
                wheel.transform is not RectTransform wheelRect ||
                wheelRect.parent is not RectTransform parentRect)
            {
                return;
            }

            Transform anchor = ReadMemberValue(ownerValue, "CameraBone") as Transform ?? owner.transform;
            Vector3 screenPoint3 = worldCamera.WorldToScreenPoint(anchor.position);
            if (screenPoint3.z <= 0.0f)
            {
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
                return;
            }

            parentLocalPoint = ClampToParent(parentRect, wheelRect, parentLocalPoint);
            Vector3 targetWorldPosition = parentRect.TransformPoint(
                new Vector3(parentLocalPoint.x, parentLocalPoint.y, 0.0f));

            wheelRect.position = targetWorldPosition;
            wheelRect.localScale = new Vector3(WheelScale, WheelScale, 1.0f);

            int wheelId = wheel.GetInstanceID();
            _activeWheelIds.Add(wheelId);

            if (_boundWheelIds.Add(wheelId))
            {
                _log.LogInfo(
                    $"[BF-FOLLOWER-LAYOUT] BOUND owner={FormatUnityObject(owner)} " +
                    $"wheel={FormatUnityObject(wheel)} mode=screen-to-parent-local " +
                    $"canvas={Sanitize(canvas?.name)} renderMode={canvas?.renderMode.ToString() ?? "none"}");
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
            sessionType.GetProperty("Owner", InstanceFlags),
            sessionType.GetProperty("Wheel", InstanceFlags),
            sessionType.GetProperty("GlobalFallback", InstanceFlags));

        _sessionContracts[sessionType] = contract;
        return contract;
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
            _boundWheelIds.Remove(_staleWheelIds[index]);
        }
    }

    private void ClearTracking()
    {
        _activeWheelIds.Clear();
        _boundWheelIds.Clear();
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

    private static string FormatUnityObject(UnityEngine.Object? instance)
    {
        if (instance == null)
        {
            return "<null-or-destroyed>";
        }

        return $"{Sanitize(instance.GetType().FullName)}:{Sanitize(instance.name)}#" +
            instance.GetInstanceID().ToString(CultureInfo.InvariantCulture);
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
            PropertyInfo? owner,
            PropertyInfo? wheel,
            PropertyInfo? globalFallback)
        {
            Owner = owner;
            Wheel = wheel;
            GlobalFallback = globalFallback;
        }

        internal PropertyInfo? Owner { get; }
        internal PropertyInfo? Wheel { get; }
        internal PropertyInfo? GlobalFallback { get; }
        internal bool IsUsable => Owner != null && Wheel != null && GlobalFallback != null;
    }
}
