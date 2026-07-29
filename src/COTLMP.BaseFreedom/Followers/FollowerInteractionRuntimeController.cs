using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Followers;

internal sealed class FollowerInteractionRuntimeController : IDisposable
{
    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private static FollowerInteractionRuntimeController? _active;

    private readonly List<MethodBase> _patchedMethods = new();
    private readonly Dictionary<int, object> _executingInteractions = new();
    private bool _started;

    internal FollowerInteractionRuntimeController(Harmony harmony, ManualLogSource log)
    {
        _harmony = harmony;
        _log = log;
    }

    internal void Start()
    {
        if (_started)
        {
            return;
        }

        MethodBase? eligibility =
            FollowerInteractionEligibilityController.Install(_harmony, _log);
        if (eligibility != null)
        {
            _patchedMethods.Add(eligibility);
        }

        Patch(
            FollowerConversationWaitPatch.TargetMethod,
            typeof(FollowerConversationWaitPatch),
            "Prefix",
            null,
            null);

        Patch(
            FollowerConversationCameraPatch.TargetMethod,
            typeof(FollowerConversationCameraPatch),
            "Prefix",
            "Postfix",
            "Finalizer");

        Patch(
            FollowerHideOtherFollowersPatch.TargetMethod,
            typeof(FollowerHideOtherFollowersPatch),
            "Prefix",
            null,
            null);

        Patch(
            FollowerShowOtherFollowersPatch.TargetMethod,
            typeof(FollowerShowOtherFollowersPatch),
            "Prefix",
            null,
            null);

        Patch(
            FollowerResetMainPlayerPatch.TargetMethod,
            typeof(FollowerResetMainPlayerPatch),
            "Prefix",
            null,
            null);

        Patch(
            ResolveFollowerCommandMethod,
            typeof(FollowerInteractionRuntimeController),
            nameof(CommandExecutionPrefix),
            null,
            null);

        PatchFollowerCloseMethods();

        _active = this;
        _started = _patchedMethods.Count > 0;
        _log.LogInfo(
            $"[BF-FOLLOWER] RUNTIME_SCOPE_STARTED patched={_patchedMethods.Count} " +
            "cameraWait=local-bypass cameraConversation=shared " +
            "commandLifetime=until-original-close resetMainPlayer=local-suppression");
    }

    internal void Tick()
    {
        if (!_started || _executingInteractions.Count == 0)
        {
            return;
        }

        foreach (KeyValuePair<int, object> pair in _executingInteractions.ToArray())
        {
            if (!FollowerInteractionRuntimeState.TryKeepSessionAlive(pair.Value))
            {
                _executingInteractions.Remove(pair.Key);
            }
        }
    }

    public void Dispose()
    {
        _executingInteractions.Clear();
        _patchedMethods.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }
    }

    private void PatchFollowerCloseMethods()
    {
        Type interactionType = AccessTools.TypeByName("interaction_FollowerInteraction") ??
            throw new TypeLoadException("interaction_FollowerInteraction");

        foreach (MethodInfo closeMethod in interactionType
                     .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                     .Where(method =>
                         string.Equals(method.Name, "Close", StringComparison.Ordinal)))
        {
            try
            {
                _harmony.Patch(
                    closeMethod,
                    postfix: new HarmonyMethod(
                        typeof(FollowerInteractionRuntimeController),
                        nameof(CommandClosePostfix)));
                _patchedMethods.Add(closeMethod);
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    $"[BF-FOLLOWER] RUNTIME_PATCH_FAILED patch=Close/{closeMethod.GetParameters().Length} " +
                    $"error={Sanitize(exception.Message)}");
            }
        }
    }

    private static MethodBase ResolveFollowerCommandMethod()
    {
        Type interactionType = AccessTools.TypeByName("interaction_FollowerInteraction") ??
            throw new TypeLoadException("interaction_FollowerInteraction");

        return interactionType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(
                    method.Name,
                    "OnFollowerCommandFinalized",
                    StringComparison.Ordinal) &&
                method.GetParameters().Length == 1) ??
            throw new MissingMethodException(
                interactionType.FullName,
                "OnFollowerCommandFinalized");
    }

    private static void CommandExecutionPrefix(object __instance)
    {
        FollowerInteractionRuntimeController? active = _active;
        if (active == null ||
            !FollowerInteractionRuntimeState.IsLocalInteraction(__instance))
        {
            return;
        }

        active._executingInteractions[GetObjectId(__instance)] = __instance;
    }

    private static void CommandClosePostfix(object __instance)
    {
        _active?._executingInteractions.Remove(GetObjectId(__instance));
    }

    private static int GetObjectId(object instance)
    {
        return instance is UnityEngine.Object unityObject
            ? unityObject.GetInstanceID()
            : instance.GetHashCode();
    }

    private void Patch(
        Func<MethodBase> targetResolver,
        Type patchType,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        try
        {
            MethodBase target = targetResolver();
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(patchType, prefixName);
            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(patchType, postfixName);
            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(patchType, finalizerName);

            _harmony.Patch(target, prefix, postfix, finalizer: finalizer);
            _patchedMethods.Add(target);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-FOLLOWER] RUNTIME_PATCH_FAILED patch={patchType.Name} " +
                $"error={Sanitize(exception.Message)}");
        }
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "empty"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}

internal static class FollowerInteractionRuntimeState
{
    private const string InteractionTypeFragment = "interaction_FollowerInteraction";

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly FieldInfo? ActiveControllerField =
        typeof(IndependentFollowerInteractionController).GetField("_active", StaticFlags);

    private static readonly FieldInfo? SessionsField =
        typeof(IndependentFollowerInteractionController).GetField("_sessions", InstanceFlags);

    private static readonly FieldInfo? LocalConversationSessionField =
        typeof(IndependentFollowerInteractionController).GetField(
            "_localConversationSession",
            InstanceFlags);

    private static readonly Dictionary<Type, FieldInfo?> SessionInteractionFields = new();

    internal static bool HasLocalSession()
    {
        object? controller = ActiveControllerField?.GetValue(null);
        object? sessions = controller == null ? null : SessionsField?.GetValue(controller);
        object? count = sessions?.GetType()
            .GetProperty("Count", InstanceFlags)?
            .GetValue(sessions);

        try
        {
            return count != null && Convert.ToInt32(count) > 0;
        }
        catch
        {
            return false;
        }
    }

    internal static bool HasLocalConversation()
    {
        object? controller = ActiveControllerField?.GetValue(null);
        return controller != null &&
            LocalConversationSessionField?.GetValue(controller) != null;
    }

    internal static bool IsLocalInteraction(object? interaction)
    {
        return interaction != null && FindSession(interaction) != null;
    }

    private static object? FindSession(object interaction)
    {
        object? controller = ActiveControllerField?.GetValue(null);
        object? sessions = controller == null ? null : SessionsField?.GetValue(controller);
        if (sessions is not IEnumerable enumerable)
        {
            return null;
        }

        foreach (object? entry in enumerable)
        {
            object? session = ReadDictionaryEntryValue(entry);
            if (session == null)
            {
                continue;
            }

            Type sessionType = session.GetType();
            if (!SessionInteractionFields.TryGetValue(sessionType, out FieldInfo? interactionField))
            {
                interactionField = sessionType.GetField("<Interaction>k__BackingField", InstanceFlags) ??
                    sessionType.GetField("Interaction", InstanceFlags);
                SessionInteractionFields[sessionType] = interactionField;
            }

            object? sessionInteraction = interactionField?.GetValue(session);
            if (ReferenceEquals(sessionInteraction, interaction))
            {
                return session;
            }
        }

        return null;
    }

    internal static bool TryKeepSessionAlive(object interaction)
    {
        object? session = FindSession(interaction);
        if (session == null)
        {
            return false;
        }

        try
        {
            PropertyInfo? closingProperty = session.GetType().GetProperty(
                "ClosingSince",
                InstanceFlags);
            if (closingProperty?.CanWrite == true)
            {
                closingProperty.SetValue(session, 0.0f);
                return true;
            }

            FieldInfo? closingField = session.GetType().GetField(
                "<ClosingSince>k__BackingField",
                InstanceFlags);
            if (closingField != null)
            {
                closingField.SetValue(session, 0.0f);
                return true;
            }
        }
        catch
        {
        }

        return false;
    }

    internal static bool ShouldSuppressInteractionGlobalReset()
    {
        return HasLocalConversation() ||
            (HasLocalSession() && StackContainsTypeFragment(InteractionTypeFragment));
    }

    private static object? ReadDictionaryEntryValue(object? entry)
    {
        if (entry == null)
        {
            return null;
        }

        Type type = entry.GetType();
        return type.GetProperty("Value", InstanceFlags)?.GetValue(entry) ??
            type.GetField("value", InstanceFlags)?.GetValue(entry);
    }

    private static bool StackContainsTypeFragment(string fragment)
    {
        try
        {
            StackFrame[]? frames = new StackTrace(skipFrames: 2, fNeedFileInfo: false).GetFrames();
            if (frames == null)
            {
                return false;
            }

            int count = Math.Min(frames.Length, 32);
            for (int index = 0; index < count; index++)
            {
                Type? declaringType = frames[index].GetMethod()?.DeclaringType;
                string typeName = declaringType?.FullName ?? declaringType?.Name ?? string.Empty;
                if (typeName.IndexOf(fragment, StringComparison.Ordinal) >= 0)
                {
                    return true;
                }
            }
        }
        catch
        {
        }

        return false;
    }
}

internal static class FollowerConversationWaitPatch
{
    internal static MethodBase TargetMethod()
    {
        Type conversationType = AccessTools.TypeByName("MMTools.MMConversation") ??
            throw new TypeLoadException("MMTools.MMConversation");

        return conversationType
            .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "WaitForCameraToStop", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1) ??
            throw new MissingMethodException(
                conversationType.FullName,
                "WaitForCameraToStop");
    }

    private static bool Prefix(object[]? __args, ref IEnumerator __result)
    {
        if (!FollowerInteractionRuntimeState.HasLocalConversation())
        {
            return true;
        }

        Action? callback = __args != null && __args.Length > 0
            ? __args[0] as Action
            : null;

        __result = InvokeWithoutCameraWait(callback);
        return false;
    }

    private static IEnumerator InvokeWithoutCameraWait(Action? callback)
    {
        callback?.Invoke();
        yield break;
    }
}

internal static class FollowerConversationCameraPatch
{
    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FieldInfo? _conversationPlayingField;

    internal static MethodBase TargetMethod()
    {
        Type cameraType = AccessTools.TypeByName("CameraFollowTarget") ??
            throw new TypeLoadException("CameraFollowTarget");

        return cameraType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "LateUpdate", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0) ??
            throw new MissingMethodException(cameraType.FullName, "LateUpdate");
    }

    private static void Prefix(out bool __state)
    {
        __state = false;
        if (!FollowerInteractionRuntimeState.HasLocalConversation())
        {
            return;
        }

        Type? conversationType = AccessTools.TypeByName("MMTools.MMConversation");
        _conversationPlayingField ??= conversationType?.GetField("isPlaying", StaticFlags);
        if (_conversationPlayingField?.GetValue(null) is not true)
        {
            return;
        }

        _conversationPlayingField.SetValue(null, false);
        __state = true;
    }

    private static void Postfix(bool __state)
    {
        RestoreConversationFlag(__state);
    }

    private static Exception? Finalizer(Exception? __exception, bool __state)
    {
        RestoreConversationFlag(__state);
        return __exception;
    }

    private static void RestoreConversationFlag(bool modified)
    {
        if (modified)
        {
            _conversationPlayingField?.SetValue(null, true);
        }
    }
}

internal static class FollowerHideOtherFollowersPatch
{
    internal static MethodBase TargetMethod()
    {
        Type interactionType = AccessTools.TypeByName("interaction_FollowerInteraction") ??
            throw new TypeLoadException("interaction_FollowerInteraction");

        return interactionType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "HideOtherFollowers", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0) ??
            throw new MissingMethodException(interactionType.FullName, "HideOtherFollowers");
    }

    private static bool Prefix(object __instance)
    {
        return !FollowerInteractionRuntimeState.IsLocalInteraction(__instance);
    }
}

internal static class FollowerShowOtherFollowersPatch
{
    internal static MethodBase TargetMethod()
    {
        Type interactionType = AccessTools.TypeByName("interaction_FollowerInteraction") ??
            throw new TypeLoadException("interaction_FollowerInteraction");

        return interactionType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "ShowOtherFollowers", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0) ??
            throw new MissingMethodException(interactionType.FullName, "ShowOtherFollowers");
    }

    private static bool Prefix(object __instance)
    {
        return !FollowerInteractionRuntimeState.IsLocalInteraction(__instance);
    }
}

internal static class FollowerResetMainPlayerPatch
{
    internal static MethodBase TargetMethod()
    {
        Type playerType = AccessTools.TypeByName("PlayerFarming") ??
            throw new TypeLoadException("PlayerFarming");

        return playerType
            .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "ResetMainPlayer", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0) ??
            throw new MissingMethodException(playerType.FullName, "ResetMainPlayer");
    }

    private static bool Prefix()
    {
        return !FollowerInteractionRuntimeState.ShouldSuppressInteractionGlobalReset();
    }
}
