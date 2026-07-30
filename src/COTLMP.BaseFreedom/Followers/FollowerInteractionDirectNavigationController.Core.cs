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

internal sealed partial class FollowerInteractionDirectNavigationController : IDisposable
{
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const int VerticalActionId = 34;
    private const int HorizontalActionId = 35;
    private const int AcceptActionId = 38;
    private const int CancelActionId = 39;
    private const float AxisThreshold = 0.2f;
    private const float InitialRepeatDelay = 0.2f;
    private const float RepeatDelay = 0.1f;
    private const float ButtonDelay = 0.12f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FollowerInteractionDirectNavigationController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, OwnerNavigationState> _states = new();
    private readonly List<SessionSnapshot> _sessionBuffer = new(2);
    private readonly List<int> _staleWheelIds = new(4);
    private readonly List<MethodBase> _patchedMethods = new();

    private FieldInfo? _activeSessionsField;
    private FieldInfo? _currentNavigationSessionField;
    private MethodInfo? _processMultiplexFrameMethod;
    private MethodInfo? _exitMultiplexingMethod;

    private PropertyInfo? _navigatorInstanceProperty;
    private PropertyInfo? _navigatorOwnerProperty;
    private FieldInfo? _navigatorOwnerField;
    private FieldInfo? _navigatorCurrentSelectableField;
    private MethodInfo? _navigatorNavigateToNewMethod;

    private Type? _rewiredPlayerType;
    private MethodInfo? _rewiredGetPlayerMethod;
    private MethodInfo? _rewiredGetAxisMethod;
    private MethodInfo? _rewiredGetButtonDownMethod;

    private Type? _mmButtonType;
    private bool _started;
    private bool _multiplexing;
    private bool _warnedInputUnavailable;
    private bool _warnedFrameFailure;
    private float _lastFrameAt;

    internal FollowerInteractionDirectNavigationController(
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

        Type concurrencyType = typeof(FollowerInteractionConcurrencyController);
        _activeSessionsField = concurrencyType.GetField("_activeSessions", InstanceFlags);
        _currentNavigationSessionField = concurrencyType.GetField(
            "_currentNavigationSession",
            StaticFlags);
        _processMultiplexFrameMethod = concurrencyType.GetMethod(
            "ProcessMultiplexFrame",
            InstanceFlags);
        _exitMultiplexingMethod = concurrencyType.GetMethod(
            "ExitMultiplexing",
            InstanceFlags);

        Type? navigatorType = AccessTools.TypeByName("src.UINavigator.UINavigatorNew");
        _mmButtonType = AccessTools.TypeByName("MMButton");
        _navigatorInstanceProperty = navigatorType == null
            ? null
            : FindStaticPropertyInHierarchy(navigatorType, "Instance");
        _navigatorOwnerProperty = navigatorType == null
            ? null
            : FindPropertyInHierarchy(navigatorType, "AllowInputOnlyFromPlayer");
        _navigatorOwnerField = navigatorType == null
            ? null
            : FindFieldInHierarchy(navigatorType, "_allowInputOnlyFromPlayer");
        _navigatorCurrentSelectableField = navigatorType == null
            ? null
            : FindFieldInHierarchy(navigatorType, "_currentSelectable");
        _navigatorNavigateToNewMethod = navigatorType == null
            ? null
            : FindMethodInHierarchy(navigatorType, "NavigateToNew", 1);

        if (_activeSessionsField == null ||
            _currentNavigationSessionField == null ||
            _processMultiplexFrameMethod == null ||
            _exitMultiplexingMethod == null ||
            navigatorType == null ||
            _mmButtonType == null ||
            _navigatorInstanceProperty == null ||
            _navigatorCurrentSelectableField == null ||
            _navigatorNavigateToNewMethod == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-DIRECT-NAV] START_FAILED reason=runtime-contract-missing " +
                "behavior=legacy-multiplexer-remains-active");
            return;
        }

        bool framePatched = Patch(
            _processMultiplexFrameMethod,
            nameof(ProcessMultiplexFramePrefix));
        bool exitPatched = Patch(
            _exitMultiplexingMethod,
            nameof(ExitMultiplexingPrefix));

        _active = this;
        _started = framePatched && exitPatched;

        _log.LogInfo(
            "[BF-FOLLOWER-DIRECT-NAV] STARTED mode=direct-per-owner-input " +
            "legacy-navigator-replay=bypassed maxOwners=2 failClosed=true");
    }

    public void Dispose()
    {
        foreach (OwnerNavigationState state in _states.Values)
        {
            RestoreMouseSelection(state);
            ClearVisualSelection(state);
        }

        _states.Clear();
        _sessionBuffer.Clear();
        _staleWheelIds.Clear();
        _patchedMethods.Clear();
        _rewiredPlayerType = null;
        _rewiredGetPlayerMethod = null;
        _rewiredGetAxisMethod = null;
        _rewiredGetButtonDownMethod = null;
        _multiplexing = false;
        _started = false;
        _currentNavigationSessionField?.SetValue(null, null);

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-DIRECT-NAV] STOPPED");
    }

    private static bool ProcessMultiplexFramePrefix(
        object __instance,
        object __0)
    {
        FollowerInteractionDirectNavigationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        active.ProcessDirectFrame(__instance, __0);
        return false;
    }

    private static void ExitMultiplexingPrefix(object __instance)
    {
        FollowerInteractionDirectNavigationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        active.ExitDirectMultiplexing(__instance);
    }

    private void ProcessDirectFrame(
        object concurrencyController,
        object navigator)
    {
        try
        {
            CollectSessions(concurrencyController);
            if (_sessionBuffer.Count < 2)
            {
                return;
            }

            if (!EnsureInputBinding())
            {
                _navigatorCurrentSelectableField?.SetValue(navigator, null);
                return;
            }

            float now = Time.unscaledTime;
            float deltaTime = _lastFrameAt > 0.0f
                ? Math.Max(0.0f, Math.Min(0.25f, now - _lastFrameAt))
                : 0.016f;
            _lastFrameAt = now;

            if (!_multiplexing)
            {
                _multiplexing = true;
                _log.LogInfo(
                    "[BF-FOLLOWER-DIRECT-NAV] MULTIPLEX_ENTER owners=" +
                    _sessionBuffer.Count.ToString(CultureInfo.InvariantCulture));
            }

            SetNavigatorOwnerDirect(navigator, null);
            _navigatorCurrentSelectableField?.SetValue(navigator, null);

            for (int index = 0; index < _sessionBuffer.Count; index++)
            {
                SessionSnapshot session = _sessionBuffer[index];
                OwnerNavigationState state = GetOrCreateState(session);
                RefreshButtons(state, session);
                RefreshInputCandidates(state);
            }

            if (!ResolveDistinctInputChannels())
            {
                _navigatorCurrentSelectableField?.SetValue(navigator, null);
                RemoveStaleStates();
                return;
            }

            for (int index = 0; index < _sessionBuffer.Count; index++)
            {
                OwnerNavigationState state = _states[_sessionBuffer[index].WheelId];
                ProcessOwnerInput(state, navigator, deltaTime);
            }

            _navigatorCurrentSelectableField?.SetValue(navigator, null);
            SetNavigatorOwnerDirect(navigator, null);
            RemoveStaleStates();
            _warnedFrameFailure = false;
        }
        catch (Exception exception)
        {
            _navigatorCurrentSelectableField?.SetValue(navigator, null);
            _currentNavigationSessionField?.SetValue(null, null);

            if (!_warnedFrameFailure)
            {
                _warnedFrameFailure = true;
                _log.LogWarning(
                    "[BF-FOLLOWER-DIRECT-NAV] FRAME_FAILED error=" +
                    Sanitize(Unwrap(exception).Message) +
                    " behavior=all-radial-input-suspended");
            }
        }
    }

    private void ExitDirectMultiplexing(object concurrencyController)
    {
        if (!_multiplexing)
        {
            return;
        }

        _multiplexing = false;
        CollectSessions(concurrencyController);

        object? navigator = _navigatorInstanceProperty?.GetValue(null);
        SessionSnapshot? remainingSession = _sessionBuffer.Count == 1
            ? _sessionBuffer[0]
            : null;
        object? remainingSelectable = null;
        object? remainingOwner = null;

        if (remainingSession.HasValue && navigator != null)
        {
            SessionSnapshot session = remainingSession.Value;
            OwnerNavigationState state = GetOrCreateState(session);
            RefreshButtons(state, session);
            remainingSelectable = state.SelectedButton;
            remainingOwner = session.Owner;
        }

        foreach (OwnerNavigationState state in _states.Values)
        {
            RestoreMouseSelection(state);
            if (!remainingSession.HasValue || state.WheelId != remainingSession.Value.WheelId)
            {
                ClearVisualSelection(state);
            }
        }

        _states.Clear();
        _currentNavigationSessionField?.SetValue(null, null);

        if (navigator != null &&
            remainingSelectable != null &&
            remainingOwner != null)
        {
            try
            {
                SetSelectableOwner(remainingSelectable, remainingOwner);
                SetNavigatorOwnerForStock(navigator, remainingOwner);
                _navigatorNavigateToNewMethod?.Invoke(
                    navigator,
                    new[] { remainingSelectable });

                _log.LogInfo(
                    "[BF-FOLLOWER-DIRECT-NAV] HANDOFF_TO_STOCK owner=" +
                    FormatUnityObject(remainingOwner) +
                    " behavior=single-wheel-original-navigator");
            }
            catch (Exception exception)
            {
                _navigatorCurrentSelectableField?.SetValue(navigator, null);
                _log.LogWarning(
                    "[BF-FOLLOWER-DIRECT-NAV] HANDOFF_FAILED error=" +
                    Sanitize(Unwrap(exception).Message) +
                    " behavior=stock-navigator-reselects-next-frame");
            }
        }
        else if (navigator != null)
        {
            _navigatorCurrentSelectableField?.SetValue(navigator, null);
        }

        _log.LogInfo("[BF-FOLLOWER-DIRECT-NAV] MULTIPLEX_EXIT");
    }

    private bool EnsureInputBinding()
    {
        if (_rewiredPlayerType != null &&
            _rewiredGetAxisMethod != null &&
            _rewiredGetButtonDownMethod != null)
        {
            return true;
        }

        try
        {
            Type? rewiredPlayerType = AccessTools.TypeByName("Rewired.Player");
            Type? rewiredInputManagerType = AccessTools.TypeByName("RewiredInputManager");
            MethodInfo? getPlayer = rewiredInputManagerType?
                .GetMethods(StaticFlags)
                .FirstOrDefault(method =>
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    return string.Equals(method.Name, "GetPlayer", StringComparison.Ordinal) &&
                        parameters.Length == 1 &&
                        parameters[0].ParameterType == typeof(int);
                });
            MethodInfo? getAxis = FindRewiredActionMethod(rewiredPlayerType, "GetAxis", typeof(float));
            MethodInfo? getButtonDown = FindRewiredActionMethod(
                rewiredPlayerType,
                "GetButtonDown",
                typeof(bool));

            if (rewiredPlayerType == null || getAxis == null || getButtonDown == null)
            {
                LogInputUnavailableOnce("rewired-player-contract-missing");
                return false;
            }

            _rewiredPlayerType = rewiredPlayerType;
            _rewiredGetPlayerMethod = getPlayer;
            _rewiredGetAxisMethod = getAxis;
            _rewiredGetButtonDownMethod = getButtonDown;
            _warnedInputUnavailable = false;

            _log.LogInfo(
                "[BF-FOLLOWER-DIRECT-NAV] INPUT_BOUND type=Rewired.Player " +
                "methods=GetAxis/GetButtonDown source=owner-rewiredPlayer-or-playerID " +
                "actions=vertical:34,horizontal:35,accept:38,cancel:39");
            return true;
        }
        catch (Exception exception)
        {
            LogInputUnavailableOnce(
                "rewired-bind-failed:" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static MethodInfo? FindRewiredActionMethod(
        Type? type,
        string methodName,
        Type returnType)
    {
        return type?.GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
            {
                ParameterInfo[] parameters = method.GetParameters();
                return string.Equals(method.Name, methodName, StringComparison.Ordinal) &&
                    method.ReturnType == returnType &&
                    parameters.Length == 1 &&
                    parameters[0].ParameterType == typeof(int);
            });
    }

    private void LogInputUnavailableOnce(string reason)
    {
        if (_warnedInputUnavailable)
        {
            return;
        }

        _warnedInputUnavailable = true;
        _log.LogWarning(
            "[BF-FOLLOWER-DIRECT-NAV] INPUT_UNAVAILABLE reason=" +
            Sanitize(reason) +
            " behavior=all-radial-input-suspended");
    }
}
