using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Keeps a locally positioned follower wheel anchored to its owner while the stock hide animation
/// is still rendering. The original interaction controller clears the session at OnHideStarted;
/// without this retention layer the stock animation briefly falls back to the centered layout.
/// </summary>
internal sealed class FollowerWheelCloseLayoutRetentionController : IDisposable
{
    private const string WheelTypeName =
        "Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController";
    private const float MaximumRetentionSeconds = 2.0f;
    private const int PriorityFirst = 900;
    private const int PriorityLast = 0;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FollowerWheelCloseLayoutRetentionController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, ClosingWheel> _closingWheels = new();
    private readonly Dictionary<Type, SessionContract> _sessionContracts = new();
    private readonly List<int> _staleWheelIds = new();

    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;
    private bool _started;

    internal FollowerWheelCloseLayoutRetentionController(
        Harmony harmony,
        ManualLogSource log,
        PluginConfig config)
    {
        _harmony = harmony;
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
        _interactionControllerActiveField = controllerType.GetField("_active", StaticFlags);
        _interactionSessionsField = controllerType.GetField("_sessions", InstanceFlags);

        Type? wheelType = AccessTools.TypeByName(WheelTypeName);
        MethodInfo? hideStarted = wheelType == null
            ? null
            : FindMethodInHierarchy(wheelType, "OnHideStarted", 0);

        if (_interactionControllerActiveField == null ||
            _interactionSessionsField == null ||
            hideStarted == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-LAYOUT-CLOSE] START_FAILED reason=contract-missing " +
                "behavior=stock-close-animation");
            return;
        }

        try
        {
            HarmonyMethod prefix = new(
                typeof(FollowerWheelCloseLayoutRetentionController),
                nameof(WheelHidePrefix))
            {
                priority = PriorityFirst
            };

            HarmonyMethod postfix = new(
                typeof(FollowerWheelCloseLayoutRetentionController),
                nameof(WheelHidePostfix))
            {
                priority = PriorityLast
            };

            _harmony.Patch(hideStarted, prefix, postfix);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-LAYOUT-CLOSE] START_FAILED reason=patch-failed error=" +
                Sanitize(Unwrap(exception).Message));
            return;
        }

        Canvas.willRenderCanvases += OnWillRenderCanvases;
        _active = this;
        _started = true;

        _log.LogInfo(
            "[BF-FOLLOWER-LAYOUT-CLOSE] STARTED mode=position-retained-until-hidden " +
            "scale=restored-once-at-hide-start timeout=2s");
    }

    internal void Tick()
    {
        ApplyClosingPositions();
    }

    public void Dispose()
    {
        Canvas.willRenderCanvases -= OnWillRenderCanvases;
        _closingWheels.Clear();
        _sessionContracts.Clear();
        _staleWheelIds.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-LAYOUT-CLOSE] STOPPED");
    }

    private void OnWillRenderCanvases()
    {
        ApplyClosingPositions();
    }

    private static void WheelHidePrefix(object __instance, out HideState __state)
    {
        __state = _active?.CaptureHideState(__instance) ?? HideState.Empty;
    }

    private static void WheelHidePostfix(HideState __state)
    {
        _active?.RegisterClosingWheel(__state);
    }

    private HideState CaptureHideState(object wheel)
    {
        if (!_started ||
            !_config.IndependentFollowerInteractionsEnabled.Value ||
            !IsManagedLocalWheel(wheel))
        {
            return HideState.Empty;
        }

        RectTransform? rect = ResolveWheelRectTransform(wheel);
        if (rect == null)
        {
            return HideState.Empty;
        }

        int wheelId = GetObjectId(wheel);
        return wheelId == 0
            ? HideState.Empty
            : new HideState(wheel, rect, rect.position, rect.localScale, wheelId);
    }

    private void RegisterClosingWheel(HideState state)
    {
        if (!state.Active || state.Rect == null)
        {
            return;
        }

        try
        {
            // ClearWheel restores the stock scale in another postfix. Reapply the local scale once so
            // the original hide tween starts from the visible size, then let the tween animate it.
            state.Rect.position = state.ScreenPosition;
            state.Rect.localScale = state.LocalScale;

            _closingWheels[state.WheelId] = new ClosingWheel(
                state.Wheel,
                state.Rect,
                state.ScreenPosition,
                Time.unscaledTime);

            _log.LogInfo(
                "[BF-FOLLOWER-LAYOUT-CLOSE] PINNED wheel=" +
                FormatUnityObject(state.Wheel) +
                " position=" + FormatVector(state.ScreenPosition));
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-LAYOUT-CLOSE] PIN_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private void ApplyClosingPositions()
    {
        if (!_started || _closingWheels.Count == 0)
        {
            return;
        }

        _staleWheelIds.Clear();
        foreach (KeyValuePair<int, ClosingWheel> pair in _closingWheels)
        {
            ClosingWheel closing = pair.Value;
            string? releaseReason = GetReleaseReason(closing);
            if (releaseReason != null)
            {
                _staleWheelIds.Add(pair.Key);
                closing.ReleaseReason = releaseReason;
                continue;
            }

            try
            {
                // Only position is pinned per frame. Scale/alpha remain under the stock hide tween.
                closing.Rect.position = closing.ScreenPosition;
            }
            catch (Exception exception)
            {
                _staleWheelIds.Add(pair.Key);
                closing.ReleaseReason = "position-failed:" + Sanitize(Unwrap(exception).Message);
            }
        }

        for (int index = 0; index < _staleWheelIds.Count; index++)
        {
            int wheelId = _staleWheelIds[index];
            if (!_closingWheels.TryGetValue(wheelId, out ClosingWheel? closing))
            {
                continue;
            }

            _closingWheels.Remove(wheelId);
            _log.LogInfo(
                "[BF-FOLLOWER-LAYOUT-CLOSE] RELEASED wheelId=" +
                wheelId.ToString(CultureInfo.InvariantCulture) +
                " reason=" + Sanitize(closing.ReleaseReason));
        }
    }

    private static string? GetReleaseReason(ClosingWheel closing)
    {
        if (closing.Wheel is not UnityEngine.Object unityWheel || unityWheel == null)
        {
            return "destroyed";
        }

        if (closing.Wheel is Component component &&
            !component.gameObject.activeInHierarchy)
        {
            return "inactive";
        }

        return Time.unscaledTime - closing.StartedAt >= MaximumRetentionSeconds
            ? "timeout"
            : null;
    }

    private bool IsManagedLocalWheel(object wheel)
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return false;
        }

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

            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable || contract.GlobalFallback.GetValue(session) is true)
            {
                continue;
            }

            object? candidateWheel = contract.Wheel.GetValue(session);
            if (SameUnityObject(candidateWheel, wheel))
            {
                return true;
            }
        }

        return false;
    }

    private SessionContract GetSessionContract(Type sessionType)
    {
        if (_sessionContracts.TryGetValue(sessionType, out SessionContract? cached))
        {
            return cached;
        }

        SessionContract contract = new(
            MemberAccessor.Resolve(sessionType, "Wheel"),
            MemberAccessor.Resolve(sessionType, "GlobalFallback"));
        _sessionContracts[sessionType] = contract;
        return contract;
    }

    private static RectTransform? ResolveWheelRectTransform(object wheel)
    {
        if (wheel is Component component && component.transform is RectTransform directRect)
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

    private static MethodInfo? FindMethodInHierarchy(
        Type type,
        string methodName,
        int parameterCount)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            foreach (MethodInfo method in current.GetMethods(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (string.Equals(method.Name, methodName, StringComparison.Ordinal) &&
                    method.GetParameters().Length == parameterCount)
                {
                    return method;
                }
            }
        }

        return null;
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

    private static bool SameUnityObject(object? left, object? right)
    {
        int leftId = GetObjectId(left);
        return leftId != 0 && leftId == GetObjectId(right);
    }

    private static int GetObjectId(object? value)
    {
        return value is UnityEngine.Object unityObject && unityObject != null
            ? unityObject.GetInstanceID()
            : 0;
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

        return Sanitize(instance.GetType().FullName) + ":" +
            Sanitize(unityObject.name) + "#" +
            unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
    }

    private static string FormatVector(Vector3 value)
    {
        return value.x.ToString("0.##", CultureInfo.InvariantCulture) + "," +
            value.y.ToString("0.##", CultureInfo.InvariantCulture) + "," +
            value.z.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private sealed class ClosingWheel
    {
        internal ClosingWheel(
            object wheel,
            RectTransform rect,
            Vector3 screenPosition,
            float startedAt)
        {
            Wheel = wheel;
            Rect = rect;
            ScreenPosition = screenPosition;
            StartedAt = startedAt;
        }

        internal object Wheel { get; }
        internal RectTransform Rect { get; }
        internal Vector3 ScreenPosition { get; }
        internal float StartedAt { get; }
        internal string ReleaseReason { get; set; } = string.Empty;
    }

    private sealed class HideState
    {
        internal static HideState Empty { get; } = new();

        private HideState()
        {
            Wheel = null!;
            Rect = null!;
        }

        internal HideState(
            object wheel,
            RectTransform rect,
            Vector3 screenPosition,
            Vector3 localScale,
            int wheelId)
        {
            Active = true;
            Wheel = wheel;
            Rect = rect;
            ScreenPosition = screenPosition;
            LocalScale = localScale;
            WheelId = wheelId;
        }

        internal bool Active { get; }
        internal object Wheel { get; }
        internal RectTransform Rect { get; }
        internal Vector3 ScreenPosition { get; }
        internal Vector3 LocalScale { get; }
        internal int WheelId { get; }
    }

    private sealed class SessionContract
    {
        internal SessionContract(
            MemberAccessor wheel,
            MemberAccessor globalFallback)
        {
            Wheel = wheel;
            GlobalFallback = globalFallback;
        }

        internal MemberAccessor Wheel { get; }
        internal MemberAccessor GlobalFallback { get; }
        internal bool IsUsable => Wheel.IsUsable && GlobalFallback.IsUsable;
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
