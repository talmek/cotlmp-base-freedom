using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerRoutineScopeConfigurator
{
    private const BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static bool _configured;

    internal static void Configure(ManualLogSource log)
    {
        if (_configured)
        {
            return;
        }

        Type controllerType = typeof(IndependentFollowerInteractionController);
        FieldInfo? rejectedField = controllerType.GetField("RejectedTaskTypes", StaticFlags);
        FieldInfo? allowedField = controllerType.GetField("AllowedLeafCommands", StaticFlags);

        if (rejectedField?.GetValue(null) is not HashSet<string> rejectedTasks ||
            allowedField?.GetValue(null) is not HashSet<string> allowedCommands)
        {
            log.LogWarning(
                "[BF-FOLLOWER] ROUTINE_SCOPE_FAILED reason=command-or-task-contract-missing");
            return;
        }

        rejectedTasks.Remove("Sleep");
        rejectedTasks.Remove("SleepBedRest");
        allowedCommands.Add("WakeUp");

        _configured = true;
        log.LogInfo(
            "[BF-FOLLOWER] ROUTINE_SCOPE sleep=true sleepBedRest=true wakeUp=true " +
            "special-followers-and-quests=original-path");
    }
}
