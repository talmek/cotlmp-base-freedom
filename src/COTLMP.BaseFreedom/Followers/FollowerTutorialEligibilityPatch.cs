using System;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerTutorialEligibilityPatch
{
    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    internal static MethodBase? Install(Harmony harmony, ManualLogSource log)
    {
        MethodInfo? target = typeof(FollowerInteractionEligibilityController).GetMethod(
            "IsTutorialActive",
            StaticFlags);

        if (target == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER] TUTORIAL_SCOPE_PATCH_FAILED reason=classification-helper-missing");
            return null;
        }

        try
        {
            harmony.Patch(
                target,
                prefix: new HarmonyMethod(
                    typeof(FollowerTutorialEligibilityPatch),
                    nameof(Prefix)));

            log.LogInfo(
                "[BF-FOLLOWER] TUTORIAL_SCOPE globalFlag=advisory " +
                "scriptedObjectives=true attentionTasks=true progressionCommands=true");
            return target;
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER] TUTORIAL_SCOPE_PATCH_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
            return null;
        }
    }

    private static bool Prefix(ref bool __result)
    {
        // DataManager.InTutorial is a broad save/session state and may remain true
        // while ordinary follower command wheels are already available. Concrete
        // tutorial and progression branches are still rejected by the eligibility
        // matrix before the local session is created.
        __result = false;
        return false;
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
            ? "empty"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
