using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

internal sealed class IndependentFollowerInteractionController : IDisposable
{
    private const string InteractionTypeName = "interaction_FollowerInteraction";
    private const string FollowerTypeName = "Follower";
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const string WheelTypeName =
        "Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController";
    private const string ConversationTypeName = "MMTools.MMConversation";
    private const string InteractorTypeName = "Interactor";
    private const float WheelScale = 0.72f;
    private const float DialogueScale = 0.86f;
    private const float WheelVerticalOffsetPixels = 155.0f;
    private const float CleanupGraceSeconds = 0.75f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags AllMethodFlags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly HashSet<string> AllowedLeafCommands = new(StringComparer.Ordinal)
    {
        "Bless",
        "Intimidate",
        "Surveillance",
        "Build",
        "CutTrees",
        "ForageBerries",
        "ClearWeeds",
        "ClearRubble",
        "WorshipAtShrine",
        "Cook_2",
        "Farmer_2",
        "FaithEnforcer",
        "TaxEnforcer",
        "Janitor_2",
        "Refiner_2",
        "Undertaker",
        "Brew",
        "Medic",
        "Rancher",
        "Logistics",
        "Handyman",
        "TraitManipulator",
        "MineRotstone"
    };

    private static readonly HashSet<string> RejectedTaskTypes = new(StringComparer.Ordinal)
    {
        "Floating",
        "GetPlayerAttention",
        "LeaveCult",
        "Sleep",
        "SleepBedRest"
    };

    private static readonly HashSet<string> RejectedTraitNames = new(StringComparer.Ordinal)
    {
        "Poet",
        "FluteLover",
        "Spy"
    };

    [ThreadStatic]
    private static int _localInteractionCallDepth;

    private static IndependentFollowerInteractionController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, LocalSession> _sessions = new();
    private readonly List<MethodBase> _patchedMethods = new();

    private Type? _interactionType;
    private Type? _followerType;
    private Type? _playerFarmingType;
    private Type? _wheelType;
    private Type? _conversationType;
    private Type? _interactorType;

    private FieldInfo? _interactionFollowerField;
    private FieldInfo? _interactionActivatedField;
    private FieldInfo? _interactionPlayerField;
    private FieldInfo? _conversationInstanceField;
    private FieldInfo? _conversationControlCameraField;
    private FieldInfo? _conversationSpeechBubbleField;
    private FieldInfo? _navigatorOwnerField;
    private PropertyInfo? _navigatorOwnerProperty;
    private PropertyInfo? _navigatorInstanceProperty;
    private MethodInfo? _stateGetComponentMethod;
    private MethodInfo? _interactorStateCheckMethod;
    private FieldInfo? _interactorOwnerField;
    private FieldInfo? _interactorStateField;
    private bool _started;
    private bool _warnedLayout;
    private LocalSession? _localConversationSession;

    internal IndependentFollowerInteractionController(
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

        _interactionType = AccessTools.TypeByName(InteractionTypeName);
        _followerType = AccessTools.TypeByName(FollowerTypeName);
        _playerFarmingType = AccessTools.TypeByName(PlayerFarmingTypeName);
        _wheelType = AccessTools.TypeByName(WheelTypeName);
        _conversationType = AccessTools.TypeByName(ConversationTypeName);
        _interactorType = AccessTools.TypeByName(InteractorTypeName);

        if (_interactionType == null ||
            _followerType == null ||
            _playerFarmingType == null ||
            _wheelType == null ||
            _conversationType == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER] Tipos centrais não encontrados. " +
                "As interações locais com seguidores permanecerão inativas.");
            return;
        }

        _interactionFollowerField = FindFieldInHierarchy(_interactionType, "follower");
        _interactionActivatedField = FindFieldInHierarchy(_interactionType, "Activated");
        _interactionPlayerField =
            FindFieldInHierarchy(_interactionType, "_playerFarming") ??
            FindFieldInHierarchy(_interactionType, "playerFarming");

        _conversationInstanceField = FindFieldInHierarchy(_conversationType, "mmConversation");
        _conversationControlCameraField = FindFieldInHierarchy(_conversationType, "ControlCamera");

        Type? navigatorType = AccessTools.TypeByName("src.UINavigator.UINavigatorNew");
        if (navigatorType != null)
        {
            _navigatorInstanceProperty = FindStaticPropertyInHierarchy(navigatorType, "Instance");
            _navigatorOwnerProperty = FindPropertyInHierarchy(navigatorType, "AllowInputOnlyFromPlayer");
            _navigatorOwnerField = FindFieldInHierarchy(navigatorType, "_allowInputOnlyFromPlayer");
        }

        MethodInfo? onInteract = FindMethodInHierarchy(_interactionType, "OnInteract", 1);
        MethodInfo? finalized = FindMethodInHierarchy(_interactionType, "OnFollowerCommandFinalized", 1);
        MethodInfo? levelUp = FindMethodInHierarchy(_interactionType, "LevelUpRoutine", 5);

        if (_interactionFollowerField == null ||
            _interactionActivatedField == null ||
            onInteract == null ||
            finalized == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER] O contrato refletido da interação principal mudou. " +
                "Nenhum patch funcional foi aplicado.");
            return;
        }

        Patch(
            onInteract,
            nameof(FollowerOnInteractPrefix),
            nameof(FollowerOnInteractPostfix),
            nameof(FollowerOnInteractFinalizer));

        Patch(
            finalized,
            nameof(FollowerCommandPrefix),
            null,
            null);

        if (levelUp != null)
        {
            Patch(levelUp, nameof(LevelUpPrefix), null, null);
        }

        PatchAllCloseMethods(_interactionType);
        PatchWheelMethods(_wheelType);
        PatchConversationMethods(_conversationType);
        PatchGlobalSideEffects();

        if (_interactorType != null)
        {
            PatchInteractor(_interactorType);
        }

        _active = this;
        _started = _patchedMethods.Count > 0;

        _log.LogInfo(
            $"[BF-FOLLOWER] STARTED patched={_patchedMethods.Count.ToString(CultureInfo.InvariantCulture)} " +
            "scope=normal-adult-routine-followers ui=owner-wheel-and-speech-bubble " +
            "camera=shared fallback=original-story-path");
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        LocalSession[] sessions = _sessions.Values.ToArray();
        foreach (LocalSession session in sessions)
        {
            if (!IsUnityObjectAlive(session.Interaction) ||
                !IsUnityObjectAlive(session.Owner) ||
                !IsUnityObjectAlive(session.Follower))
            {
                EndSession(session, "destroyed-object");
                continue;
            }

            KeepOwnerInput(session);

            if (IsUnityObjectAlive(session.Wheel))
            {
                PositionWheel(session);
            }

            if (ReferenceEquals(_localConversationSession, session))
            {
                KeepConversationLocal(session);
            }

            if (session.ClosingSince > 0.0f &&
                Time.unscaledTime - session.ClosingSince >= CleanupGraceSeconds &&
                !IsUnityObjectAlive(session.Wheel) &&
                !ReferenceEquals(_localConversationSession, session))
            {
                EndSession(session, "close-grace-complete");
            }
        }
    }

    public void Dispose()
    {
        foreach (LocalSession session in _sessions.Values.ToArray())
        {
            RestoreVisualScale(session);
        }

        _sessions.Clear();
        _patchedMethods.Clear();
        _localConversationSession = null;
        _localInteractionCallDepth = 0;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER] STOPPED");
    }

    private void PatchAllCloseMethods(Type interactionType)
    {
        foreach (MethodInfo method in interactionType.GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                     .Where(method => string.Equals(method.Name, "Close", StringComparison.Ordinal)))
        {
            Patch(method, null, nameof(FollowerClosePostfix), null);
        }
    }

    private void PatchWheelMethods(Type wheelType)
    {
        MethodInfo? show = wheelType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
            {
                if (!string.Equals(method.Name, "Show", StringComparison.Ordinal))
                {
                    return false;
                }

                ParameterInfo[] parameters = method.GetParameters();
                return parameters.Length == 5 &&
                    parameters[0].ParameterType.Name == FollowerTypeName;
            });

        if (show != null)
        {
            Patch(show, nameof(WheelShowPrefix), nameof(WheelShowPostfix), null);
        }

        MethodInfo? hideStarted = FindMethodInHierarchy(wheelType, "OnHideStarted", 0);
        if (hideStarted != null)
        {
            Patch(hideStarted, null, nameof(WheelHidePostfix), null);
        }

        MethodInfo? destroyed = FindMethodInHierarchy(wheelType, "OnDestroy", 0);
        if (destroyed != null)
        {
            Patch(destroyed, nameof(WheelDestroyPrefix), null, null);
        }
    }

    private void PatchConversationMethods(Type conversationType)
    {
        MethodInfo? play = conversationType
            .GetMethods(StaticFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "Play", StringComparison.Ordinal) &&
                method.GetParameters().Length == 8);

        if (play != null)
        {
            Patch(play, nameof(ConversationPlayPrefix), nameof(ConversationPlayPostfix), nameof(ConversationPlayFinalizer));
        }

        MethodInfo? showNextLine = FindMethodInHierarchy(conversationType, "ShowNextLine", 1);
        if (showNextLine != null)
        {
            Patch(showNextLine, nameof(ConversationFramePrefix), null, null);
        }

        MethodInfo? update = FindMethodInHierarchy(conversationType, "Update", 0);
        if (update != null)
        {
            Patch(update, nameof(ConversationFramePrefix), null, null);
        }

        MethodInfo? doClose = FindMethodInHierarchy(conversationType, "DoClose", 3);
        if (doClose != null)
        {
            Patch(doClose, null, nameof(ConversationClosePostfix), null);
        }
    }

    private void PatchGlobalSideEffects()
    {
        PatchAllNamed("PlayerFarming", "SetMainPlayer", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("PlayerFarming", "SetStateForAllPlayers", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("SimulationManager", "Pause", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("SimulationManager", "UnPause", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("HUD_Manager", "Hide", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("LetterBox", "Show", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("BiomeConstants", "DepthOfFieldTween", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("CameraFollowTarget", "SetOffset", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("CameraFollowTarget", "SetTargetCamera", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "OnConversationNew", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "OnConversationNext", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "OnConversationEnd", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "CameraSetOffset", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "AddPlayerToCamera", nameof(GlobalSideEffectPrefix));
        PatchAllNamed("GameManager", "AddToCamera", nameof(GlobalSideEffectPrefix));
    }

    private void PatchInteractor(Type interactorType)
    {
        _interactorOwnerField = FindFieldInHierarchy(interactorType, "playerFarming");
        _interactorStateField = FindFieldInHierarchy(interactorType, "state");
        _interactorStateCheckMethod = FindMethodInHierarchy(interactorType, "IsInStateToInteract", 0);

        MethodInfo? interact = FindMethodInHierarchy(interactorType, "Interact", 1);
        if (interact != null &&
            _interactorOwnerField != null &&
            _interactorStateField != null &&
            _interactorStateCheckMethod != null)
        {
            Patch(interact, nameof(InteractorPrefix), null, null);
        }
    }

    private void PatchAllNamed(string typeName, string methodName, string prefixName)
    {
        Type? type = AccessTools.TypeByName(typeName);
        if (type == null)
        {
            return;
        }

        foreach (MethodInfo method in type.GetMethods(AllMethodFlags)
                     .Where(method => string.Equals(method.Name, methodName, StringComparison.Ordinal)))
        {
            Patch(method, prefixName, null, null);
        }
    }

    private void Patch(
        MethodBase original,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(typeof(IndependentFollowerInteractionController), prefixName);

            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(typeof(IndependentFollowerInteractionController), postfixName);

            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(typeof(IndependentFollowerInteractionController), finalizerName);

            _harmony.Patch(original, prefix, postfix, finalizer: finalizer);
            _patchedMethods.Add(original);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-FOLLOWER] PATCH_FAILED method={FormatMethod(original)} " +
                $"error={Sanitize(exception.Message)}");
        }
    }

    private static bool FollowerOnInteractPrefix(
        object __instance,
        object[]? __args,
        out InteractionCallState __state)
    {
        IndependentFollowerInteractionController? active = _active;
        __state = InteractionCallState.Empty;

        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return true;
        }

        if (active.TryGetDifferentActiveSession(__instance, out LocalSession? blockingSession))
        {
            active._log.LogInfo(
                $"[BF-FOLLOWER] BLOCK_SECOND_FOLLOWER interaction={FormatUnityObject(__instance)} " +
                $"activeOwner={FormatUnityObject(blockingSession?.Owner)}");
            return false;
        }

        if (!active.TryCreateOrRefreshSession(__instance, __args, out LocalSession? session, out string reason))
        {
            if (!string.IsNullOrEmpty(reason))
            {
                active._log.LogInfo(
                    $"[BF-FOLLOWER] ORIGINAL_PATH interaction={FormatUnityObject(__instance)} " +
                    $"reason={Sanitize(reason)}");
            }

            return true;
        }

        _localInteractionCallDepth++;
        session.ClosingSince = 0.0f;
        session.LastActivityAt = Time.unscaledTime;
        __state = new InteractionCallState(session, active.ReadSnappyMovement());

        active._log.LogInfo(
            $"[BF-FOLLOWER] LOCAL_BEGIN owner={FormatUnityObject(session.Owner)} " +
            $"follower={FormatUnityObject(session.Follower)} task={Sanitize(session.TaskType)}");

        return true;
    }

    private static void FollowerOnInteractPostfix(InteractionCallState __state)
    {
        CompleteInteractionCall(__state);
    }

    private static Exception? FollowerOnInteractFinalizer(
        Exception? __exception,
        InteractionCallState __state)
    {
        CompleteInteractionCall(__state);
        return __exception;
    }

    private static void CompleteInteractionCall(InteractionCallState state)
    {
        if (!state.Active || state.Completed)
        {
            return;
        }

        state.Completed = true;
        _localInteractionCallDepth = Math.Max(0, _localInteractionCallDepth - 1);
        _active?.RestoreSnappyMovement(state.PreviousSnappyMovement);
    }

    private static void FollowerCommandPrefix(object __instance, object[]? __args)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null || !active.TryGetSession(__instance, out LocalSession? session))
        {
            return;
        }

        string command = ReadFirstCommandName(__args);
        session.LastActivityAt = Time.unscaledTime;

        if (!AllowedLeafCommands.Contains(command))
        {
            active._log.LogWarning(
                $"[BF-FOLLOWER] UNSAFE_COMMAND_BLOCKED command={Sanitize(command)} " +
                $"owner={FormatUnityObject(session.Owner)}");
            session.GlobalFallback = true;
        }
        else
        {
            active._log.LogInfo(
                $"[BF-FOLLOWER] COMMAND owner={FormatUnityObject(session.Owner)} " +
                $"follower={FormatUnityObject(session.Follower)} command={Sanitize(command)}");
        }
    }

    private static void LevelUpPrefix(object __instance)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null || !active.TryGetSession(__instance, out LocalSession? session))
        {
            return;
        }

        active._log.LogInfo(
            $"[BF-FOLLOWER] GLOBAL_FALLBACK reason=level-up owner={FormatUnityObject(session.Owner)}");
        active.EndSession(session, "level-up-fallback");
    }

    private static void FollowerClosePostfix(object __instance)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null || !active.TryGetSession(__instance, out LocalSession? session))
        {
            return;
        }

        session.LastActivityAt = Time.unscaledTime;
        session.ClosingSince = Time.unscaledTime;
    }

    private static void WheelShowPrefix(object __instance, object[]? __args)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null ||
            __args == null ||
            __args.Length < 2 ||
            !active.TryGetSessionForFollower(__args[0], out LocalSession? session))
        {
            return;
        }

        if (__args.Length >= 5)
        {
            __args[4] = session.Owner;
        }

        if (__args[1] is IList commandItems)
        {
            int originalCount = commandItems.Count;
            active.FilterCommands(commandItems);
            active._log.LogInfo(
                $"[BF-FOLLOWER] COMMAND_FILTER owner={FormatUnityObject(session.Owner)} " +
                $"before={originalCount.ToString(CultureInfo.InvariantCulture)} " +
                $"after={commandItems.Count.ToString(CultureInfo.InvariantCulture)}");
        }
    }

    private static void WheelShowPostfix(object __instance, object[]? __args)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null ||
            __args == null ||
            __args.Length == 0 ||
            !active.TryGetSessionForFollower(__args[0], out LocalSession? session))
        {
            return;
        }

        session.Wheel = __instance;
        session.ClosingSince = 0.0f;
        session.LastActivityAt = Time.unscaledTime;
        active.CaptureOriginalScale(session, __instance);
        active.KeepOwnerInput(session);
        active.PositionWheel(session);

        active._log.LogInfo(
            $"[BF-FOLLOWER] WHEEL_LOCAL owner={FormatUnityObject(session.Owner)} " +
            $"wheel={FormatUnityObject(__instance)} scale={WheelScale.ToString("0.##", CultureInfo.InvariantCulture)}");
    }

    private static void WheelHidePostfix(object __instance)
    {
        _active?.ClearWheel(__instance, "hide");
    }

    private static void WheelDestroyPrefix(object __instance)
    {
        _active?.ClearWheel(__instance, "destroy");
    }

    private static void ConversationPlayPrefix(object[]? __args, out ConversationCallState __state)
    {
        IndependentFollowerInteractionController? active = _active;
        __state = ConversationCallState.Empty;

        if (active == null ||
            !active.TryResolveOriginSession(out LocalSession? session) ||
            session.GlobalFallback)
        {
            return;
        }

        if (__args != null && __args.Length >= 8)
        {
            __args[2] = false;
            __args[3] = false;
            __args[5] = false;
            __args[6] = false;
        }

        active._localConversationSession = session;
        session.LocalConversation = true;
        session.ClosingSince = 0.0f;
        session.LastActivityAt = Time.unscaledTime;
        __state = new ConversationCallState(session);

        active.KeepOwnerInput(session);

        active._log.LogInfo(
            $"[BF-FOLLOWER] DIALOG_LOCAL_BEGIN owner={FormatUnityObject(session.Owner)} " +
            $"follower={FormatUnityObject(session.Follower)} letterbox=false camera=false");
    }

    private static void ConversationPlayPostfix(ConversationCallState __state)
    {
        CompleteConversationPlay(__state, null);
    }

    private static Exception? ConversationPlayFinalizer(
        Exception? __exception,
        ConversationCallState __state)
    {
        CompleteConversationPlay(__state, __exception);
        return __exception;
    }

    private static void CompleteConversationPlay(
        ConversationCallState state,
        Exception? exception)
    {
        if (!state.Active || state.Completed)
        {
            return;
        }

        state.Completed = true;
        IndependentFollowerInteractionController? active = _active;
        if (active == null)
        {
            return;
        }

        if (exception != null)
        {
            active._localConversationSession = null;
            state.Session.LocalConversation = false;
            active._log.LogWarning(
                $"[BF-FOLLOWER] DIALOG_LOCAL_FAILED error={Sanitize(exception.Message)}");
            return;
        }

        active.KeepConversationLocal(state.Session);
    }

    private static void ConversationFramePrefix()
    {
        IndependentFollowerInteractionController? active = _active;
        LocalSession? session = active?._localConversationSession;
        if (active == null || session == null)
        {
            return;
        }

        active.KeepConversationLocal(session);
    }

    private static void ConversationClosePostfix()
    {
        IndependentFollowerInteractionController? active = _active;
        LocalSession? session = active?._localConversationSession;
        if (active == null || session == null)
        {
            return;
        }

        session.LocalConversation = false;
        session.LastActivityAt = Time.unscaledTime;
        session.ClosingSince = Time.unscaledTime;
        active._localConversationSession = null;

        active._log.LogInfo(
            $"[BF-FOLLOWER] DIALOG_LOCAL_END owner={FormatUnityObject(session.Owner)}");
    }

    private static bool GlobalSideEffectPrefix(MethodBase __originalMethod)
    {
        IndependentFollowerInteractionController? active = _active;
        if (active == null || !active.ShouldSuppressGlobalSideEffect())
        {
            return true;
        }

        active._log.LogInfo(
            $"[BF-FOLLOWER] SUPPRESS_GLOBAL method={FormatMethod(__originalMethod)}");
        return false;
    }

    private static bool InteractorPrefix(object __instance, object[]? __args)
    {
        IndependentFollowerInteractionController? active = _active;
        LocalSession? session = active?._localConversationSession;

        if (active == null ||
            session == null ||
            __args == null ||
            __args.Length == 0 ||
            __args[0] == null)
        {
            return true;
        }

        object? interactorOwner = active._interactorOwnerField?.GetValue(__instance);
        if (!IsUnityObjectAlive(interactorOwner) ||
            GetObjectId(interactorOwner!) == session.OwnerId)
        {
            return true;
        }

        object interaction = __args[0];
        if (!active.IsSafeConcurrentWorldInteraction(interaction))
        {
            return true;
        }

        try
        {
            bool canInteract = active._interactorStateCheckMethod?.Invoke(__instance, null) is true;
            object? state = active._interactorStateField?.GetValue(__instance);
            MethodInfo? onInteract = interaction.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                    string.Equals(method.Name, "OnInteract", StringComparison.Ordinal) &&
                    method.GetParameters().Length == 1);

            if (!canInteract || state == null || onInteract == null)
            {
                return false;
            }

            active.SetNavigatorOwner(interactorOwner);
            onInteract.Invoke(interaction, new[] { state });
            active.SetNavigatorOwner(session.Owner);

            active._log.LogInfo(
                $"[BF-FOLLOWER] CONCURRENT_WORLD_INTERACT player={FormatUnityObject(interactorOwner)} " +
                $"interaction={Sanitize(interaction.GetType().FullName)}");

            return false;
        }
        catch (Exception exception)
        {
            active.SetNavigatorOwner(session.Owner);
            active._log.LogWarning(
                $"[BF-FOLLOWER] CONCURRENT_INTERACT_FAILED error={Sanitize(Unwrap(exception).Message)}");
            return true;
        }
    }

    private bool TryCreateOrRefreshSession(
        object interaction,
        object[]? arguments,
        out LocalSession? session,
        out string reason)
    {
        session = null;
        reason = string.Empty;

        int interactionId = GetObjectId(interaction);
        if (_sessions.TryGetValue(interactionId, out LocalSession? existing))
        {
            existing.ClosingSince = 0.0f;
            existing.LastActivityAt = Time.unscaledTime;
            session = existing;
            return true;
        }

        object? follower = _interactionFollowerField?.GetValue(interaction);
        object? state = arguments?.FirstOrDefault();
        object? owner = ResolvePlayerFromState(state) ?? _interactionPlayerField?.GetValue(interaction);

        if (!IsUnityObjectAlive(follower) || !IsUnityObjectAlive(owner))
        {
            reason = "owner-or-follower-missing";
            return false;
        }

        if (_interactionActivatedField?.GetValue(interaction) is true)
        {
            reason = "already-activated";
            return false;
        }

        if (!TryClassifyRoutineFollower(interaction, follower!, out string taskType, out reason))
        {
            return false;
        }

        session = new LocalSession(
            interactionId,
            interaction,
            GetObjectId(owner!),
            owner!,
            GetObjectId(follower!),
            follower!,
            taskType,
            Time.unscaledTime);

        _sessions.Add(interactionId, session);
        return true;
    }

    private bool TryClassifyRoutineFollower(
        object interaction,
        object follower,
        out string taskType,
        out string reason)
    {
        taskType = string.Empty;
        reason = string.Empty;

        object? lightning = ReadMemberValue(interaction, "lightningIncoming");
        if (lightning is true)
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
        if (RejectedTaskTypes.Contains(taskType))
        {
            reason = "special-task-" + taskType;
            return false;
        }

        string cursedState = ReadMemberValue(info, "CursedState")?.ToString() ?? string.Empty;
        if (!string.Equals(cursedState, "None", StringComparison.Ordinal))
        {
            reason = "special-cursed-state-" + cursedState;
            return false;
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

        object? traits = ReadMemberValue(info, "Traits");
        if (traits is IEnumerable enumerable)
        {
            foreach (object? trait in enumerable)
            {
                if (trait != null && RejectedTraitNames.Contains(trait.ToString() ?? string.Empty))
                {
                    reason = "special-trait-" + trait;
                    return false;
                }
            }
        }

        if (IsUniqueFollower(info))
        {
            reason = "unique-follower";
            return false;
        }

        if (HasPendingFollowerQuest(info))
        {
            reason = "pending-follower-quest";
            return false;
        }

        return true;
    }

    private bool IsUniqueFollower(object info)
    {
        try
        {
            int id = Convert.ToInt32(ReadMemberValue(info, "ID"), CultureInfo.InvariantCulture);
            Type? managerType = AccessTools.TypeByName("FollowerManager");
            object? uniqueIds =
                managerType?.GetField("UniqueFollowerIDs", StaticFlags)?.GetValue(null) ??
                managerType?.GetProperty("UniqueFollowerIDs", StaticFlags)?.GetValue(null);

            if (uniqueIds is IList list)
            {
                return list.Contains(id);
            }

            MethodInfo? contains = uniqueIds?.GetType().GetMethod("Contains", InstanceFlags);
            return contains?.Invoke(uniqueIds, new object[] { id }) is true;
        }
        catch
        {
            return false;
        }
    }

    private bool HasPendingFollowerQuest(object info)
    {
        try
        {
            int id = Convert.ToInt32(ReadMemberValue(info, "ID"), CultureInfo.InvariantCulture);
            Type? questsType = AccessTools.TypeByName("Quests");
            MethodInfo? method = questsType?
                .GetMethods(StaticFlags)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, "GetUnCompletedFollowerQuests", StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == 2);

            object? result = method?.Invoke(null, new object[] { id, string.Empty });
            return result is ICollection collection && collection.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    private bool TryGetDifferentActiveSession(
        object interaction,
        out LocalSession? blockingSession)
    {
        int interactionId = GetObjectId(interaction);
        blockingSession = _sessions.Values.FirstOrDefault(session =>
            session.InteractionId != interactionId &&
            !session.GlobalFallback &&
            IsUnityObjectAlive(session.Interaction));

        return blockingSession != null;
    }

    private bool TryGetSession(object interaction, out LocalSession? session)
    {
        return _sessions.TryGetValue(GetObjectId(interaction), out session);
    }

    private bool TryGetSessionForFollower(object? follower, out LocalSession? session)
    {
        session = null;
        if (!IsUnityObjectAlive(follower))
        {
            return false;
        }

        int followerId = GetObjectId(follower!);
        session = _sessions.Values.FirstOrDefault(candidate =>
            candidate.FollowerId == followerId &&
            !candidate.GlobalFallback);

        return session != null;
    }

    private bool TryResolveOriginSession(out LocalSession? session)
    {
        session = null;
        if (_sessions.Count == 0)
        {
            return false;
        }

        if (_localInteractionCallDepth > 0)
        {
            session = _sessions.Values.FirstOrDefault(candidate => !candidate.GlobalFallback);
            return session != null;
        }

        if (!StackContainsInteractionType())
        {
            return false;
        }

        session = _sessions.Values.FirstOrDefault(candidate => !candidate.GlobalFallback);
        return session != null;
    }

    private bool ShouldSuppressGlobalSideEffect()
    {
        if (_sessions.Count == 0)
        {
            return false;
        }

        if (_localInteractionCallDepth > 0)
        {
            return _sessions.Values.Any(session => !session.GlobalFallback);
        }

        if (_localConversationSession != null && StackContainsConversationType())
        {
            return true;
        }

        return StackContainsInteractionType() &&
            _sessions.Values.Any(session => !session.GlobalFallback);
    }

    private bool StackContainsInteractionType()
    {
        return StackContainsTypeFragment(InteractionTypeName);
    }

    private bool StackContainsConversationType()
    {
        return StackContainsTypeFragment("MMConversation");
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

            int count = Math.Min(frames.Length, 28);
            for (int index = 0; index < count; index++)
            {
                Type? declaringType = frames[index].GetMethod()?.DeclaringType;
                string name = declaringType?.FullName ?? declaringType?.Name ?? string.Empty;
                if (name.IndexOf(fragment, StringComparison.Ordinal) >= 0)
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

    private void FilterCommands(IList commands)
    {
        for (int index = commands.Count - 1; index >= 0; index--)
        {
            object? item = commands[index];
            if (item == null)
            {
                commands.RemoveAt(index);
                continue;
            }

            IList? subCommands = ReadMemberValue(item, "SubCommands") as IList;
            if (subCommands != null)
            {
                FilterCommands(subCommands);
            }

            string command = ReadMemberValue(item, "Command")?.ToString() ?? string.Empty;
            bool hasAllowedChildren = subCommands != null && subCommands.Count > 0;
            bool keep = hasAllowedChildren || AllowedLeafCommands.Contains(command);

            if (!keep)
            {
                commands.RemoveAt(index);
            }
        }
    }

    private void ClearWheel(object wheel, string reason)
    {
        LocalSession? session = _sessions.Values.FirstOrDefault(candidate =>
            IsSameObject(candidate.Wheel, wheel));

        if (session == null)
        {
            return;
        }

        RestoreVisualScale(session);
        session.Wheel = null;
        session.ClosingSince = Time.unscaledTime;
        session.LastActivityAt = Time.unscaledTime;

        _log.LogInfo(
            $"[BF-FOLLOWER] WHEEL_END owner={FormatUnityObject(session.Owner)} reason={reason}");
    }

    private void KeepOwnerInput(LocalSession session)
    {
        if (session.GlobalFallback)
        {
            return;
        }

        SetNavigatorOwner(session.Owner);
    }

    private void SetNavigatorOwner(object? owner)
    {
        if (!IsUnityObjectAlive(owner))
        {
            return;
        }

        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator == null)
            {
                return;
            }

            if (_navigatorOwnerProperty?.CanWrite == true)
            {
                _navigatorOwnerProperty.SetValue(navigator, owner);
            }
            else
            {
                _navigatorOwnerField?.SetValue(navigator, owner);
            }
        }
        catch
        {
        }
    }

    private void KeepConversationLocal(LocalSession session)
    {
        if (session.GlobalFallback)
        {
            return;
        }

        try
        {
            _conversationControlCameraField?.SetValue(null, false);
            SetNavigatorOwner(session.Owner);

            object? conversation = _conversationInstanceField?.GetValue(null);
            object? speechBubble = conversation == null
                ? null
                : _conversationSpeechBubbleField?.GetValue(conversation);

            if (conversation != null && _conversationSpeechBubbleField == null)
            {
                _conversationSpeechBubbleField =
                    FindFieldInHierarchy(conversation.GetType(), "SpeechBubble");
                speechBubble = _conversationSpeechBubbleField?.GetValue(conversation);
            }

            if (speechBubble != null)
            {
                object? transform = ReadMemberValue(speechBubble, "transform");
                if (transform != null)
                {
                    SetVector3Member(transform, "localScale", DialogueScale, DialogueScale, 1.0f);
                }
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-FOLLOWER] DIALOG_LOCAL_LAYOUT_FAILED error={Sanitize(Unwrap(exception).Message)}");
        }
    }

    private void CaptureOriginalScale(LocalSession session, object wheel)
    {
        try
        {
            object? transform = ReadMemberValue(wheel, "transform");
            session.WheelTransform = transform;
            session.OriginalWheelScale = transform == null
                ? null
                : ReadMemberValue(transform, "localScale");
        }
        catch
        {
        }
    }

    private void PositionWheel(LocalSession session)
    {
        try
        {
            object? wheelTransform = session.WheelTransform ??
                (session.Wheel == null ? null : ReadMemberValue(session.Wheel, "transform"));

            object? anchor = ReadMemberValue(session.Owner, "CameraBone") ??
                ReadMemberValue(session.Owner, "transform");

            object? worldPosition = anchor == null ? null : ReadMemberValue(anchor, "position");
            if (wheelTransform == null || worldPosition == null)
            {
                return;
            }

            object? camera = ResolveMainCamera();
            object? screenPoint = camera == null
                ? null
                : InvokeCompatible(camera, "WorldToScreenPoint", worldPosition);

            if (screenPoint == null)
            {
                return;
            }

            float x = ReadFloatMember(screenPoint, "x");
            float y = ReadFloatMember(screenPoint, "y") + WheelVerticalOffsetPixels;
            float z = ReadFloatMember(screenPoint, "z");

            ResolveScreenBounds(out float width, out float height);
            if (width > 0.0f && height > 0.0f)
            {
                x = Math.Max(210.0f, Math.Min(width - 210.0f, x));
                y = Math.Max(190.0f, Math.Min(height - 160.0f, y));
            }

            SetVector3Member(wheelTransform, "position", x, y, z);
            SetVector3Member(wheelTransform, "localScale", WheelScale, WheelScale, 1.0f);
            _warnedLayout = false;
        }
        catch (Exception exception)
        {
            if (!_warnedLayout)
            {
                _warnedLayout = true;
                _log.LogWarning(
                    $"[BF-FOLLOWER] WHEEL_LAYOUT_FAILED error={Sanitize(Unwrap(exception).Message)} " +
                    "fallback=original-position");
            }
        }
    }

    private void RestoreVisualScale(LocalSession session)
    {
        try
        {
            if (session.WheelTransform != null && session.OriginalWheelScale != null)
            {
                SetMemberValue(session.WheelTransform, "localScale", session.OriginalWheelScale);
            }
        }
        catch
        {
        }

        session.WheelTransform = null;
        session.OriginalWheelScale = null;
    }

    private object? ResolvePlayerFromState(object? state)
    {
        if (state == null || _playerFarmingType == null)
        {
            return null;
        }

        try
        {
            _stateGetComponentMethod ??= state.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    return string.Equals(method.Name, "GetComponent", StringComparison.Ordinal) &&
                        !method.IsGenericMethod &&
                        parameters.Length == 1 &&
                        parameters[0].ParameterType == typeof(Type);
                });

            return _stateGetComponentMethod?.Invoke(state, new object[] { _playerFarmingType });
        }
        catch
        {
            return null;
        }
    }

    private bool IsSafeConcurrentWorldInteraction(object interaction)
    {
        string typeName = interaction.GetType().Name;
        if (typeName.IndexOf("FollowerInteraction", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Conversation", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Menu", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Ritual", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Sermon", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Tutorial", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return false;
        }

        if (typeName.IndexOf("Harvest", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Collect", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Resource", StringComparison.OrdinalIgnoreCase) >= 0 ||
            typeName.IndexOf("Pick", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return true;
        }

        object? canMultiple = ReadMemberValue(interaction, "CanMultiplePlayersInteract");
        return canMultiple is true;
    }

    private bool? ReadSnappyMovement()
    {
        try
        {
            object? camera = ResolveCameraFollowTarget();
            object? value = camera == null ? null : ReadMemberValue(camera, "SnappyMovement");
            return value as bool?;
        }
        catch
        {
            return null;
        }
    }

    private void RestoreSnappyMovement(bool? previous)
    {
        if (!previous.HasValue)
        {
            return;
        }

        try
        {
            object? camera = ResolveCameraFollowTarget();
            if (camera != null)
            {
                SetMemberValue(camera, "SnappyMovement", previous.Value);
            }
        }
        catch
        {
        }
    }

    private object? ResolveCameraFollowTarget()
    {
        Type? gameManagerType = AccessTools.TypeByName("GameManager");
        MethodInfo? getInstance = gameManagerType?
            .GetMethods(StaticFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "GetInstance", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0);

        object? gameManager = getInstance?.Invoke(null, null);
        return gameManager == null ? null : ReadMemberValue(gameManager, "CamFollowTarget");
    }

    private static object? ResolveMainCamera()
    {
        try
        {
            Type? cameraType = typeof(UnityEngine.Object).Assembly.GetType("UnityEngine.Camera");
            return cameraType?.GetProperty("main", StaticFlags)?.GetValue(null);
        }
        catch
        {
            return null;
        }
    }

    private static void ResolveScreenBounds(out float width, out float height)
    {
        width = 0.0f;
        height = 0.0f;

        try
        {
            Type? screenType = typeof(UnityEngine.Object).Assembly.GetType("UnityEngine.Screen");
            width = Convert.ToSingle(
                screenType?.GetProperty("width", StaticFlags)?.GetValue(null) ?? 0,
                CultureInfo.InvariantCulture);
            height = Convert.ToSingle(
                screenType?.GetProperty("height", StaticFlags)?.GetValue(null) ?? 0,
                CultureInfo.InvariantCulture);
        }
        catch
        {
        }
    }

    private void EndSession(LocalSession session, string reason)
    {
        RestoreVisualScale(session);

        if (ReferenceEquals(_localConversationSession, session))
        {
            _localConversationSession = null;
        }

        _sessions.Remove(session.InteractionId);

        _log.LogInfo(
            $"[BF-FOLLOWER] LOCAL_END owner={FormatUnityObject(session.Owner)} " +
            $"follower={FormatUnityObject(session.Follower)} reason={Sanitize(reason)}");
    }

    private static string ReadFirstCommandName(object[]? arguments)
    {
        if (arguments == null || arguments.Length == 0 || arguments[0] is not IEnumerable commands)
        {
            return string.Empty;
        }

        foreach (object? command in commands)
        {
            return command?.ToString() ?? string.Empty;
        }

        return string.Empty;
    }

    private static bool InvokeBoolean(object instance, string methodName)
    {
        try
        {
            MethodInfo? method = instance.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, methodName, StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == 0);

            return method?.Invoke(instance, null) is true;
        }
        catch
        {
            return false;
        }
    }

    private static object? InvokeCompatible(object instance, string methodName, object argument)
    {
        MethodInfo? method = instance.GetType()
            .GetMethods(InstanceFlags)
            .FirstOrDefault(candidate =>
                string.Equals(candidate.Name, methodName, StringComparison.Ordinal) &&
                candidate.GetParameters().Length == 1 &&
                candidate.GetParameters()[0].ParameterType.IsInstanceOfType(argument));

        return method?.Invoke(instance, new[] { argument });
    }

    private static object? ReadMemberValue(object instance, string memberName)
    {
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

    private static void SetMemberValue(object instance, string memberName, object value)
    {
        for (Type? current = instance.GetType(); current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                memberName,
                InstanceFlags | BindingFlags.DeclaredOnly);

            if (property?.CanWrite == true)
            {
                property.SetValue(instance, value);
                return;
            }

            FieldInfo? field = current.GetField(
                memberName,
                InstanceFlags | BindingFlags.DeclaredOnly);

            if (field != null)
            {
                field.SetValue(instance, value);
                return;
            }
        }
    }

    private static void SetVector3Member(
        object instance,
        string memberName,
        float x,
        float y,
        float z)
    {
        object? currentValue = ReadMemberValue(instance, memberName);
        Type vectorType = currentValue?.GetType() ??
            typeof(UnityEngine.Object).Assembly.GetType("UnityEngine.Vector3") ??
            throw new InvalidOperationException("UnityEngine.Vector3 not found.");

        object? vector = Activator.CreateInstance(vectorType, x, y, z);
        if (vector == null)
        {
            vector = Activator.CreateInstance(vectorType);
            SetMemberValue(vector!, "x", x);
            SetMemberValue(vector!, "y", y);
            SetMemberValue(vector!, "z", z);
        }

        SetMemberValue(instance, memberName, vector);
    }

    private static float ReadFloatMember(object instance, string memberName)
    {
        object? value = ReadMemberValue(instance, memberName);
        return value == null
            ? 0.0f
            : Convert.ToSingle(value, CultureInfo.InvariantCulture);
    }

    private static FieldInfo? FindFieldInHierarchy(Type type, string fieldName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                fieldName,
                InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly);

            if (field != null)
            {
                return field;
            }
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(Type type, string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                InstanceFlags | BindingFlags.DeclaredOnly);

            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static PropertyInfo? FindStaticPropertyInHierarchy(Type type, string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                StaticFlags | BindingFlags.DeclaredOnly);

            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static MethodInfo? FindMethodInHierarchy(
        Type type,
        string methodName,
        int parameterCount)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            MethodInfo? method = current
                .GetMethods(InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, methodName, StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == parameterCount);

            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static bool IsUnityObjectAlive(object? instance)
    {
        return instance is UnityEngine.Object unityObject && unityObject != null;
    }

    private static bool IsSameObject(object? left, object? right)
    {
        if (!IsUnityObjectAlive(left) || !IsUnityObjectAlive(right))
        {
            return false;
        }

        return GetObjectId(left!) == GetObjectId(right!);
    }

    private static int GetObjectId(object instance)
    {
        return instance is UnityEngine.Object unityObject
            ? unityObject.GetInstanceID()
            : instance.GetHashCode();
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string FormatMethod(MethodBase? method)
    {
        if (method == null)
        {
            return "<unknown>";
        }

        return $"{Sanitize(method.DeclaringType?.FullName)}.{Sanitize(method.Name)}/" +
            method.GetParameters().Length.ToString(CultureInfo.InvariantCulture);
    }

    private static string FormatUnityObject(object? instance)
    {
        if (instance is not UnityEngine.Object unityObject || unityObject == null)
        {
            return "<null-or-destroyed>";
        }

        return $"{Sanitize(instance.GetType().FullName)}:{Sanitize(unityObject.name)}#" +
            unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private sealed class LocalSession
    {
        internal LocalSession(
            int interactionId,
            object interaction,
            int ownerId,
            object owner,
            int followerId,
            object follower,
            string taskType,
            float startedAt)
        {
            InteractionId = interactionId;
            Interaction = interaction;
            OwnerId = ownerId;
            Owner = owner;
            FollowerId = followerId;
            Follower = follower;
            TaskType = taskType;
            StartedAt = startedAt;
            LastActivityAt = startedAt;
        }

        internal int InteractionId { get; }
        internal object Interaction { get; }
        internal int OwnerId { get; }
        internal object Owner { get; }
        internal int FollowerId { get; }
        internal object Follower { get; }
        internal string TaskType { get; }
        internal float StartedAt { get; }
        internal float LastActivityAt { get; set; }
        internal float ClosingSince { get; set; }
        internal bool LocalConversation { get; set; }
        internal bool GlobalFallback { get; set; }
        internal object? Wheel { get; set; }
        internal object? WheelTransform { get; set; }
        internal object? OriginalWheelScale { get; set; }
    }

    private sealed class InteractionCallState
    {
        internal static InteractionCallState Empty { get; } = new();

        private InteractionCallState()
        {
        }

        internal InteractionCallState(LocalSession session, bool? previousSnappyMovement)
        {
            Active = true;
            Session = session;
            PreviousSnappyMovement = previousSnappyMovement;
        }

        internal bool Active { get; }
        internal bool Completed { get; set; }
        internal LocalSession? Session { get; }
        internal bool? PreviousSnappyMovement { get; }
    }

    private sealed class ConversationCallState
    {
        internal static ConversationCallState Empty { get; } = new();

        private ConversationCallState()
        {
            Session = null!;
        }

        internal ConversationCallState(LocalSession session)
        {
            Active = true;
            Session = session;
        }

        internal bool Active { get; }
        internal bool Completed { get; set; }
        internal LocalSession Session { get; }
    }
}
