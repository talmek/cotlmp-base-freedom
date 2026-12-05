using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerInteractionEligibilityController
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    internal static MethodBase? Install(Harmony harmony, ManualLogSource log)
    {
        MethodBase? target = typeof(IndependentFollowerInteractionController).GetMethod(
            "TryClassifyRoutineFollower",
            InstanceFlags);

        if (target == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER] ELIGIBILITY_PATCH_FAILED reason=classification-method-missing");
            return null;
        }

        try
        {
            harmony.Patch(
                target,
                prefix: new HarmonyMethod(
                    typeof(FollowerInteractionEligibilityController),
                    nameof(Prefix)));

            log.LogInfo(
                "[BF-FOLLOWER] ELIGIBILITY_PATCHED mode=exact-original-branch-matrix");
            return target;
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER] ELIGIBILITY_PATCH_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
            return null;
        }
    }

    private static bool Prefix(
        object interaction,
        object follower,
        ref string taskType,
        ref string reason,
        ref bool __result)
    {
        __result = TryClassify(
            interaction,
            follower,
            out taskType,
            out reason);

        return false;
    }

    private static bool TryClassify(
        object interaction,
        object follower,
        out string taskType,
        out string reason)
    {
        taskType = string.Empty;
        reason = string.Empty;

        if (ReadMemberValue(interaction, "lightningIncoming") is true)
        {
            reason = "lightning-event";
            return false;
        }

        object? brain = ReadMemberValue(follower, "Brain");
        object? info = brain == null ? null : ReadMemberValue(brain, "Info");
        if (brain == null || info == null)
        {
            reason = "brain-or-info-missing";
            return false;
        }

        taskType = ReadMemberValue(brain, "CurrentTaskType")?.ToString() ?? string.Empty;
        string cursedState = ReadMemberValue(info, "CursedState")?.ToString() ?? string.Empty;
        bool sleeping = IsFollowerSleeping(brain, taskType);

        if (string.Equals(taskType, "Floating", StringComparison.Ordinal))
        {
            reason = "special-task-Floating";
            return false;
        }

        if (string.Equals(taskType, "GetPlayerAttention", StringComparison.Ordinal))
        {
            object? currentTask = ReadMemberValue(brain, "CurrentTask");
            string complaint =
                (currentTask == null ? null : ReadMemberValue(currentTask, "ComplaintType"))
                    ?.ToString() ??
                string.Empty;

            if (!string.Equals(complaint, "ShowTwitchMessage", StringComparison.Ordinal))
            {
                reason = "attention-conversation-" + complaint;
                return false;
            }
        }

        if (InvokeBoolean(brain, "CanGiveSin"))
        {
            reason = "can-give-sin";
            return false;
        }

        if (InvokeBoolean(brain, "CanLevelUp"))
        {
            reason = "level-up-ready";
            return false;
        }

        if (IsTutorialActive())
        {
            reason = "tutorial-active";
            return false;
        }

        if (HasImmediateFollowerConversation(info))
        {
            reason = "quest-or-scripted-conversation";
            return false;
        }

        if (!sleeping &&
            string.Equals(cursedState, "Injured", StringComparison.Ordinal) &&
            (!TryReadDataManagerBoolean("InjuredFollowerSpoken", out bool injuredSpoken) ||
             !injuredSpoken))
        {
            reason = "first-injured-dialogue";
            return false;
        }

        if (!sleeping &&
            string.Equals(cursedState, "OldAge", StringComparison.Ordinal) &&
            (!TryReadDataManagerBoolean("OldFollowerSpoken", out bool oldSpoken) ||
             !oldSpoken))
        {
            reason = "first-old-age-dialogue";
            return false;
        }

        if (string.Equals(taskType, "LeaveCult", StringComparison.Ordinal) &&
            !string.Equals(cursedState, "Dissenter", StringComparison.Ordinal) &&
            HasTrait(info, "Spy"))
        {
            reason = "spy-catch-sequence";
            return false;
        }

        if (!sleeping &&
            HasTrait(info, "Poet") &&
            ReadFloatMember(ReadMemberValue(brain, "_directInfoAccess"), "PoemProgress") >= 240.0f)
        {
            reason = "poem-reward-sequence";
            return false;
        }

        if (!TryValidateDefaultCommands(follower, out reason))
        {
            return false;
        }

        return true;
    }

    private static bool TryValidateDefaultCommands(
        object follower,
        out string reason)
    {
        reason = string.Empty;

        try
        {
            Type? groupsType = AccessTools.TypeByName("FollowerCommandGroups");
            MethodInfo? defaultCommands = groupsType?
                .GetMethods(StaticFlags)
                .FirstOrDefault(method =>
                    string.Equals(method.Name, "DefaultCommands", StringComparison.Ordinal) &&
                    method.GetParameters().Length == 1 &&
                    method.GetParameters()[0].ParameterType.Name == "Follower");

            if (defaultCommands == null)
            {
                reason = "default-command-contract-missing";
                return false;
            }

            object? result = defaultCommands.Invoke(null, new[] { follower });
            if (result is not IList commands)
            {
                reason = "default-command-result-missing";
                return false;
            }

            return ValidateCommandTree(commands, out reason);
        }
        catch (Exception exception)
        {
            reason = "default-command-build-failed-" + Sanitize(Unwrap(exception).Message);
            return false;
        }
    }

    private static bool ValidateCommandTree(
        IList commands,
        out string reason)
    {
        reason = string.Empty;

        foreach (object? item in commands)
        {
            if (item == null)
            {
                continue;
            }

            string command = ReadMemberValue(item, "Command")?.ToString() ?? string.Empty;
            if (!ValidateCommand(command, out reason))
            {
                return false;
            }

            if (ReadMemberValue(item, "SubCommands") is IList subCommands &&
                !ValidateCommandTree(subCommands, out reason))
            {
                return false;
            }

            string subCommand = ReadMemberValue(item, "SubCommand")?.ToString() ?? string.Empty;
            if (!ValidateCommand(subCommand, out reason))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ValidateCommand(
        string command,
        out string reason)
    {
        reason = string.Empty;
        if (string.IsNullOrEmpty(command))
        {
            return true;
        }

        if (FollowerLocalScopePolicy.RequiresOriginalPath(command))
        {
            reason = "progression-command-" + command;
            return false;
        }

        if (!FollowerLocalScopePolicy.IsSafeCommand(command))
        {
            reason = "unknown-command-" + command;
            return false;
        }

        return true;
    }

    private static bool IsTutorialActive()
    {
        object? dataManager = ResolveStaticSingleton("DataManager", "Instance");
        return dataManager != null && ReadMemberValue(dataManager, "InTutorial") is true;
    }

    private static bool HasImmediateFollowerConversation(object info)
    {
        if (!TryConvertInt(ReadMemberValue(info, "ID"), out int followerId))
        {
            return true;
        }

        object? dataManager = ResolveStaticSingleton("DataManager", "Instance");
        if (dataManager == null)
        {
            return true;
        }

        if (ReadMemberValue(dataManager, "Objectives") is IEnumerable objectives)
        {
            foreach (object? objective in objectives)
            {
                if (objective == null ||
                    !string.Equals(
                        objective.GetType().Name,
                        "Objectives_TalkToFollower",
                        StringComparison.Ordinal))
                {
                    continue;
                }

                if (TryConvertInt(
                        ReadMemberValue(objective, "TargetFollower"),
                        out int targetFollower) &&
                    targetFollower == followerId)
                {
                    return true;
                }
            }
        }

        try
        {
            Type? questsType = AccessTools.TypeByName("Quests");
            MethodInfo? getQuests = questsType?
                .GetMethods(StaticFlags)
                .FirstOrDefault(method =>
                    string.Equals(
                        method.Name,
                        "GetUnCompletedFollowerQuests",
                        StringComparison.Ordinal) &&
                    method.GetParameters().Length == 2);

            if (getQuests == null)
            {
                return true;
            }

            object? result = getQuests.Invoke(
                null,
                new object[] { followerId, string.Empty });

            if (result is not IEnumerable quests)
            {
                return true;
            }

            foreach (object? quest in quests)
            {
                if (quest == null ||
                    !string.Equals(
                        quest.GetType().Name,
                        "Objectives_TalkToFollower",
                        StringComparison.Ordinal))
                {
                    continue;
                }

                string responseTerm =
                    ReadMemberValue(quest, "ResponseTerm")?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(responseTerm))
                {
                    return true;
                }
            }
        }
        catch
        {
            return true;
        }

        return false;
    }

    private static bool TryReadDataManagerBoolean(
        string memberName,
        out bool value)
    {
        value = false;

        try
        {
            object? dataManager = ResolveStaticSingleton("DataManager", "Instance");
            object? raw = dataManager == null
                ? null
                : ReadMemberValue(dataManager, memberName);

            if (raw is not bool boolean)
            {
                return false;
            }

            value = boolean;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsFollowerSleeping(
        object brain,
        string taskType)
    {
        if (!string.Equals(taskType, "Sleep", StringComparison.Ordinal) &&
            !string.Equals(taskType, "SleepBedRest", StringComparison.Ordinal))
        {
            return false;
        }

        object? currentTask = ReadMemberValue(brain, "CurrentTask");
        if (currentTask == null)
        {
            return true;
        }

        string taskState = ReadMemberValue(currentTask, "State")?.ToString() ?? string.Empty;
        if (!string.Equals(taskState, "Doing", StringComparison.Ordinal))
        {
            return false;
        }

        if (string.Equals(taskType, "SleepBedRest", StringComparison.Ordinal))
        {
            return true;
        }

        return ReadMemberValue(currentTask, "isAwake") is not true;
    }

    private static bool HasTrait(
        object info,
        string traitName)
    {
        if (ReadMemberValue(info, "Traits") is not IEnumerable traits)
        {
            return false;
        }

        foreach (object? trait in traits)
        {
            if (trait != null &&
                string.Equals(
                    trait.ToString(),
                    traitName,
                    StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static bool InvokeBoolean(
        object instance,
        string methodName)
    {
        try
        {
            MethodInfo? method = instance.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(candidate =>
                    string.Equals(
                        candidate.Name,
                        methodName,
                        StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == 0);

            return method?.Invoke(instance, null) is true;
        }
        catch
        {
            return false;
        }
    }

    private static object? ResolveStaticSingleton(
        string typeName,
        string memberName)
    {
        Type? type = AccessTools.TypeByName(typeName);
        if (type == null)
        {
            return null;
        }

        return type.GetProperty(memberName, StaticFlags)?.GetValue(null) ??
            type.GetField(memberName, StaticFlags)?.GetValue(null);
    }

    private static object? ReadMemberValue(
        object instance,
        string memberName)
    {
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

    private static float ReadFloatMember(
        object? instance,
        string memberName)
    {
        if (instance == null)
        {
            return 0.0f;
        }

        object? value = ReadMemberValue(instance, memberName);
        if (value == null)
        {
            return 0.0f;
        }

        try
        {
            return Convert.ToSingle(value, CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0.0f;
        }
    }

    private static bool TryConvertInt(
        object? value,
        out int result)
    {
        try
        {
            result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            result = 0;
            return false;
        }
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
