using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Prevents the base local-interaction bookkeeping loop from alternating the singleton navigator
/// owner while multiple follower sessions overlap. Per-wheel owner scoping is handled by
/// FollowerInteractionRadialIsolationController around each stock radial Update / MoveNext call.
/// </summary>
internal static class FollowerInteractionBaseOwnerGuardPatch
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static ManualLogSource? _log;
    private static PluginConfig? _config;
    private static FieldInfo? _sessionsField;
    private static string _reportedMode = string.Empty;

    internal static void Install(
        Harmony harmony,
        ManualLogSource log,
        PluginConfig config)
    {
        Type controllerType = typeof(IndependentFollowerInteractionController);
        MethodInfo? keepOwnerInput = controllerType.GetMethod(
            "KeepOwnerInput",
            InstanceFlags);
        _sessionsField = controllerType.GetField(
            "_sessions",
            InstanceFlags);

        if (keepOwnerInput == null || _sessionsField == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_FAILED " +
                "reason=interaction-controller-contract-missing");
            return;
        }

        try
        {
            _log = log;
            _config = config;
            harmony.Patch(
                keepOwnerInput,
                prefix: new HarmonyMethod(
                    typeof(FollowerInteractionBaseOwnerGuardPatch),
                    nameof(Prefix)));

            log.LogInfo(
                "[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_STARTED " +
                "policy=active-wheel-or-local-conversation-only-during-overlap");
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private static bool Prefix(
        object __instance,
        object[] __args)
    {
        if (_config?.IndependentFollowerInteractionsEnabled.Value != true ||
            __args.Length == 0 ||
            __args[0] == null)
        {
            return true;
        }

        SessionOverlap overlap = InspectSessions(__instance);
        if (overlap.TotalLocalSessions <= 1)
        {
            ReportMode(string.Empty, overlap);
            return true;
        }

        object currentSession = __args[0];
        bool currentHasActiveWheel = HasActiveWheel(currentSession);
        bool currentHasLocalConversation =
            ReadMemberValue(currentSession, "LocalConversation") is true;

        if (overlap.ActiveWheels >= 2)
        {
            ReportMode("dual-wheel-instance-scope", overlap);
            return false;
        }

        if (overlap.ActiveWheels == 1)
        {
            ReportMode("single-wheel-during-overlap", overlap);
            return currentHasActiveWheel;
        }

        ReportMode("conversation-only-during-overlap", overlap);
        return currentHasLocalConversation;
    }

    private static SessionOverlap InspectSessions(object controller)
    {
        try
        {
            object? sessionsObject = _sessionsField?.GetValue(controller);
            if (sessionsObject == null)
            {
                return default;
            }

            IEnumerable values = sessionsObject is IDictionary dictionary
                ? dictionary.Values
                : sessionsObject as IEnumerable ?? Array.Empty<object>();

            int total = 0;
            int wheels = 0;
            int conversations = 0;

            foreach (object? entry in values)
            {
                object? session = sessionsObject is IDictionary
                    ? entry
                    : ReadMemberValue(entry, "Value") ?? entry;
                if (session == null || ReadMemberValue(session, "GlobalFallback") is true)
                {
                    continue;
                }

                object? interaction = ReadMemberValue(session, "Interaction");
                object? owner = ReadMemberValue(session, "Owner");
                if (!IsUnityObjectAlive(interaction) || !IsUnityObjectAlive(owner))
                {
                    continue;
                }

                total++;
                if (HasActiveWheel(session))
                {
                    wheels++;
                }
                if (ReadMemberValue(session, "LocalConversation") is true)
                {
                    conversations++;
                }
            }

            return new SessionOverlap(total, wheels, conversations);
        }
        catch
        {
            return default;
        }
    }

    private static bool HasActiveWheel(object session)
    {
        object? wheel = ReadMemberValue(session, "Wheel");
        if (!IsUnityObjectAlive(wheel))
        {
            return false;
        }

        return wheel is not Component component ||
            component.gameObject.activeInHierarchy;
    }

    private static void ReportMode(
        string mode,
        SessionOverlap overlap)
    {
        if (string.Equals(_reportedMode, mode, StringComparison.Ordinal))
        {
            return;
        }

        _reportedMode = mode;
        if (string.IsNullOrEmpty(mode))
        {
            return;
        }

        _log?.LogInfo(
            "[BF-FOLLOWER-RADIAL] BASE_OWNER_UPDATES_FILTERED mode=" +
            mode +
            " sessions=" +
            overlap.TotalLocalSessions.ToString(CultureInfo.InvariantCulture) +
            " wheels=" +
            overlap.ActiveWheels.ToString(CultureInfo.InvariantCulture) +
            " conversations=" +
            overlap.LocalConversations.ToString(CultureInfo.InvariantCulture));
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

    private static bool IsUnityObjectAlive(object? value)
    {
        if (value == null)
        {
            return false;
        }

        return value is not UnityEngine.Object unityObject || unityObject != null;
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

    private readonly struct SessionOverlap
    {
        internal SessionOverlap(
            int totalLocalSessions,
            int activeWheels,
            int localConversations)
        {
            TotalLocalSessions = totalLocalSessions;
            ActiveWheels = activeWheels;
            LocalConversations = localConversations;
        }

        internal int TotalLocalSessions { get; }
        internal int ActiveWheels { get; }
        internal int LocalConversations { get; }
    }
}