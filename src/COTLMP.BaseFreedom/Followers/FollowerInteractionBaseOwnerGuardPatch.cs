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
/// Prevents the original local-interaction bookkeeping loop from alternating the singleton
/// navigator owner once two follower wheels are active. Per-wheel owner scoping is handled by
/// FollowerInteractionRadialIsolationController around each stock radial Update / MoveNext call.
/// </summary>
internal static class FollowerInteractionBaseOwnerGuardPatch
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static ManualLogSource? _log;
    private static PluginConfig? _config;
    private static FieldInfo? _sessionsField;
    private static bool _reportedSuppression;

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
                "policy=single-wheel-original-owner/dual-wheel-instance-scoped-owner");
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private static bool Prefix(object __instance)
    {
        if (_config?.IndependentFollowerInteractionsEnabled.Value != true)
        {
            return true;
        }

        int activeWheels = CountActiveWheels(__instance);
        if (activeWheels < 2)
        {
            _reportedSuppression = false;
            return true;
        }

        if (!_reportedSuppression)
        {
            _reportedSuppression = true;
            _log?.LogInfo(
                "[BF-FOLLOWER-RADIAL] BASE_OWNER_UPDATES_SUSPENDED " +
                "activeWheels=" +
                activeWheels.ToString(CultureInfo.InvariantCulture));
        }

        return false;
    }

    private static int CountActiveWheels(object controller)
    {
        try
        {
            object? sessionsObject = _sessionsField?.GetValue(controller);
            if (sessionsObject == null)
            {
                return 0;
            }

            IEnumerable values = sessionsObject is IDictionary dictionary
                ? dictionary.Values
                : sessionsObject as IEnumerable ?? Array.Empty<object>();

            int count = 0;
            foreach (object? entry in values)
            {
                object? session = sessionsObject is IDictionary
                    ? entry
                    : ReadMemberValue(entry, "Value") ?? entry;
                if (session == null || ReadMemberValue(session, "GlobalFallback") is true)
                {
                    continue;
                }

                object? wheel = ReadMemberValue(session, "Wheel");
                if (!IsUnityObjectAlive(wheel))
                {
                    continue;
                }

                if (wheel is Component component && !component.gameObject.activeInHierarchy)
                {
                    continue;
                }

                count++;
                if (count >= 2)
                {
                    return count;
                }
            }

            return count;
        }
        catch
        {
            return 0;
        }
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
}