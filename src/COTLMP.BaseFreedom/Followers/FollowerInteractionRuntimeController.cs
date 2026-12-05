using System;
using System.Collections;
using System.Collections.Generic;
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
    private readonly List<int> _expiredBuffer = new(4);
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
            nameof(CommandExecutionFinalizer));

        PatchFollowerCloseMethods();

        // The real global boundary: GameManager.OnConversationNew freezes every player and clears
        // the camera targets. Neutralising MMConversation.isPlaying alone never stopped either.
        _patchedMethods.AddRange(FollowerConversationBoundaryPatch.Install(_harmony, _log));

        _active = this;
        _started = _patchedMethods.Count > 0;
        _log.LogInfo(
            $"[BF-FOLLOWER] RUNTIME_SCOPE_STARTED patched={_patchedMethods.Count} " +
            "cameraWait=local-bypass cameraConversation=owner-scoped-boundary " +
            "otherPlayer=stays-active commandLifetime=until-original-close " +
            "resetMainPlayer=local-suppression");
    }

    internal void Tick()
    {
        if (!_started || _executingInteractions.Count == 0)
        {
            return;
        }

        // Reusable buffer: this runs every frame while a command is executing, and ToArray()
        // allocated a fresh array of the whole dictionary each time.
        _expiredBuffer.Clear();

        foreach (KeyValuePair<int, object> pair in _executingInteractions)
        {
            if (!FollowerInteractionRuntimeState.TryKeepSessionAlive(pair.Value))
            {
                _expiredBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _expiredBuffer.Count; index++)
        {
            _executingInteractions.Remove(_expiredBuffer[index]);
        }

        _expiredBuffer.Clear();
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

    private static void CommandExecutionPrefix(object __instance, out bool __state)
    {
        __state = false;

        FollowerInteractionRuntimeController? active = _active;
        if (active == null ||
            !FollowerInteractionRuntimeState.IsLocalInteraction(__instance))
        {
            return;
        }

        active._executingInteractions[GetObjectId(__instance)] = __instance;

        // Typed marker for "we are inside a follower command", replacing a StackTrace walk.
        FollowerCommandScope.Enter();
        __state = true;
    }

    private static Exception? CommandExecutionFinalizer(Exception? __exception, bool __state)
    {
        if (__state)
        {
            FollowerCommandScope.Exit();
        }

        return __exception;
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

/// <summary>
/// Typed marker for "a follower command is executing on this thread".
///
/// Replaces a per-call <c>new StackTrace(...)</c> walk that searched the frames for the interaction
/// type name. A stack trace on a gameplay path is exactly the kind of work this project forbids, and
/// it ran on every <c>PlayerFarming.ResetMainPlayer</c>.
/// </summary>
internal static class FollowerCommandScope
{
    [ThreadStatic]
    private static int _depth;

    internal static bool IsActive => _depth > 0;

    internal static void Enter()
    {
        _depth++;
    }

    internal static void Exit()
    {
        if (_depth > 0)
        {
            _depth--;
        }
    }

    internal static void Reset()
    {
        _depth = 0;
    }
}

internal static class FollowerInteractionRuntimeState
{
    // These are read from Harmony patches sitting on per-frame stock methods, so they must be plain
    // field reads. They used to reflect over IndependentFollowerInteractionController — a type in
    // this same assembly — and HasLocalSession performed a GetProperty("Count") lookup plus a boxing
    // Convert.ToInt32 on every call.
    internal static bool HasLocalSession()
    {
        IndependentFollowerInteractionController? controller =
            IndependentFollowerInteractionController.Active;
        return controller != null && controller.Sessions.Count > 0;
    }

    internal static bool HasLocalConversation()
    {
        IndependentFollowerInteractionController? controller =
            IndependentFollowerInteractionController.Active;
        return controller != null && controller.HasLocalConversation;
    }

    /// <summary>Owner of the local conversation, or null when none is running.</summary>
    internal static object? LocalConversationOwner()
    {
        return IndependentFollowerInteractionController.Active?.LocalConversationSession?.Owner;
    }

    /// <summary>
    /// True while a routine follower interaction owned by a local player is in progress.
    ///
    /// This is the window the global conversation boundary has to cover, and it is wider than
    /// <see cref="HasLocalConversation"/>: <c>_localConversationSession</c> is only set when the
    /// stock conversation-play method is intercepted, and a routine command such as Pray never goes
    /// through it — it calls <c>GameManager.OnConversationNext</c> directly to frame the follower.
    /// The 0.19.3 session proved that: the wheel opened, the interaction logged
    /// "SPeaker game object added", and every boundary prefix had fallen through to stock because
    /// no local conversation had been registered.
    ///
    /// The eligibility matrix routes quests, tutorials, level-up, rituals and scripted sequences to
    /// the stock path without ever creating a local session, so gating on the session is what keeps
    /// those untouched.
    /// </summary>
    internal static bool HasLocalRoutineScope()
    {
        return HasLocalConversation() || HasLocalSession();
    }

    /// <summary>
    /// Resolves the local owner this global call belongs to.
    ///
    /// <paramref name="candidate"/> is the <c>PlayerFarming</c> the stock method was given. It is
    /// only accepted when that player actually owns a local session — a quest started by the other
    /// player while a wheel is open must keep the stock global behaviour.
    /// </summary>
    internal static object? ResolveLocalOwner(object? candidate)
    {
        IndependentFollowerInteractionController? controller =
            IndependentFollowerInteractionController.Active;
        if (controller == null)
        {
            return null;
        }

        if (candidate != null)
        {
            foreach (FollowerLocalSession session in controller.Sessions)
            {
                if (!session.GlobalFallback && ReferenceEquals(session.Owner, candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        // No player named: usable only when exactly one local session could have produced the call.
        object? resolved = controller.LocalConversationSession?.Owner;
        if (resolved != null)
        {
            return resolved;
        }

        int matches = 0;
        foreach (FollowerLocalSession session in controller.Sessions)
        {
            if (session.GlobalFallback)
            {
                continue;
            }

            matches++;
            if (matches > 1)
            {
                return null;
            }

            resolved = session.Owner;
        }

        return matches == 1 ? resolved : null;
    }

    internal static bool IsLocalInteraction(object? interaction)
    {
        return interaction != null && FindSession(interaction) != null;
    }

    private static FollowerLocalSession? FindSession(object interaction)
    {
        IndependentFollowerInteractionController? controller =
            IndependentFollowerInteractionController.Active;
        if (controller == null)
        {
            return null;
        }

        foreach (FollowerLocalSession session in controller.Sessions)
        {
            if (ReferenceEquals(session.Interaction, interaction))
            {
                return session;
            }
        }

        return null;
    }

    // Called once per frame for every executing interaction. It used to resolve ClosingSince by
    // GetProperty and then GetField on every call, against a type in this same assembly.
    internal static bool TryKeepSessionAlive(object interaction)
    {
        FollowerLocalSession? session = FindSession(interaction);
        if (session == null)
        {
            return false;
        }

        session.ClosingSince = 0.0f;
        return true;
    }

    internal static bool ShouldSuppressInteractionGlobalReset()
    {
        return HasLocalConversation() ||
            (HasLocalSession() && FollowerCommandScope.IsActive);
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
