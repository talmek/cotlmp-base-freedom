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
/// Finalizes locally positioned follower wheels without allowing the stock centered hide tween to
/// reach a rendered frame.
///
/// The last visible pose is sampled after the owner layout has run. Closing is intercepted at the
/// earliest available Hide / OnHideStarted edge, hidden immediately, and then enforced again in
/// Canvas.willRenderCanvases. The original lifecycle still runs, so callbacks and pooled UI cleanup
/// remain stock-owned.
///
/// The controller also deduplicates repeated cancel edges and treats close-grace-only sessions as
/// non-blocking. Per-frame snapshots are value types and are updated in place to avoid sustained GC
/// pressure while two follower wheels are open.
/// </summary>
internal sealed class FollowerWheelCloseLayoutRetentionController : IDisposable
{
    private const string WheelTypeName =
        "Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController";
    private const float DuplicateCancelWindowSeconds = 0.65f;
    private const float MaximumFinalizationSeconds = 2.0f;
    private const float SnapshotRetentionSeconds = 8.0f;
    private const int MaximumConcurrentLocalSessions = 2;
    private const int PriorityFirst = 1000;
    private const int PriorityLast = 0;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly Vector3 HiddenScale = new(0.0f, 0.0f, 1.0f);

    private static FollowerWheelCloseLayoutRetentionController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, WheelSnapshot> _visibleSnapshots = new();
    private readonly Dictionary<int, ClosingWheel> _closingWheels = new();
    private readonly Dictionary<int, CancelState> _cancelStates = new();
    private readonly Dictionary<Type, SessionContract> _sessionContracts = new();
    private readonly List<int> _staleIds = new();

    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;
    private MethodInfo? _differentSessionGuardMethod;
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
        _differentSessionGuardMethod = controllerType.GetMethod(
            "TryGetDifferentActiveSession",
            InstanceFlags);

        Type? wheelType = AccessTools.TypeByName(WheelTypeName);
        MethodInfo? hideStarted = wheelType == null
            ? null
            : FindMethodInHierarchy(wheelType, "OnHideStarted", 0);
        MethodInfo? hide = wheelType == null
            ? null
            : FindMethodInHierarchy(wheelType, "Hide", 1);
        MethodInfo? cancel = wheelType == null
            ? null
            : FindMethodInHierarchy(wheelType, "OnCancelButtonInput", 0);

        if (_interactionControllerActiveField == null ||
            _interactionSessionsField == null ||
            _differentSessionGuardMethod == null ||
            hideStarted == null ||
            cancel == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-FINALIZE] START_FAILED reason=contract-missing " +
                "behavior=stock-close-and-cancel");
            return;
        }

        _active = this;

        bool cancelPatched = Patch(
            cancel,
            nameof(WheelCancelPrefix),
            PriorityFirst,
            null,
            PriorityLast);

        bool hideStartedPatched = Patch(
            hideStarted,
            nameof(WheelHideStartedPrefix),
            PriorityFirst,
            nameof(WheelHideStartedPostfix),
            PriorityLast);

        bool hideEntryPatched = hide == null || ReferenceEquals(hide, hideStarted) || Patch(
            hide,
            nameof(WheelHideEntryPrefix),
            PriorityFirst,
            nameof(WheelHideEntryPostfix),
            PriorityLast);

        bool guardPatched = Patch(
            _differentSessionGuardMethod,
            nameof(DifferentSessionGuardPrefix),
            PriorityFirst,
            null,
            PriorityLast);

        _started = cancelPatched && hideStartedPatched && guardPatched;
        if (!_started)
        {
            _active = null;
            _log.LogWarning(
                "[BF-FOLLOWER-FINALIZE] START_FAILED reason=essential-patch-failed " +
                "behavior=stock-close-and-cancel");
            return;
        }

        Canvas.willRenderCanvases += OnWillRenderCanvases;

        _log.LogInfo(
            "[BF-FOLLOWER-FINALIZE] STARTED " +
            "visual=pre-hide-plus-last-render-guard " +
            "renderGuard=will-render-canvases " +
            "hideEntry=" + (hideEntryPatched ? "patched" : "fallback-on-hide-started") + " " +
            "cancel=per-wheel-edge-deduplicated " +
            "snapshots=value-type-in-place closingSessions=nonblocking timeout=2s");
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        CleanupClosingWheels();
        TrimCancelStates();
        TrimSnapshots();
    }

    public void Dispose()
    {
        Canvas.willRenderCanvases -= OnWillRenderCanvases;

        foreach (ClosingWheel closing in _closingWheels.Values)
        {
            RestoreScaleSafely(closing);
        }

        _visibleSnapshots.Clear();
        _closingWheels.Clear();
        _cancelStates.Clear();
        _sessionContracts.Clear();
        _staleIds.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-FINALIZE] STOPPED");
    }

    private void OnWillRenderCanvases()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        // The owner layout controller subscribes before this controller. Therefore this callback
        // samples the final visible owner-relative pose first, then wins the final write for wheels
        // that entered their stock hide lifecycle during the current frame.
        CaptureVisibleSnapshots();
        EnforceAllClosingWheelsHidden();
    }

    private static bool WheelCancelPrefix(object __instance)
    {
        FollowerWheelCloseLayoutRetentionController? active = _active;
        return active == null || active.TryBeginCancel(__instance);
    }

    private static void WheelHideEntryPrefix(object __instance)
    {
        _active?.BeginVisualClose(__instance, "hide-prefix");
    }

    private static void WheelHideEntryPostfix(object __instance)
    {
        _active?.EnforceHiddenByWheel(__instance);
    }

    private static void WheelHideStartedPrefix(object __instance)
    {
        _active?.BeginVisualClose(__instance, "hide-started-prefix");
    }

    private static void WheelHideStartedPostfix(object __instance)
    {
        _active?.EnforceHiddenByWheel(__instance);
    }

    private static bool DifferentSessionGuardPrefix(
        object[] __args,
        ref bool __result)
    {
        FollowerWheelCloseLayoutRetentionController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        object? excludedInteraction = __args.Length > 0 ? __args[0] : null;
        int ignoredClosingSessions;
        int blockingSessions = active.CountBlockingSessions(
            excludedInteraction,
            out ignoredClosingSessions);

        if (blockingSessions >= MaximumConcurrentLocalSessions)
        {
            return true;
        }

        if (__args.Length > 1)
        {
            __args[1] = null;
        }

        __result = false;

        if (ignoredClosingSessions > 0)
        {
            active._log.LogInfo(
                "[BF-FOLLOWER-FINALIZE] CLOSING_SESSION_IGNORED count=" +
                ignoredClosingSessions.ToString(CultureInfo.InvariantCulture) +
                " blocking=" +
                blockingSessions.ToString(CultureInfo.InvariantCulture));
        }

        return false;
    }

    private bool TryBeginCancel(object wheel)
    {
        if (!_started ||
            !_config.IndependentFollowerInteractionsEnabled.Value ||
            !IsManagedLocalWheel(wheel))
        {
            return true;
        }

        int wheelId = GetObjectId(wheel);
        if (wheelId == 0)
        {
            return true;
        }

        float now = Time.unscaledTime;
        if (_cancelStates.TryGetValue(wheelId, out CancelState? state))
        {
            bool duplicate = state.Closing ||
                now - state.IssuedAt < DuplicateCancelWindowSeconds;
            if (duplicate)
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-FINALIZE] CANCEL_DUPLICATE_SUPPRESSED wheel=" +
                    FormatUnityObject(wheel) +
                    " closing=" + BoolText(state.Closing));
                return false;
            }
        }

        _cancelStates[wheelId] = new CancelState(wheel, now);
        return true;
    }

    private void BeginVisualClose(object wheel, string phase)
    {
        if (!_started ||
            !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        int wheelId = GetObjectId(wheel);
        if (wheelId == 0)
        {
            return;
        }

        if (_closingWheels.TryGetValue(wheelId, out ClosingWheel? existing))
        {
            EnforceHidden(existing);
            return;
        }

        if (!IsManagedLocalWheel(wheel))
        {
            return;
        }

        RectTransform? rect = ResolveWheelRectTransform(wheel);
        if (rect == null)
        {
            return;
        }

        bool cached = _visibleSnapshots.TryGetValue(wheelId, out WheelSnapshot snapshot);
        Vector3 position = cached ? snapshot.Position : rect.position;
        Vector3 restoreScale = cached ? snapshot.Scale : rect.localScale;

        if (_cancelStates.TryGetValue(wheelId, out CancelState? cancelState))
        {
            cancelState.Closing = true;
        }
        else
        {
            _cancelStates[wheelId] = new CancelState(wheel, Time.unscaledTime)
            {
                Closing = true
            };
        }

        ClosingWheel closing = new(
            wheel,
            rect,
            position,
            restoreScale,
            Time.unscaledTime,
            cached ? "last-render" : "direct-fallback");

        _closingWheels[wheelId] = closing;
        EnforceHidden(closing);

        _log.LogInfo(
            "[BF-FOLLOWER-FINALIZE] HIDDEN wheel=" +
            FormatUnityObject(wheel) +
            " position=" + FormatVector(position) +
            " source=" + closing.Source +
            " phase=" + phase);
    }

    private void EnforceHiddenByWheel(object wheel)
    {
        int wheelId = GetObjectId(wheel);
        if (wheelId != 0 &&
            _closingWheels.TryGetValue(wheelId, out ClosingWheel? closing))
        {
            EnforceHidden(closing);
        }
    }

    private void EnforceAllClosingWheelsHidden()
    {
        if (_closingWheels.Count == 0)
        {
            return;
        }

        foreach (ClosingWheel closing in _closingWheels.Values)
        {
            EnforceHidden(closing);
        }
    }

    private void EnforceHidden(ClosingWheel closing)
    {
        try
        {
            if (closing.Rect == null)
            {
                return;
            }

            closing.Rect.position = closing.LastRenderedPosition;
            closing.Rect.localScale = HiddenScale;
        }
        catch (Exception exception)
        {
            if (string.IsNullOrEmpty(closing.ReleaseReason))
            {
                closing.ReleaseReason =
                    "visual-write-failed:" + Sanitize(Unwrap(exception).Message);
            }
        }
    }

    private void CaptureVisibleSnapshots()
    {
        object? sessionsObject = GetSessionsObject();
        if (sessionsObject == null)
        {
            return;
        }

        float now = Time.unscaledTime;
        foreach (object? session in EnumerateSessions(sessionsObject))
        {
            if (session == null)
            {
                continue;
            }

            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable || contract.GlobalFallback.GetValue(session) is true)
            {
                continue;
            }

            object? wheel = contract.Wheel.GetValue(session);
            int wheelId = GetObjectId(wheel);
            if (wheelId == 0 ||
                _closingWheels.ContainsKey(wheelId) ||
                wheel is not Component component ||
                !component.gameObject.activeInHierarchy)
            {
                continue;
            }

            RectTransform? rect = ResolveWheelRectTransform(wheel!);
            if (rect == null || IsApproximatelyHidden(rect.localScale))
            {
                continue;
            }

            _visibleSnapshots[wheelId] = new WheelSnapshot(
                rect.position,
                rect.localScale,
                now);
        }
    }

    private void CleanupClosingWheels()
    {
        if (_closingWheels.Count == 0)
        {
            return;
        }

        _staleIds.Clear();
        foreach (KeyValuePair<int, ClosingWheel> pair in _closingWheels)
        {
            ClosingWheel closing = pair.Value;
            string? releaseReason = string.IsNullOrEmpty(closing.ReleaseReason)
                ? GetReleaseReason(closing)
                : closing.ReleaseReason;

            if (releaseReason == null)
            {
                continue;
            }

            closing.ReleaseReason = releaseReason;
            _staleIds.Add(pair.Key);
        }

        for (int index = 0; index < _staleIds.Count; index++)
        {
            int wheelId = _staleIds[index];
            if (!_closingWheels.TryGetValue(wheelId, out ClosingWheel? closing))
            {
                continue;
            }

            if (string.Equals(closing.ReleaseReason, "timeout", StringComparison.Ordinal))
            {
                ForceInactiveSafely(closing.Wheel);
            }

            RestoreScaleSafely(closing);
            _closingWheels.Remove(wheelId);
            _visibleSnapshots.Remove(wheelId);
            _cancelStates.Remove(wheelId);

            _log.LogInfo(
                "[BF-FOLLOWER-FINALIZE] RELEASED wheelId=" +
                wheelId.ToString(CultureInfo.InvariantCulture) +
                " reason=" + Sanitize(closing.ReleaseReason));
        }
    }

    private void TrimCancelStates()
    {
        if (_cancelStates.Count == 0)
        {
            return;
        }

        float now = Time.unscaledTime;
        _staleIds.Clear();

        foreach (KeyValuePair<int, CancelState> pair in _cancelStates)
        {
            CancelState state = pair.Value;
            if (_closingWheels.ContainsKey(pair.Key))
            {
                continue;
            }

            if (!IsUnityObjectAlive(state.Wheel) ||
                now - state.IssuedAt >= DuplicateCancelWindowSeconds)
            {
                _staleIds.Add(pair.Key);
            }
        }

        for (int index = 0; index < _staleIds.Count; index++)
        {
            _cancelStates.Remove(_staleIds[index]);
        }
    }

    private void TrimSnapshots()
    {
        if (_visibleSnapshots.Count == 0)
        {
            return;
        }

        float now = Time.unscaledTime;
        _staleIds.Clear();

        foreach (KeyValuePair<int, WheelSnapshot> pair in _visibleSnapshots)
        {
            if (!_closingWheels.ContainsKey(pair.Key) &&
                now - pair.Value.CapturedAt >= SnapshotRetentionSeconds)
            {
                _staleIds.Add(pair.Key);
            }
        }

        for (int index = 0; index < _staleIds.Count; index++)
        {
            _visibleSnapshots.Remove(_staleIds[index]);
        }
    }

    private int CountBlockingSessions(
        object? excludedInteraction,
        out int ignoredClosingSessions)
    {
        ignoredClosingSessions = 0;
        object? sessionsObject = GetSessionsObject();
        if (sessionsObject == null)
        {
            return 0;
        }

        int excludedId = GetObjectId(excludedInteraction);
        int blocking = 0;

        foreach (object? session in EnumerateSessions(sessionsObject))
        {
            if (session == null)
            {
                continue;
            }

            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable || contract.GlobalFallback.GetValue(session) is true)
            {
                continue;
            }

            object? interaction = contract.Interaction.GetValue(session);
            int interactionId = GetObjectId(interaction);
            if (interactionId == 0 ||
                (excludedId != 0 && excludedId == interactionId))
            {
                continue;
            }

            object? wheel = contract.Wheel.GetValue(session);
            bool wheelActive = wheel is Component component &&
                component.gameObject.activeInHierarchy;
            bool localConversation = contract.LocalConversation.GetValue(session) is true;
            float closingSince = ReadSingle(contract.ClosingSince.GetValue(session));

            if (wheelActive || localConversation || closingSince <= 0.0f)
            {
                blocking++;
                continue;
            }

            ignoredClosingSessions++;
        }

        return blocking;
    }

    private object? GetSessionsObject()
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        return controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
    }

    private bool IsManagedLocalWheel(object wheel)
    {
        object? sessionsObject = GetSessionsObject();
        if (sessionsObject == null)
        {
            return false;
        }

        foreach (object? session in EnumerateSessions(sessionsObject))
        {
            if (session == null)
            {
                continue;
            }

            SessionContract contract = GetSessionContract(session.GetType());
            if (!contract.IsUsable || contract.GlobalFallback.GetValue(session) is true)
            {
                continue;
            }

            if (SameUnityObject(contract.Wheel.GetValue(session), wheel))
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
            MemberAccessor.Resolve(sessionType, "Interaction"),
            MemberAccessor.Resolve(sessionType, "Wheel"),
            MemberAccessor.Resolve(sessionType, "ClosingSince"),
            MemberAccessor.Resolve(sessionType, "LocalConversation"),
            MemberAccessor.Resolve(sessionType, "GlobalFallback"));

        _sessionContracts[sessionType] = contract;
        return contract;
    }

    private static IEnumerable<object?> EnumerateSessions(object sessionsObject)
    {
        IEnumerable values = sessionsObject is IDictionary dictionary
            ? dictionary.Values
            : sessionsObject as IEnumerable ?? Array.Empty<object>();

        foreach (object? entry in values)
        {
            yield return sessionsObject is IDictionary
                ? entry
                : ReadDictionaryEntryValue(entry);
        }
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

    private static string? GetReleaseReason(ClosingWheel closing)
    {
        if (!IsUnityObjectAlive(closing.Wheel))
        {
            return "destroyed";
        }

        if (closing.Wheel is Component component &&
            !component.gameObject.activeInHierarchy)
        {
            return "inactive";
        }

        return Time.unscaledTime - closing.StartedAt >= MaximumFinalizationSeconds
            ? "timeout"
            : null;
    }

    private static void RestoreScaleSafely(ClosingWheel closing)
    {
        try
        {
            if (closing.Rect != null)
            {
                closing.Rect.localScale = closing.RestoreScale;
            }
        }
        catch
        {
        }
    }

    private static void ForceInactiveSafely(object wheel)
    {
        try
        {
            if (wheel is not Component component || component.gameObject == null)
            {
                return;
            }

            MethodInfo? setActive = component.gameObject.GetType().GetMethod(
                "SetActive",
                InstanceFlags,
                binder: null,
                types: new[] { typeof(bool) },
                modifiers: null);
            setActive?.Invoke(component.gameObject, new object[] { false });
        }
        catch
        {
        }
    }

    private bool Patch(
        MethodBase original,
        string? prefixName,
        int prefixPriority,
        string? postfixName,
        int postfixPriority)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerWheelCloseLayoutRetentionController),
                    prefixName)
                {
                    priority = prefixPriority
                };

            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerWheelCloseLayoutRetentionController),
                    postfixName)
                {
                    priority = postfixPriority
                };

            _harmony.Patch(original, prefix, postfix);
            return true;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-FINALIZE] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
            return false;
        }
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

    private static bool IsUnityObjectAlive(object? value)
    {
        return value is UnityEngine.Object unityObject && unityObject != null;
    }

    private static float ReadSingle(object? value)
    {
        try
        {
            return value == null
                ? 0.0f
                : Convert.ToSingle(value, CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0.0f;
        }
    }

    private static bool IsApproximatelyHidden(Vector3 scale)
    {
        return Math.Abs(scale.x) < 0.001f &&
            Math.Abs(scale.y) < 0.001f;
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

    private readonly struct WheelSnapshot
    {
        internal WheelSnapshot(
            Vector3 position,
            Vector3 scale,
            float capturedAt)
        {
            Position = position;
            Scale = scale;
            CapturedAt = capturedAt;
        }

        internal Vector3 Position { get; }
        internal Vector3 Scale { get; }
        internal float CapturedAt { get; }
    }

    private sealed class ClosingWheel
    {
        internal ClosingWheel(
            object wheel,
            RectTransform rect,
            Vector3 lastRenderedPosition,
            Vector3 restoreScale,
            float startedAt,
            string source)
        {
            Wheel = wheel;
            Rect = rect;
            LastRenderedPosition = lastRenderedPosition;
            RestoreScale = restoreScale;
            StartedAt = startedAt;
            Source = source;
        }

        internal object Wheel { get; }
        internal RectTransform Rect { get; }
        internal Vector3 LastRenderedPosition { get; }
        internal Vector3 RestoreScale { get; }
        internal float StartedAt { get; }
        internal string Source { get; }
        internal string ReleaseReason { get; set; } = string.Empty;
    }

    private sealed class CancelState
    {
        internal CancelState(object wheel, float issuedAt)
        {
            Wheel = wheel;
            IssuedAt = issuedAt;
        }

        internal object Wheel { get; }
        internal float IssuedAt { get; }
        internal bool Closing { get; set; }
    }

    private sealed class SessionContract
    {
        internal SessionContract(
            MemberAccessor interaction,
            MemberAccessor wheel,
            MemberAccessor closingSince,
            MemberAccessor localConversation,
            MemberAccessor globalFallback)
        {
            Interaction = interaction;
            Wheel = wheel;
            ClosingSince = closingSince;
            LocalConversation = localConversation;
            GlobalFallback = globalFallback;
        }

        internal MemberAccessor Interaction { get; }
        internal MemberAccessor Wheel { get; }
        internal MemberAccessor ClosingSince { get; }
        internal MemberAccessor LocalConversation { get; }
        internal MemberAccessor GlobalFallback { get; }

        internal bool IsUsable =>
            Interaction.IsUsable &&
            Wheel.IsUsable &&
            ClosingSince.IsUsable &&
            LocalConversation.IsUsable &&
            GlobalFallback.IsUsable;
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
