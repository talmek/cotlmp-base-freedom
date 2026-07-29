using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

internal sealed class FollowerInteractionConcurrencyController : IDisposable
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    [ThreadStatic]
    private static bool _replayingNavigator;

    [ThreadStatic]
    private static object? _currentNavigationSession;

    private static FollowerInteractionConcurrencyController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, NavigatorSnapshot> _navigatorStates = new();
    private readonly Dictionary<Type, SessionContract> _sessionContracts = new();
    private readonly List<SessionView> _activeSessions = new(4);
    private readonly List<int> _staleWheelIds = new(4);
    private readonly List<MethodBase> _patchedMethods = new();

    private FieldInfo? _controllerActiveField;
    private FieldInfo? _sessionsField;
    private MethodInfo? _navigatorUpdateMethod;
    private PropertyInfo? _navigatorInstanceProperty;
    private PropertyInfo? _navigatorOwnerProperty;
    private FieldInfo? _navigatorOwnerField;
    private FieldInfo? _currentSelectableField;
    private FieldInfo? _recentMoveVectorField;
    private FieldInfo? _previousMouseInputField;
    private FieldInfo? _selectionDelayField;
    private FieldInfo? _buttonDownDelayField;
    private FieldInfo? _navigationHoldField;
    private FieldInfo? _consecutiveHoldField;
    private FieldInfo? _onCancelDownField;
    private MethodInfo? _navigateToNewMethod;
    private object? _pendingCommandSession;
    private bool _started;
    private bool _multiplexing;
    private bool _warnedReplayFailure;

    internal FollowerInteractionConcurrencyController(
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
        _controllerActiveField = controllerType.GetField("_active", StaticFlags);
        _sessionsField = controllerType.GetField("_sessions", InstanceFlags);

        Type? navigatorType = AccessTools.TypeByName("src.UINavigator.UINavigatorNew");
        if (_controllerActiveField == null || _sessionsField == null || navigatorType == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-CONCURRENCY] START_FAILED reason=controller-or-navigator-contract-missing");
            return;
        }

        _navigatorInstanceProperty = FindStaticPropertyInHierarchy(navigatorType, "Instance");
        _navigatorOwnerProperty = FindPropertyInHierarchy(navigatorType, "AllowInputOnlyFromPlayer");
        _navigatorOwnerField = FindFieldInHierarchy(navigatorType, "_allowInputOnlyFromPlayer");
        _navigatorUpdateMethod = FindMethodInHierarchy(navigatorType, "Update", 0);
        _navigateToNewMethod = FindMethodInHierarchy(navigatorType, "NavigateToNew", 1);
        _currentSelectableField = FindFieldInHierarchy(navigatorType, "_currentSelectable");
        _recentMoveVectorField = FindFieldInHierarchy(navigatorType, "_recentMoveVector");
        _previousMouseInputField = FindFieldInHierarchy(navigatorType, "_previousMouseInput");
        _selectionDelayField = FindFieldInHierarchy(navigatorType, "_selectionDelay");
        _buttonDownDelayField = FindFieldInHierarchy(navigatorType, "_buttonDownDelay");
        _navigationHoldField = FindFieldInHierarchy(navigatorType, "_navigationHold");
        _consecutiveHoldField = FindFieldInHierarchy(navigatorType, "_consecutiveHold");
        _onCancelDownField = FindFieldInHierarchy(navigatorType, "OnCancelDown");

        if (_navigatorInstanceProperty == null ||
            _navigatorUpdateMethod == null ||
            _currentSelectableField == null ||
            _selectionDelayField == null ||
            _buttonDownDelayField == null ||
            _navigationHoldField == null ||
            _consecutiveHoldField == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-CONCURRENCY] START_FAILED reason=navigator-state-contract-missing");
            return;
        }

        PatchPrivateControllerGuard(controllerType);
        PatchOriginResolver(controllerType);
        PatchNavigatorUpdate();
        PatchCommandLifetime();

        _active = this;
        _started = _patchedMethods.Count > 0;
        _log.LogInfo(
            $"[BF-FOLLOWER-CONCURRENCY] STARTED patched={_patchedMethods.Count.ToString(CultureInfo.InvariantCulture)} " +
            "mode=per-owner-radial-time-slicing maxOwners=2 secondFollower=enabled");
    }

    public void Dispose()
    {
        _navigatorStates.Clear();
        _sessionContracts.Clear();
        _activeSessions.Clear();
        _staleWheelIds.Clear();
        _patchedMethods.Clear();
        _pendingCommandSession = null;
        _multiplexing = false;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-CONCURRENCY] STOPPED");
    }

    private void PatchPrivateControllerGuard(Type controllerType)
    {
        MethodInfo? method = controllerType.GetMethod(
            "TryGetDifferentActiveSession",
            InstanceFlags);
        if (method == null)
        {
            LogPatchFailure("second-session-guard-missing");
            return;
        }

        Patch(
            method,
            typeof(FollowerInteractionConcurrencyController),
            nameof(AllowSecondSessionPrefix),
            null,
            null);
    }

    private void PatchOriginResolver(Type controllerType)
    {
        MethodInfo? method = controllerType.GetMethod(
            "TryResolveOriginSession",
            InstanceFlags);
        if (method == null)
        {
            LogPatchFailure("origin-resolver-missing");
            return;
        }

        Patch(
            method,
            typeof(FollowerInteractionConcurrencyController),
            nameof(ResolveOriginPrefix),
            null,
            null);
    }

    private void PatchNavigatorUpdate()
    {
        Patch(
            _navigatorUpdateMethod!,
            typeof(FollowerInteractionConcurrencyController),
            nameof(NavigatorUpdatePrefix),
            nameof(NavigatorUpdatePostfix),
            null);
    }

    private void PatchCommandLifetime()
    {
        Type? interactionType = AccessTools.TypeByName("interaction_FollowerInteraction");
        if (interactionType == null)
        {
            LogPatchFailure("interaction-type-missing");
            return;
        }

        MethodInfo? finalized = interactionType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnFollowerCommandFinalized", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        if (finalized != null)
        {
            Patch(
                finalized,
                typeof(FollowerInteractionConcurrencyController),
                nameof(CommandOriginPrefix),
                null,
                null);
        }

        foreach (MethodInfo close in interactionType
                     .GetMethods(InstanceFlags)
                     .Where(method => string.Equals(method.Name, "Close", StringComparison.Ordinal)))
        {
            Patch(
                close,
                typeof(FollowerInteractionConcurrencyController),
                null,
                nameof(CommandClosePostfix),
                null);
        }
    }

    private static bool AllowSecondSessionPrefix(object[] __args, ref bool __result)
    {
        FollowerInteractionConcurrencyController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        if (__args.Length > 1)
        {
            __args[1] = null;
        }

        __result = false;
        return false;
    }

    private static bool ResolveOriginPrefix(object[] __args, ref bool __result)
    {
        FollowerInteractionConcurrencyController? active = _active;
        object? session = _currentNavigationSession ?? active?._pendingCommandSession;
        if (active == null || session == null)
        {
            return true;
        }

        if (__args.Length > 0)
        {
            __args[0] = session;
        }

        __result = true;
        return false;
    }

    private static bool NavigatorUpdatePrefix(object __instance)
    {
        FollowerInteractionConcurrencyController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value ||
            _replayingNavigator)
        {
            return true;
        }

        active.CollectActiveSessions();
        if (active._activeSessions.Count < 2)
        {
            active.ExitMultiplexing();
            return true;
        }

        active.ProcessMultiplexFrame(__instance);
        return false;
    }

    private static void NavigatorUpdatePostfix(object __instance)
    {
        FollowerInteractionConcurrencyController? active = _active;
        if (active == null || _replayingNavigator || !active._started)
        {
            return;
        }

        active.CollectActiveSessions();
        if (active._activeSessions.Count == 1)
        {
            SessionView session = active._activeSessions[0];
            active._navigatorStates[session.WheelId] = active.CaptureNavigator(__instance);
        }
    }

    private static void CommandOriginPrefix(object __instance)
    {
        FollowerInteractionConcurrencyController? active = _active;
        if (active == null)
        {
            return;
        }

        active._pendingCommandSession = active.FindSessionByInteraction(__instance);
    }

    private static void CommandClosePostfix(object __instance)
    {
        FollowerInteractionConcurrencyController? active = _active;
        if (active == null || active._pendingCommandSession == null)
        {
            return;
        }

        object? interaction = active.ReadSessionMember(
            active._pendingCommandSession,
            "Interaction");
        if (ReferenceEquals(interaction, __instance))
        {
            active._pendingCommandSession = null;
        }
    }

    private void ProcessMultiplexFrame(object navigator)
    {
        NavigatorSnapshot globalSnapshot = CaptureNavigator(navigator);
        object? previousOwner = ReadNavigatorOwner(navigator);
        Delegate? originalCancel = _onCancelDownField?.GetValue(navigator) as Delegate;

        if (!_multiplexing)
        {
            _multiplexing = true;
            _log.LogInfo(
                $"[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_ENTER owners={_activeSessions.Count.ToString(CultureInfo.InvariantCulture)}");
        }

        try
        {
            for (int index = 0; index < _activeSessions.Count; index++)
            {
                SessionView session = _activeSessions[index];
                NavigatorSnapshot state = GetOrCreateNavigatorState(navigator, session);
                RestoreNavigator(navigator, state);
                EnsureSelectableBelongsToWheel(navigator, session);
                SetNavigatorOwner(navigator, session.Owner);
                SetFilteredCancelDelegate(navigator, originalCancel, session.Wheel);

                _currentNavigationSession = session.Session;
                _replayingNavigator = true;
                try
                {
                    _navigatorUpdateMethod!.Invoke(navigator, null);
                }
                finally
                {
                    _replayingNavigator = false;
                    _currentNavigationSession = null;
                }

                _navigatorStates[session.WheelId] = CaptureNavigator(navigator);
            }

            _warnedReplayFailure = false;
        }
        catch (Exception exception)
        {
            if (!_warnedReplayFailure)
            {
                _warnedReplayFailure = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_FAILED error=" +
                    Sanitize(Unwrap(exception).Message) +
                    " fallback=single-global-navigator");
            }
        }
        finally
        {
            _replayingNavigator = false;
            _currentNavigationSession = null;
            RestoreNavigator(navigator, globalSnapshot);
            SetNavigatorOwner(navigator, previousOwner);
            if (_onCancelDownField != null)
            {
                _onCancelDownField.SetValue(navigator, originalCancel);
            }
        }

        RemoveStaleNavigatorStates();
    }

    private void CollectActiveSessions()
    {
        _activeSessions.Clear();

        object? controller = _controllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null ? null : _sessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return;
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
            object? owner = contract.Owner.GetValue(session);
            object? wheel = contract.Wheel.GetValue(session);
            bool globalFallback = contract.GlobalFallback.GetValue(session) is true;

            if (globalFallback ||
                owner is not UnityEngine.Object ownerObject || ownerObject == null ||
                wheel is not UnityEngine.Object wheelObject || wheelObject == null)
            {
                continue;
            }

            if (wheelObject is Component wheelComponent &&
                !wheelComponent.gameObject.activeInHierarchy)
            {
                continue;
            }

            _activeSessions.Add(new SessionView(
                session,
                owner,
                wheel,
                ownerObject.GetInstanceID(),
                wheelObject.GetInstanceID()));

            if (_activeSessions.Count >= 2)
            {
                break;
            }
        }
    }

    private object? FindSessionByInteraction(object interaction)
    {
        object? controller = _controllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null ? null : _sessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return null;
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

            object? sessionInteraction = ReadSessionMember(session, "Interaction");
            if (ReferenceEquals(sessionInteraction, interaction))
            {
                return session;
            }
        }

        return null;
    }

    private NavigatorSnapshot GetOrCreateNavigatorState(
        object navigator,
        SessionView session)
    {
        if (_navigatorStates.TryGetValue(session.WheelId, out NavigatorSnapshot? existing))
        {
            return existing;
        }

        NavigatorSnapshot snapshot = CaptureNavigator(navigator);
        _navigatorStates[session.WheelId] = snapshot;
        return snapshot;
    }

    private NavigatorSnapshot CaptureNavigator(object navigator)
    {
        return new NavigatorSnapshot(
            _currentSelectableField?.GetValue(navigator),
            _recentMoveVectorField?.GetValue(navigator),
            _previousMouseInputField?.GetValue(navigator),
            ReadSingle(_selectionDelayField, navigator),
            ReadSingle(_buttonDownDelayField, navigator),
            ReadInt32(_navigationHoldField, navigator),
            ReadInt32(_consecutiveHoldField, navigator));
    }

    private void RestoreNavigator(object navigator, NavigatorSnapshot state)
    {
        _currentSelectableField?.SetValue(navigator, state.CurrentSelectable);
        if (_recentMoveVectorField != null && state.RecentMoveVector != null)
        {
            _recentMoveVectorField.SetValue(navigator, state.RecentMoveVector);
        }
        if (_previousMouseInputField != null && state.PreviousMouseInput != null)
        {
            _previousMouseInputField.SetValue(navigator, state.PreviousMouseInput);
        }
        _selectionDelayField?.SetValue(navigator, state.SelectionDelay);
        _buttonDownDelayField?.SetValue(navigator, state.ButtonDownDelay);
        _navigationHoldField?.SetValue(navigator, state.NavigationHold);
        _consecutiveHoldField?.SetValue(navigator, state.ConsecutiveHold);
    }

    private void EnsureSelectableBelongsToWheel(object navigator, SessionView session)
    {
        object? current = _currentSelectableField?.GetValue(navigator);
        if (SelectableBelongsToWheel(current, session.Wheel))
        {
            return;
        }

        object? selectable = FindDefaultWheelSelectable(session.Wheel);
        if (selectable != null)
        {
            _navigateToNewMethod?.Invoke(navigator, new[] { selectable });
        }
    }

    private static object? FindDefaultWheelSelectable(object wheel)
    {
        object? wheelItems = ReadMemberValue(wheel, "_wheelItems");
        if (wheelItems is not IEnumerable items)
        {
            return null;
        }

        foreach (object? item in items)
        {
            if (item == null)
            {
                continue;
            }

            object? commandItem = ReadMemberValue(item, "CommandItem");
            if (commandItem != null)
            {
                return item;
            }
        }

        return null;
    }

    private void SetFilteredCancelDelegate(
        object navigator,
        Delegate? source,
        object wheel)
    {
        if (_onCancelDownField == null)
        {
            return;
        }

        Delegate? filtered = null;
        if (source != null)
        {
            foreach (Delegate handler in source.GetInvocationList())
            {
                if (TargetBelongsToWheel(handler.Target, wheel))
                {
                    filtered = Delegate.Combine(filtered, handler);
                }
            }
        }

        _onCancelDownField.SetValue(navigator, filtered);
    }

    private static bool TargetBelongsToWheel(object? target, object wheel)
    {
        if (ReferenceEquals(target, wheel))
        {
            return true;
        }

        Transform? targetTransform = ResolveTransform(target);
        Transform? wheelTransform = ResolveTransform(wheel);
        return targetTransform != null &&
            wheelTransform != null &&
            (ReferenceEquals(targetTransform, wheelTransform) ||
             targetTransform.IsChildOf(wheelTransform));
    }

    private static bool SelectableBelongsToWheel(object? selectable, object wheel)
    {
        if (selectable == null)
        {
            return false;
        }

        object? selectableComponent = ReadMemberValue(selectable, "Selectable");
        Transform? selectableTransform = ResolveTransform(selectableComponent);
        Transform? wheelTransform = ResolveTransform(wheel);
        return selectableTransform != null &&
            wheelTransform != null &&
            (ReferenceEquals(selectableTransform, wheelTransform) ||
             selectableTransform.IsChildOf(wheelTransform));
    }

    private void RemoveStaleNavigatorStates()
    {
        _staleWheelIds.Clear();
        foreach (int wheelId in _navigatorStates.Keys)
        {
            if (!_activeSessions.Any(session => session.WheelId == wheelId))
            {
                _staleWheelIds.Add(wheelId);
            }
        }

        for (int index = 0; index < _staleWheelIds.Count; index++)
        {
            _navigatorStates.Remove(_staleWheelIds[index]);
        }
    }

    private void ExitMultiplexing()
    {
        if (!_multiplexing)
        {
            return;
        }

        _multiplexing = false;
        _currentNavigationSession = null;
        _log.LogInfo("[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_EXIT");
    }

    private object? ReadNavigatorOwner(object navigator)
    {
        return _navigatorOwnerProperty?.GetValue(navigator) ??
            _navigatorOwnerField?.GetValue(navigator);
    }

    private void SetNavigatorOwner(object navigator, object? owner)
    {
        if (_navigatorOwnerProperty?.CanWrite == true)
        {
            _navigatorOwnerProperty.SetValue(navigator, owner);
        }
        else
        {
            _navigatorOwnerField?.SetValue(navigator, owner);
        }
    }

    private SessionContract GetSessionContract(Type sessionType)
    {
        if (_sessionContracts.TryGetValue(sessionType, out SessionContract? contract))
        {
            return contract;
        }

        contract = new SessionContract(
            MemberAccessor.Resolve(sessionType, "Owner"),
            MemberAccessor.Resolve(sessionType, "Wheel"),
            MemberAccessor.Resolve(sessionType, "GlobalFallback"));
        _sessionContracts[sessionType] = contract;
        return contract;
    }

    private object? ReadSessionMember(object session, string name)
    {
        return MemberAccessor.Resolve(session.GetType(), name).GetValue(session);
    }

    private void Patch(
        MethodBase original,
        Type patchType,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(patchType, prefixName);
            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(patchType, postfixName);
            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(patchType, finalizerName);

            _harmony.Patch(original, prefix, postfix, finalizer: finalizer);
            _patchedMethods.Add(original);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-CONCURRENCY] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
        }
    }

    private void LogPatchFailure(string reason)
    {
        _log.LogWarning(
            "[BF-FOLLOWER-CONCURRENCY] PATCH_FAILED reason=" + Sanitize(reason));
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

        return entry.GetType().GetProperty("Value", InstanceFlags)?.GetValue(entry);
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

    private static Transform? ResolveTransform(object? instance)
    {
        if (instance is Component component && component != null)
        {
            return component.transform;
        }

        return ReadMemberValue(instance, "transform") as Transform;
    }

    private static FieldInfo? FindFieldInHierarchy(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                name,
                InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                name,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static PropertyInfo? FindStaticPropertyInHierarchy(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                name,
                StaticFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static MethodInfo? FindMethodInHierarchy(
        Type type,
        string name,
        int parameterCount)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            MethodInfo? method = current.GetMethods(
                    InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, name, StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == parameterCount);
            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static float ReadSingle(FieldInfo? field, object instance)
    {
        object? value = field?.GetValue(instance);
        return value == null
            ? 0.0f
            : Convert.ToSingle(value, CultureInfo.InvariantCulture);
    }

    private static int ReadInt32(FieldInfo? field, object instance)
    {
        object? value = field?.GetValue(instance);
        return value == null
            ? 0
            : Convert.ToInt32(value, CultureInfo.InvariantCulture);
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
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

    private sealed class NavigatorSnapshot
    {
        internal NavigatorSnapshot(
            object? currentSelectable,
            object? recentMoveVector,
            object? previousMouseInput,
            float selectionDelay,
            float buttonDownDelay,
            int navigationHold,
            int consecutiveHold)
        {
            CurrentSelectable = currentSelectable;
            RecentMoveVector = recentMoveVector;
            PreviousMouseInput = previousMouseInput;
            SelectionDelay = selectionDelay;
            ButtonDownDelay = buttonDownDelay;
            NavigationHold = navigationHold;
            ConsecutiveHold = consecutiveHold;
        }

        internal object? CurrentSelectable { get; }
        internal object? RecentMoveVector { get; }
        internal object? PreviousMouseInput { get; }
        internal float SelectionDelay { get; }
        internal float ButtonDownDelay { get; }
        internal int NavigationHold { get; }
        internal int ConsecutiveHold { get; }
    }

    private readonly struct SessionView
    {
        internal SessionView(
            object session,
            object owner,
            object wheel,
            int ownerId,
            int wheelId)
        {
            Session = session;
            Owner = owner;
            Wheel = wheel;
            OwnerId = ownerId;
            WheelId = wheelId;
        }

        internal object Session { get; }
        internal object Owner { get; }
        internal object Wheel { get; }
        internal int OwnerId { get; }
        internal int WheelId { get; }
    }
}
