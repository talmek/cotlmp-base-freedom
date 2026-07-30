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
/// Serializes the stock MMConversation singleton across concurrent follower sessions.
///
/// Two follower wheels may remain independent, but the game exposes one global conversation
/// instance. The origin wheel is normally hidden before MMConversation.Play runs, so modal
/// serialization must also close a single remaining non-origin wheel. This controller preserves
/// the command-origin session across interaction Close, cancels every remaining non-origin wheel
/// before the global conversation starts and blocks a second overlapping Play defensively.
/// </summary>
internal sealed class FollowerConversationSerializationController : IDisposable
{
    private const string InteractionTypeName = "interaction_FollowerInteraction";
    private const string ConversationTypeName = "MMTools.MMConversation";
    private const int PriorityFirst = 800;
    private const int PriorityLast = 0;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FollowerConversationSerializationController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly List<MethodBase> _patchedMethods = new();

    private FieldInfo? _radialActiveField;
    private FieldInfo? _radialCurrentExecutionSessionField;
    private FieldInfo? _radialPendingCommandSessionField;
    private FieldInfo? _radialWheelSessionsField;
    private FieldInfo? _radialWheelCancelMethodField;
    private MethodInfo? _radialCollectWheelSessionsMethod;
    private MethodInfo? _radialBeginWheelScopeMethod;

    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;

    private object? _activeConversationSession;
    private bool _started;

    internal FollowerConversationSerializationController(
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

        Type radialType = typeof(FollowerInteractionRadialIsolationController);
        _radialActiveField = radialType.GetField("_active", StaticFlags);
        _radialCurrentExecutionSessionField = radialType.GetField(
            "_currentExecutionSession",
            StaticFlags);
        _radialPendingCommandSessionField = radialType.GetField(
            "_pendingCommandSession",
            InstanceFlags);
        _radialWheelSessionsField = radialType.GetField("_wheelSessions", InstanceFlags);
        _radialWheelCancelMethodField = radialType.GetField("_wheelCancelMethod", InstanceFlags);
        _radialCollectWheelSessionsMethod = radialType.GetMethod(
            "CollectWheelSessions",
            InstanceFlags);
        _radialBeginWheelScopeMethod = radialType.GetMethod("BeginWheelScope", InstanceFlags);

        Type interactionControllerType = typeof(IndependentFollowerInteractionController);
        _interactionControllerActiveField = interactionControllerType.GetField(
            "_active",
            StaticFlags);
        _interactionSessionsField = interactionControllerType.GetField(
            "_sessions",
            InstanceFlags);

        Type? interactionType = AccessTools.TypeByName(InteractionTypeName);
        Type? conversationType = AccessTools.TypeByName(ConversationTypeName) ??
            AccessTools.TypeByName("MMConversation");

        MethodInfo? play = conversationType?
            .GetMethods(StaticFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "Play", StringComparison.Ordinal) &&
                method.GetParameters().Length == 8);

        MethodInfo? doClose = conversationType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "DoClose", StringComparison.Ordinal) &&
                method.GetParameters().Length == 3);

        if (_radialActiveField == null ||
            _radialCurrentExecutionSessionField == null ||
            _radialPendingCommandSessionField == null ||
            _radialWheelSessionsField == null ||
            _radialWheelCancelMethodField == null ||
            _radialCollectWheelSessionsMethod == null ||
            _radialBeginWheelScopeMethod == null ||
            _interactionControllerActiveField == null ||
            _interactionSessionsField == null ||
            interactionType == null ||
            play == null ||
            doClose == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-CONVERSATION] START_FAILED reason=serialization-contract-missing " +
                "behavior=stock-global-conversation-path");
            return;
        }

        _active = this;

        int closePatchCount = 0;
        foreach (MethodInfo close in interactionType
                     .GetMethods(InstanceFlags)
                     .Where(method => string.Equals(method.Name, "Close", StringComparison.Ordinal)))
        {
            if (Patch(
                    close,
                    nameof(InteractionClosePrefix),
                    PriorityFirst,
                    nameof(InteractionClosePostfix),
                    PriorityLast,
                    null,
                    PriorityLast))
            {
                closePatchCount++;
            }
        }

        bool playPatched = Patch(
            play,
            nameof(ConversationPlayPrefix),
            PriorityFirst,
            null,
            PriorityLast,
            nameof(ConversationPlayFinalizer),
            PriorityLast);

        bool closePatched = Patch(
            doClose,
            null,
            PriorityFirst,
            nameof(ConversationClosePostfix),
            PriorityLast,
            null,
            PriorityLast);

        _started = closePatchCount > 0 && playPatched && closePatched;
        if (!_started)
        {
            _active = null;
            _log.LogWarning(
                "[BF-FOLLOWER-CONVERSATION] START_FAILED reason=essential-patch-failed " +
                "behavior=stock-global-conversation-path");
            return;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-CONVERSATION] STARTED mode=single-stock-conversation " +
            "wheelPolicy=close-all-non-origin pendingOrigin=preserved-across-close " +
            "overlap=fail-closed");
    }

    public void Dispose()
    {
        _activeConversationSession = null;
        _patchedMethods.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-CONVERSATION] STOPPED");
    }

    private static void InteractionClosePrefix(
        object __instance,
        out PendingCloseState __state)
    {
        FollowerConversationSerializationController? active = _active;
        object? origin = active?.ResolveOriginSession();
        object? interaction = ReadMemberValue(origin, "Interaction");

        __state = active != null &&
            origin != null &&
            SameUnityObject(interaction, __instance)
                ? new PendingCloseState(origin)
                : PendingCloseState.Inactive;
    }

    private static void InteractionClosePostfix(PendingCloseState __state)
    {
        if (__state.Active)
        {
            _active?.RestorePendingSession(__state.Session);
        }
    }

    private static bool ConversationPlayPrefix()
    {
        FollowerConversationSerializationController? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        object? origin = active.ResolveOriginSession();
        if (origin == null)
        {
            return true;
        }

        active.RestorePendingSession(origin);
        active.NormalizeActiveConversation();

        if (active._activeConversationSession != null &&
            !ReferenceEquals(active._activeConversationSession, origin))
        {
            active._log.LogWarning(
                "[BF-FOLLOWER-CONVERSATION] SECOND_DIALOG_BLOCKED origin=" +
                FormatOwner(origin) +
                " activeOrigin=" + FormatOwner(active._activeConversationSession) +
                " behavior=stock-singleton-protected");
            return false;
        }

        int released = active.CancelOtherWheels(origin);
        active._activeConversationSession = origin;

        active._log.LogInfo(
            "[BF-FOLLOWER-RADIAL] MODAL_SERIALIZED origin=" +
            FormatOwner(origin) +
            " releasedOtherWheels=" +
            released.ToString(CultureInfo.InvariantCulture) +
            " reason=conversation-singleton-entry");

        return true;
    }

    private static Exception? ConversationPlayFinalizer(Exception? __exception)
    {
        if (__exception != null && _active != null)
        {
            _active._activeConversationSession = null;
            _active._log.LogWarning(
                "[BF-FOLLOWER-CONVERSATION] PLAY_FAILED error=" +
                Sanitize(Unwrap(__exception).Message));
        }

        return __exception;
    }

    private static void ConversationClosePostfix()
    {
        FollowerConversationSerializationController? active = _active;
        if (active == null || active._activeConversationSession == null)
        {
            return;
        }

        active._log.LogInfo(
            "[BF-FOLLOWER-CONVERSATION] RELEASED origin=" +
            FormatOwner(active._activeConversationSession));
        active._activeConversationSession = null;
    }

    private object? ResolveOriginSession()
    {
        object? radial = _radialActiveField?.GetValue(null);
        return _radialCurrentExecutionSessionField?.GetValue(null) ??
            (radial == null ? null : _radialPendingCommandSessionField?.GetValue(radial));
    }

    private void RestorePendingSession(object? session)
    {
        if (session == null || !SessionStillRegistered(session))
        {
            return;
        }

        object? radial = _radialActiveField?.GetValue(null);
        if (radial == null)
        {
            return;
        }

        if (_radialPendingCommandSessionField?.GetValue(radial) == null)
        {
            _radialPendingCommandSessionField.SetValue(radial, session);
        }
    }

    private int CancelOtherWheels(object originSession)
    {
        object? radial = _radialActiveField?.GetValue(null);
        if (radial == null)
        {
            return 0;
        }

        try
        {
            _radialCollectWheelSessionsMethod?.Invoke(radial, null);
            object? wheelSessionsObject = _radialWheelSessionsField?.GetValue(radial);
            MethodInfo? cancelMethod = _radialWheelCancelMethodField?.GetValue(radial) as MethodInfo;
            if (wheelSessionsObject is not IEnumerable wheelSessions || cancelMethod == null)
            {
                return 0;
            }

            List<object> snapshot = new();
            foreach (object? item in wheelSessions)
            {
                if (item != null)
                {
                    snapshot.Add(item);
                }
            }

            int released = 0;
            foreach (object view in snapshot)
            {
                object? candidateSession = ReadMemberValue(view, "Session");
                object? wheel = ReadMemberValue(view, "Wheel");
                if (wheel == null || ReferenceEquals(candidateSession, originSession))
                {
                    continue;
                }

                object? scope = null;
                try
                {
                    scope = _radialBeginWheelScopeMethod?.Invoke(radial, new[] { wheel });
                    cancelMethod.Invoke(wheel, null);
                    released++;
                }
                catch (Exception exception)
                {
                    _log.LogWarning(
                        "[BF-FOLLOWER-CONVERSATION] RELEASE_OTHER_FAILED error=" +
                        Sanitize(Unwrap(exception).Message));
                }
                finally
                {
                    RestoreExecutionScope(scope);
                }
            }

            return released;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-CONVERSATION] SERIALIZE_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
            return 0;
        }
    }

    private void NormalizeActiveConversation()
    {
        if (_activeConversationSession != null &&
            !SessionStillRegistered(_activeConversationSession))
        {
            _activeConversationSession = null;
        }
    }

    private bool SessionStillRegistered(object session)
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
            object? candidate = sessionsObject is IDictionary
                ? entry
                : ReadMemberValue(entry, "Value") ?? entry;
            if (ReferenceEquals(candidate, session))
            {
                return true;
            }
        }

        return false;
    }

    private static void RestoreExecutionScope(object? scope)
    {
        if (scope == null)
        {
            return;
        }

        try
        {
            scope.GetType()
                .GetMethod("Restore", InstanceFlags)?
                .Invoke(scope, null);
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
        int postfixPriority,
        string? finalizerName,
        int finalizerPriority)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerConversationSerializationController),
                    prefixName)
                {
                    priority = prefixPriority
                };

            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerConversationSerializationController),
                    postfixName)
                {
                    priority = postfixPriority
                };

            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(
                    typeof(FollowerConversationSerializationController),
                    finalizerName)
                {
                    priority = finalizerPriority
                };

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
                "[BF-FOLLOWER-CONVERSATION] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
            return false;
        }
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

    private static bool SameUnityObject(object? left, object? right)
    {
        if (left == null || right == null)
        {
            return false;
        }

        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is Object leftObject && right is Object rightObject)
        {
            return leftObject != null &&
                rightObject != null &&
                leftObject.GetInstanceID() == rightObject.GetInstanceID();
        }

        return false;
    }

    private static string FormatOwner(object? session)
    {
        object? owner = ReadMemberValue(session, "Owner");
        if (owner is Object unityObject && unityObject != null)
        {
            return Sanitize(owner.GetType().FullName) + ":" +
                Sanitize(unityObject.name) + "#" +
                unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
        }

        return owner == null ? "<null>" : Sanitize(owner.ToString());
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

    private readonly struct PendingCloseState
    {
        internal static readonly PendingCloseState Inactive = new(null);

        internal PendingCloseState(object? session)
        {
            Session = session;
        }

        internal object? Session { get; }
        internal bool Active => Session != null;
    }
}
