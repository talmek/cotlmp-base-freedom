using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerInteractionModalSerializationPatch
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static ManualLogSource? _log;
    private static FieldInfo? _ownerControllerActiveField;
    private static MethodInfo? _serializeModalMethod;

    internal static void Install(
        Harmony harmony,
        ManualLogSource log)
    {
        Type? interactionType = AccessTools.TypeByName("interaction_FollowerInteraction");
        MethodInfo? commandFinalized = interactionType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(
                    method.Name,
                    "OnFollowerCommandFinalized",
                    StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        Type ownerControllerType = typeof(FollowerInteractionOwnerIsolationController);
        _ownerControllerActiveField = ownerControllerType.GetField(
            "_active",
            StaticFlags);
        _serializeModalMethod = ownerControllerType.GetMethod(
            "SerializeCurrentModal",
            InstanceFlags);

        if (commandFinalized == null ||
            _ownerControllerActiveField == null ||
            _serializeModalMethod == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER-MODAL] START_FAILED reason=command-or-owner-contract-missing");
            return;
        }

        try
        {
            harmony.Patch(
                commandFinalized,
                prefix: new HarmonyMethod(
                    typeof(FollowerInteractionModalSerializationPatch),
                    nameof(Prefix)));
            _log = log;
            log.LogInfo(
                "[BF-FOLLOWER-MODAL] STARTED commands=Surveillance,ViewTraits " +
                "policy=release-other-radial-before-global-summary");
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER-MODAL] START_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private static void Prefix(object[] __args)
    {
        if (__args.Length == 0 ||
            (!ContainsCommand(__args[0], "Surveillance") &&
             !ContainsCommand(__args[0], "ViewTraits")))
        {
            return;
        }

        try
        {
            object? active = _ownerControllerActiveField?.GetValue(null);
            if (active == null)
            {
                return;
            }

            _serializeModalMethod?.Invoke(active, null);
        }
        catch (Exception exception)
        {
            _log?.LogWarning(
                "[BF-FOLLOWER-MODAL] SERIALIZE_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private static bool ContainsCommand(
        object? value,
        string expected)
    {
        if (value == null)
        {
            return false;
        }

        if (value is IEnumerable values &&
            value is not string)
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
