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

/// <summary>
/// Coordinates concurrent follower radial menus without reimplementing the game's radial wheel.
///
/// The stock UIRadialMenuBase keeps its target vector, cached selection, text, eye and material
/// per menu instance, but reads UINavigatorNew.AllowInputOnlyFromPlayer as a global singleton in
/// both Update and the DoWheelLoop coroutine. This controller scopes that singleton to the owner
/// of the wheel for the duration of each individual Update / MoveNext call.
///
/// With two local wheels active, the global UINavigatorNew.Update is suspended because its
/// OnCancelDown delegate contains every active UIMenuBase. Cancel is polled per PlayerFarming and
/// dispatched only to the matching wheel. The original wheel loop remains responsible for analog
/// selection, visual feedback, submenus, confirmation and command callbacks.
/// </summary>
internal sealed class FollowerInteractionRadialIsolationController : IDisposable
{
    private const string WheelTypeName =
        "Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController";
    private const string NavigatorTypeName = "src.UINavigator.UINavigatorNew";
    private const string InputManagerTypeName = "InputManager";
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const string InteractionTypeName = "interaction_FollowerInteraction";
    private const int MaximumConcurrentWheels = 2;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    [ThreadStatic]
    private static object? _currentExecutionSession;

    private static FollowerInteractionRadialIsolationController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly List<MethodBase> _patchedMethods = new();
    private readonly List<WheelSessionView> _wheelSessions = new(MaximumConcurrentWheels);
    private readonly List<FieldInfo> _loopWheelFields = new();

    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;
    private MethodInfo? _differentSessionGuardMethod;
    private MethodInfo? _originResolverMethod;

    private Type? _wheelType;
    private MethodInfo? _wheelUpdateMethod;
    private MethodInfo? _wheelLoopMoveNextMethod;
    private MethodInfo? _wheelCancelMethod;

    private PropertyInfo? _navigatorInstanceProperty;
    private PropertyInfo? _navigatorOwnerProperty;
    private FieldInfo? _navigatorOwnerField;
    private FieldInfo? _navigatorCurrentSelectableField;
    private MethodInfo? _navigatorUpdateMethod;

    private object? _inputUi;
    private MethodInfo? _cancelButtonDownMethod;

    private object? _pendingCommandSession;
    private bool _started;
    private bool _dualWheelMode;
    private bool _serializingModal;
    private bool _warnedSessionContract;
    private bool _warnedInputContract;
    private bool _warnedScopeFailure;

    internal FollowerInteractionRadialIsolationController(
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

        Type interactionControllerType = typeof(IndependentFollowerInteractionController);
        _interactionControllerActiveField = interactionControllerType.GetField("_active", StaticFlags);
        _interactionSessionsField = interactionControllerType.GetField("_sessions", InstanceFlags);
        _differentSessionGuardMethod = interactionControllerType.GetMethod(
            "TryGetDifferentActiveSession",
            InstanceFlags);
        _originResolverMethod = interactionControllerType.GetMethod(
            "TryResolveOriginSession",
            InstanceFlags);

        _wheelType = AccessTools.TypeByName(WheelTypeName);
        Type? navigatorType = AccessTools.TypeByName(NavigatorTypeName);

        if (_wheelType != null)
        {
            _wheelUpdateMethod = FindMethodInHierarchy(_wheelType, "Update", 0);
            MethodInfo? doWheelLoop = FindMethodInHierarchy(_wheelType, "DoWheelLoop", 0);
            _wheelLoopMoveNextMethod = doWheelLoop == null
                ? null
                : AccessTools.EnumeratorMoveNext(doWheelLoop);
            _wheelCancelMethod = FindMethodInHierarchy(_wheelType, "OnCancelButtonInput", 0);

            Type? iteratorType = _wheelLoopMoveNextMethod?.DeclaringType;
            if (iteratorType != null)
            {
                foreach (FieldInfo field in iteratorType.GetFields(InstanceFlags))
                {
                    if (!field.IsStatic &&
                        (field.Name.IndexOf("4__this", StringComparison.Ordinal) >= 0 ||
                         field.FieldType.IsAssignableFrom(_wheelType) ||
                         _wheelType.IsAssignableFrom(field.FieldType)))
                    {
                        _loopWheelFields.Add(field);
                    }
                }
            }
        }

        if (navigatorType != null)
        {
            _navigatorInstanceProperty = FindStaticPropertyInHierarchy(navigatorType, "Instance");
            _navigatorOwnerProperty = FindPropertyInHierarchy(
                navigatorType,
                "AllowInputOnlyFromPlayer");
            _navigatorOwnerField = FindFieldInHierarchy(
                navigatorType,
                "_allowInputOnlyFromPlayer");
            _navigatorCurrentSelectableField = FindFieldInHierarchy(
                navigatorType,
                "_currentSelectable");
            _navigatorUpdateMethod = FindMethodInHierarchy(navigatorType, "Update", 0);
        }

        if (_interactionControllerActiveField == null ||
            _interactionSessionsField == null ||
            _differentSessionGuardMethod == null ||
            _originResolverMethod == null ||
            _wheelType == null ||
            _wheelUpdateMethod == null ||
            _wheelLoopMoveNextMethod == null ||
            _wheelCancelMethod == null ||
            _navigatorInstanceProperty == null ||
            (_navigatorOwnerField == null && _navigatorOwnerProperty == null) ||
            _navigatorUpdateMethod == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-RADIAL] START_FAILED reason=core-runtime-contract-missing " +
                "behavior=second-follower-remains-blocked");
            return;
        }

        _active = this;

        bool guardPatched = Patch(
            _differentSessionGuardMethod,
            nameof(AllowSecondLocalSessionPrefix),
            null,
            null);
        bool originPatched = Patch(
            _originResolverMethod,
            nameof(ResolveOriginSessionPrefix),
            null,
            null);
        bool updatePatched = Patch(
            _wheelUpdateMethod,
            nameof(WheelUpdatePrefix),
            nameof(WheelExecutionPostfix),
            nameof(WheelExecutionFinalizer));
        bool loopPatched = Patch(
            _wheelLoopMoveNextMethod,
            nameof(WheelLoopMoveNextPrefix),
            nameof(WheelExecutionPostfix),
            nameof(WheelExecutionFinalizer));
        bool navigatorPatched = Patch(
            _navigatorUpdateMethod,
            nameof(NavigatorUpdatePrefix),
            null,
            null);

        PatchCommandOriginAndModalEntryPoints();

        _started = guardPatched &&
            originPatched &&
            updatePatched &&
            loopPatched &&
            navigatorPatched;

        if (!_started)
        {
            _active = null;
            _log.LogWarning(
                "[BF-FOLLOWER-RADIAL] START_FAILED reason=essential-patch-failed " +
                "behavior=second-follower-remains-blocked");
            return;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-RADIAL] STARTED mode=stock-radial-per-instance-owner-scope " +
            "selection=original-wheel-loop input=InputManager.UI(PlayerFarming) " +
            "cancel=per-owner navigator=blocked-only-while-two-wheels maxOwners=2");
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        CollectWheelSessions();
        UpdateDualWheelMode();

        if (_wheelSessions.Count < MaximumConcurrentWheels || !EnsureCancelInputBinding())
        {
            return;
        }

        WheelSessionView[] snapshot = _wheelSessions.ToArray();
        for (int index = 0; index < snapshot.Length; index++)
        {
            WheelSessionView session = snapshot[index];
            if (!ReadCancelButtonDown(session.Owner))
            {
                continue;
            }

            ExecutionScope scope = BeginWheelScope(session.Wheel);
            try
            {
                _wheelCancelMethod?.Invoke(session.Wheel, null);
                _log.LogInfo(
                    "[BF-FOLLOWER-RADIAL] CANCEL owner=" +
                    FormatUnityObject(session.Owner) +
                    " wheel=" + FormatUnityObject(session.Wheel));
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    "[BF-FOLLOWER-RADIAL] CANCEL_FAILED owner=" +
                    FormatUnityObject(session.Owner) +
                    " error=" + Sanitize(Unwrap(exception).Message));
            }
            finally
            {
                scope.Restore();
            }
        }
    }

    public void Dispose()
    {
        EndDualWheelMode();
        _wheelSessions.Clear();
        _loopWheelFields.Clear();
        _patchedMethods.Clear();
        _inputUi = null;
        _cancelButtonDownMethod = null;
        _pendingCommandSession = null;
        _currentExecutionSession = null;
        _serializingModal = false;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-RADIAL] STOPPED");
    }

    private void PatchCommandOriginAndModalEntryPoints()
    {
        Type? interactionType = AccessTools.TypeByName(InteractionTypeName);
        if (interactionType != null)
        {
            MethodInfo? finalized = interactionType
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                    string.Equals(
                        method.Name,
                        "OnFollowerCommandFinalized",
                        StringComparison.Ordinal) &&
                    method.GetParameters().Length == 1);

            if (finalized != null)
            {
                Patch(
                    finalized,
                    nameof(CommandFinalizedPrefix),
                    null,
                    null);
            }

            foreach (MethodInfo close in interactionType
                         .GetMethods(InstanceFlags)
                         .Where(method => string.Equals(
                             method.Name,
                             "Close",
                             StringComparison.Ordinal)))
            {
                Patch(close, null, nameof(InteractionClosePostfix), null);
            }
        }

        Type? uiManagerType = AccessTools.TypeByName("Lamb.UI.UIManager");
        MethodInfo? summary = uiManagerType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(
                    method.Name,
                    "ShowFollowerSummaryMenu",
                    StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        if (summary != null)
        {
            Patch(summary, nameof(GlobalModalPrefix), null, null);
        }

        Type? conversationType = AccessTools.TypeByName("MMConversation") ??
            AccessTools.TypeByName("MMTools.MMConversation");
        if (conversationType != null)
        {
            foreach (MethodInfo play in conversationType
                         .GetMethods(InstanceFlags | StaticFlags)
                         .Where(method => string.Equals(
                             method.Name,
                             "Play",
                             StringComparison.Ordinal)))
            {
                Patch(play, nameof(GlobalModalPrefix), null, null);
            }
        }
    }

    private static bool AllowSecondLocalSessionPrefix(
        object[] __args,
        ref bool __result)
    {
        FollowerInteractionRadialIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        object? requestedInteraction = __args.Length > 0 ? __args[0] : null;
        int activeOtherSessions = active.CountActiveLocalSessions(requestedInteraction);
        if (activeOtherSessions >= MaximumConcurrentWheels)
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

    private static bool ResolveOriginSessionPrefix(
        object[] __args,
        ref bool __result)
    {
        FollowerInteractionRadialIsolationController? active = _active;
        object? session = _currentExecutionSession ?? active?._pendingCommandSession;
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

    private static void WheelUpdatePrefix(
        object __instance,
        out ExecutionScope __state)
    {
        __state = _active?.BeginWheelScope(__instance) ?? ExecutionScope.Inactive;
    }

    private static void WheelLoopMoveNextPrefix(
        object __instance,
        out ExecutionScope __state)
    {
        FollowerInteractionRadialIsolationController? active = _active;
        object? wheel = active?.ResolveWheelFromLoopIterator(__instance);
        __state = active == null || wheel == null
            ? ExecutionScope.Inactive
            : active.BeginWheelScope(wheel);
    }

    private static void WheelExecutionPostfix(ExecutionScope __state)
    {
        __state.Restore();
    }

    private static Exception? WheelExecutionFinalizer(
        Exception? __exception,
        ExecutionScope __state)
    {
        __state.Restore();
        return __exception;
    }

    private static bool NavigatorUpdatePrefix()
    {
        FollowerInteractionRadialIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        active.CollectWheelSessions();
        active.UpdateDualWheelMode();
        return active._wheelSessions.Count < MaximumConcurrentWheels;
    }

    private static void CommandFinalizedPrefix(
        object __instance,
        object[] __args)
    {
        FollowerInteractionRadialIsolationController? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        object? originSession = active.FindSessionByInteraction(__instance) ??
            _currentExecutionSession;
        if (originSession != null)
        {
            active._pendingCommandSession = originSession;
        }

        if (__args.Length > 0 &&
            (ContainsCommand(__args[0], "Surveillance") ||
             ContainsCommand(__args[0], "ViewTraits")))
        {
            active.SerializeOtherWheels(originSession, "global-summary-command");
        }
    }

    private static void InteractionClosePostfix(object __instance)
    {
        FollowerInteractionRadialIsolationController? active = _active;
        if (active == null || active._pendingCommandSession == null)
        {
            return;
        }

        object? pendingInteraction = ReadMemberValue(
            active._pendingCommandSession,
            "Interaction");
        if (SameUnityObject(pendingInteraction, __instance))
        {
            active._pendingCommandSession = null;
        }
    }

    private static void GlobalModalPrefix()
    {
        FollowerInteractionRadialIsolationController? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        object? origin = _currentExecutionSession ?? active._pendingCommandSession;
        active.SerializeOtherWheels(origin, "global-dialog-or-summary-entry");
    }

    private ExecutionScope BeginWheelScope(object wheel)
    {
        if (!_started ||
            _wheelType == null ||
            !_wheelType.IsInstanceOfType(wheel) ||
            !TryFindWheelSession(wheel, out WheelSessionView session))
        {
            return ExecutionScope.Inactive;
        }

        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator == null)
            {
                return ExecutionScope.Inactive;
            }

            object? previousOwner = ReadNavigatorOwner(navigator);
            object? previousSession = _currentExecutionSession;

            SetNavigatorOwnerDirect(navigator, session.Owner);
            _currentExecutionSession = session.Session;
            _warnedScopeFailure = false;

            return new ExecutionScope(
                this,
                navigator,
                previousOwner,
                previousSession,
                active: true);
        }
        catch (Exception exception)
        {
            if (!_warnedScopeFailure)
            {
                _warnedScopeFailure = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-RADIAL] OWNER_SCOPE_FAILED wheel=" +
                    FormatUnityObject(wheel) +
                    " error=" + Sanitize(Unwrap(exception).Message) +
                    " behavior=this-wheel-original-global-owner");
            }

            return ExecutionScope.Inactive;
        }
    }

    private void RestoreScope(ExecutionScope scope)
    {
        try
        {
            _currentExecutionSession = scope.PreviousSession;
            if (scope.Navigator != null)
            {
                SetNavigatorOwnerDirect(scope.Navigator, scope.PreviousOwner);
            }
        }
        catch
        {
        }
    }

    private object? ResolveWheelFromLoopIterator(object iterator)
    {
        for (int index = 0; index < _loopWheelFields.Count; index++)
        {
            try
            {
                object? candidate = _loopWheelFields[index].GetValue(iterator);
                if (candidate != null && _wheelType?.IsInstanceOfType(candidate) == true)
                {
                    return candidate;
                }
            }
            catch
            {
            }
        }

        foreach (FieldInfo field in iterator.GetType().GetFields(InstanceFlags))
        {
            if (field.IsStatic)
            {
                continue;
            }

            try
            {
                object? candidate = field.GetValue(iterator);
                if (candidate != null && _wheelType?.IsInstanceOfType(candidate) == true)
                {
                    if (!_loopWheelFields.Contains(field))
                    {
                        _loopWheelFields.Add(field);
                    }
                    return candidate;
                }
            }
            catch
            {
            }
        }

        return null;
    }

    private void CollectWheelSessions()
    {
        _wheelSessions.Clear();

        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return;
        }

        foreach (object? session in EnumerateSessionValues(sessionsObject))
        {
            if (session == null || ReadMemberValue(session, "GlobalFallback") is true)
            {
                continue;
            }

            object? owner = ReadMemberValue(session, "Owner");
            object? wheel = ReadMemberValue(session, "Wheel");
            object? interaction = ReadMemberValue(session, "Interaction");
            if (!IsUnityObjectAlive(owner) ||
                !IsUnityObjectAlive(wheel) ||
                !IsUnityObjectAlive(interaction))
            {
                continue;
            }

            if (wheel is Component component && !component.gameObject.activeInHierarchy)
            {
                continue;
            }

            _wheelSessions.Add(new WheelSessionView(
                session,
                owner!,
                wheel!,
                interaction!,
                GetObjectId(owner),
                GetObjectId(wheel)));

            if (_wheelSessions.Count >= MaximumConcurrentWheels)
            {
                break;
            }
        }

        if (_pendingCommandSession != null &&
            !SessionExistsInController(sessionsObject, _pendingCommandSession))
        {
            _pendingCommandSession = null;
        }
    }

    private bool TryFindWheelSession(
        object wheel,
        out WheelSessionView session)
    {
        for (int index = 0; index < _wheelSessions.Count; index++)
        {
            if (SameUnityObject(_wheelSessions[index].Wheel, wheel))
            {
                session = _wheelSessions[index];
                return true;
            }
        }

        CollectWheelSessions();
        for (int index = 0; index < _wheelSessions.Count; index++)
        {
            if (SameUnityObject(_wheelSessions[index].Wheel, wheel))
            {
                session = _wheelSessions[index];
                return true;
            }
        }

        session = default;
        return false;
    }

    private int CountActiveLocalSessions(object? excludedInteraction)
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return 0;
        }

        int excludedId = GetObjectId(excludedInteraction);
        int count = 0;
        foreach (object? session in EnumerateSessionValues(sessionsObject))
        {
            if (session == null || ReadMemberValue(session, "GlobalFallback") is true)
            {
                continue;
            }

            object? interaction = ReadMemberValue(session, "Interaction");
            if (!IsUnityObjectAlive(interaction) ||
                (excludedId != 0 && GetObjectId(interaction) == excludedId))
            {
                continue;
            }

            count++;
            if (count >= MaximumConcurrentWheels)
            {
                return count;
            }
        }

        return count;
    }

    private object? FindSessionByInteraction(object interaction)
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return null;
        }

        foreach (object? session in EnumerateSessionValues(sessionsObject))
        {
            if (session != null &&
                SameUnityObject(ReadMemberValue(session, "Interaction"), interaction))
            {
                return session;
            }
        }

        return null;
    }

    private void UpdateDualWheelMode()
    {
        bool shouldBeDual = _wheelSessions.Count >= MaximumConcurrentWheels;
        if (shouldBeDual == _dualWheelMode)
        {
            return;
        }

        if (shouldBeDual)
        {
            _dualWheelMode = true;
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator != null)
            {
                _navigatorCurrentSelectableField?.SetValue(navigator, null);
                SetNavigatorOwnerDirect(navigator, null);
            }

            _log.LogInfo(
                "[BF-FOLLOWER-RADIAL] DUAL_ENTER owners=2 " +
                "navigatorUpdate=suspended radialUpdate=instance-scoped " +
                "radialLoop=instance-scoped");
            return;
        }

        EndDualWheelMode();
    }

    private void EndDualWheelMode()
    {
        if (!_dualWheelMode)
        {
            return;
        }

        _dualWheelMode = false;
        object? navigator = _navigatorInstanceProperty?.GetValue(null);
        WheelSessionView? remaining = _wheelSessions.Count == 1
            ? _wheelSessions[0]
            : null;

        if (navigator != null)
        {
            _navigatorCurrentSelectableField?.SetValue(navigator, null);
            SetNavigatorOwnerDirect(
                navigator,
                remaining.HasValue ? remaining.Value.Owner : null);
        }

        _log.LogInfo(
            "[BF-FOLLOWER-RADIAL] DUAL_EXIT remaining=" +
            _wheelSessions.Count.ToString(CultureInfo.InvariantCulture) +
            (remaining.HasValue
                ? " owner=" + FormatUnityObject(remaining.Value.Owner)
                : string.Empty));
    }

    private bool EnsureCancelInputBinding()
    {
        if (_inputUi != null && _cancelButtonDownMethod != null)
        {
            return true;
        }

        try
        {
            Type? inputManagerType = AccessTools.TypeByName(InputManagerTypeName);
            PropertyInfo? uiProperty = inputManagerType?.GetProperty("UI", StaticFlags);
            object? inputUi = uiProperty?.GetValue(null);
            MethodInfo? cancel = inputUi?.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    return string.Equals(
                            method.Name,
                            "GetCancelButtonDown",
                            StringComparison.Ordinal) &&
                        parameters.Length == 1 &&
                        parameters[0].ParameterType.Name == PlayerFarmingTypeName;
                });

            if (inputUi == null || cancel == null)
            {
                LogInputContractFailureOnce("cancel-input-contract-missing");
                return false;
            }

            _inputUi = inputUi;
            _cancelButtonDownMethod = cancel;
            _warnedInputContract = false;
            _log.LogInfo(
                "[BF-FOLLOWER-RADIAL] INPUT_BOUND type=" +
                Sanitize(inputUi.GetType().FullName) +
                " methods=wheel-original-axis-and-accept/per-owner-cancel");
            return true;
        }
        catch (Exception exception)
        {
            LogInputContractFailureOnce(
                "cancel-input-bind-failed:" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private bool ReadCancelButtonDown(object owner)
    {
        try
        {
            return _cancelButtonDownMethod?.Invoke(
                _inputUi,
                new[] { owner }) is true;
        }
        catch (Exception exception)
        {
            LogInputContractFailureOnce(
                "cancel-input-read-failed:" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private void LogInputContractFailureOnce(string reason)
    {
        if (_warnedInputContract)
        {
            return;
        }

        _warnedInputContract = true;
        _log.LogWarning(
            "[BF-FOLLOWER-RADIAL] INPUT_UNAVAILABLE reason=" + reason +
            " behavior=dual-wheel-cancel-suspended/selection-and-confirm-remain-original");
    }

    private void SerializeOtherWheels(
        object? originSession,
        string reason)
    {
        if (_serializingModal || originSession == null)
        {
            return;
        }

        CollectWheelSessions();
        if (_wheelSessions.Count < MaximumConcurrentWheels)
        {
            return;
        }

        _serializingModal = true;
        int released = 0;
        try
        {
            WheelSessionView[] snapshot = _wheelSessions.ToArray();
            for (int index = 0; index < snapshot.Length; index++)
            {
                WheelSessionView candidate = snapshot[index];
                if (ReferenceEquals(candidate.Session, originSession))
                {
                    continue;
                }

                ExecutionScope scope = BeginWheelScope(candidate.Wheel);
                try
                {
                    _wheelCancelMethod?.Invoke(candidate.Wheel, null);
                    released++;
                }
                catch
                {
                }
                finally
                {
                    scope.Restore();
                }
            }
        }
        finally
        {
            _serializingModal = false;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-RADIAL] MODAL_SERIALIZED origin=" +
            FormatUnityObject(ReadMemberValue(originSession, "Owner")) +
            " releasedOtherWheels=" +
            released.ToString(CultureInfo.InvariantCulture) +
            " reason=" + Sanitize(reason));
    }

    private object? ReadNavigatorOwner(object navigator)
    {
        try
        {
            return _navigatorOwnerField?.GetValue(navigator) ??
                _navigatorOwnerProperty?.GetValue(navigator);
        }
        catch
        {
            return null;
        }
    }

    private void SetNavigatorOwnerDirect(
        object navigator,
        object? owner)
    {
        if (_navigatorOwnerField != null)
        {
            _navigatorOwnerField.SetValue(navigator, owner);
        }
        else if (_navigatorOwnerProperty?.CanWrite == true)
        {
            _navigatorOwnerProperty.SetValue(navigator, owner);
        }
    }

    private bool Patch(
        MethodBase original,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerInteractionRadialIsolationController),
                    prefixName);
            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerInteractionRadialIsolationController),
                    postfixName);
            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerInteractionRadialIsolationController),
                    finalizerName);

            _harmony.Patch(
                original,
                prefix,
                postfix,
                finalizer: finalizer);
            _patchedMethods.Add(original);
            return true;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-RADIAL] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static IEnumerable<object?> EnumerateSessionValues(object sessionsObject)
    {
        IEnumerable values = sessionsObject is IDictionary dictionary
            ? dictionary.Values
            : sessionsObject as IEnumerable ?? Array.Empty<object>();

        foreach (object? entry in values)
        {
            if (sessionsObject is IDictionary)
            {
                yield return entry;
                continue;
            }

            yield return ReadDictionaryEntryValue(entry);
        }
    }

    private static object? ReadDictionaryEntryValue(object? entry)
    {
        if (entry == null)
        {
            return null;
        }

        return ReadMemberValue(entry, "Value") ?? entry;
    }

    private static bool SessionExistsInController(
        object sessionsObject,
        object session)
    {
        foreach (object? candidate in EnumerateSessionValues(sessionsObject))
        {
            if (ReferenceEquals(candidate, session))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ContainsCommand(
        object? value,
        string expected)
    {
        if (value == null)
        {
            return false;
        }

        if (value is IEnumerable values && value is not string)
        {
            foreach (object? item in values)
            {
                if (ContainsCommand(item, expected))
                {
                    return true;
                }
            }

            return false;
        }

        return string.Equals(
            value.ToString(),
            expected,
            StringComparison.Ordinal);
    }

    private static object? ReadMemberValue(
        object? instance,
        string memberName)
    {
        if (instance == null)
        {
            return null;
        }

        for (Type? current = instance.GetType();
             current != null;
             current = current.BaseType)
        {
            try
            {
                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property != null)
                {
                    return property.GetValue(instance);
                }

                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(instance);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(
        Type type,
        string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static PropertyInfo? FindStaticPropertyInHierarchy(
        Type type,
        string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                StaticFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static FieldInfo? FindFieldInHierarchy(
        Type type,
        string fieldName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                fieldName,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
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
            MethodInfo? method = current
                .GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(
                        candidate.Name,
                        methodName,
                        StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == parameterCount);
            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static bool IsUnityObjectAlive(object? value)
    {
        if (value == null)
        {
            return false;
        }

        if (value is UnityEngine.Object unityObject)
        {
            return unityObject != null;
        }

        return true;
    }

    private static bool SameUnityObject(
        object? left,
        object? right)
    {
        if (left == null || right == null)
        {
            return false;
        }

        if (ReferenceEquals(left, right))
        {
            return true;
        }

        int leftId = GetObjectId(left);
        int rightId = GetObjectId(right);
        return leftId != 0 && rightId != 0 && leftId == rightId;
    }

    private static int GetObjectId(object? value)
    {
        if (value is UnityEngine.Object unityObject && unityObject != null)
        {
            return unityObject.GetInstanceID();
        }

        return value == null ? 0 : value.GetHashCode();
    }

    private static string FormatUnityObject(object? value)
    {
        if (!IsUnityObjectAlive(value))
        {
            return "<null>";
        }

        string typeName = value!.GetType().FullName ?? value.GetType().Name;
        string name = value is UnityEngine.Object unityObject
            ? unityObject.name
            : string.Empty;
        return Sanitize(typeName) + ":" + Sanitize(name) + "#" +
            GetObjectId(value).ToString(CultureInfo.InvariantCulture);
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException
            { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private readonly struct WheelSessionView
    {
        internal WheelSessionView(
            object session,
            object owner,
            object wheel,
            object interaction,
            int ownerId,
            int wheelId)
        {
            Session = session;
            Owner = owner;
            Wheel = wheel;
            Interaction = interaction;
            OwnerId = ownerId;
            WheelId = wheelId;
        }

        internal object Session { get; }
        internal object Owner { get; }
        internal object Wheel { get; }
        internal object Interaction { get; }
        internal int OwnerId { get; }
        internal int WheelId { get; }
    }

    private sealed class ExecutionScope
    {
        internal static readonly ExecutionScope Inactive = new(
            null,
            null,
            null,
            null,
            active: false);

        private readonly FollowerInteractionRadialIsolationController? _controller;
        private bool _restored;

        internal ExecutionScope(
            FollowerInteractionRadialIsolationController? controller,
            object? navigator,
            object? previousOwner,
            object? previousSession,
            bool active)
        {
            _controller = controller;
            Navigator = navigator;
            PreviousOwner = previousOwner;
            PreviousSession = previousSession;
            Active = active;
        }

        internal object? Navigator { get; }
        internal object? PreviousOwner { get; }
        internal object? PreviousSession { get; }
        internal bool Active { get; }

        internal void Restore()
        {
            if (_restored || !Active || _controller == null)
            {
                return;
            }

            _restored = true;
            _controller.RestoreScope(this);
        }
    }
}