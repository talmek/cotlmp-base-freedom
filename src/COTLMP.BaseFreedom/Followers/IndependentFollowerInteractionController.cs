using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using LocalSession = COTLMP.BaseFreedom.Followers.FollowerLocalSession;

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
    private const float DialogueScale = 0.86f;
    private const float CleanupGraceSeconds = 0.75f;
    private const int MaximumConcurrentLocalSessions = 2;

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

    /// <summary>
    /// Depth of the stock MMConversation call currently executing on behalf of a local session.
    /// Before 0.14.0 this was inferred by walking a fresh StackTrace on every suppressed global
    /// side effect, which allocated frames inside hot callbacks. The prefix/postfix/finalizer pairs
    /// that already wrap those calls now maintain the depth explicitly.
    /// </summary>
    [ThreadStatic]
    private static int _localConversationCallDepth;

    private static IndependentFollowerInteractionController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, LocalSession> _sessions = new();
    private readonly List<LocalSession> _sessionBuffer = new(4);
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
    private MethodInfo? _interactionCloseMethod;
    private MethodInfo? _interactorStateCheckMethod;
    private FieldInfo? _interactorOwnerField;
    private FieldInfo? _interactorStateField;
    private bool _started;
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

        // Snapshot into a reusable buffer: EndSession mutates _sessions, and allocating a fresh
        // array every frame was pure GC pressure for a collection that never exceeds two entries.
        _sessionBuffer.Clear();
        foreach (LocalSession candidate in _sessions.Values)
        {
            _sessionBuffer.Add(candidate);
        }

        for (int index = 0; index < _sessionBuffer.Count; index++)
        {
            LocalSession session = _sessionBuffer[index];

            if (!FollowerSceneGeneration.IsCurrent(session.Generation))
            {
                EndSession(session, FollowerSessionEndReason.SceneTransition, "stale-generation");
                continue;
            }

            if (!IsUnityObjectAlive(session.Interaction) ||
                !IsUnityObjectAlive(session.Owner) ||
                !IsUnityObjectAlive(session.Follower))
            {
                EndSession(session, FollowerSessionEndReason.DestroyedObject, "destroyed-object");
                continue;
            }

            KeepOwnerInput(session);

            // The wheel transform is owned exclusively by FollowerInteractionWheelLayoutController,
            // which applies it in Canvas.willRenderCanvases. The legacy per-Update writer used to
            // compute a second pose here and have it overwritten in the same frame.

            if (ReferenceEquals(_localConversationSession, session))
            {
                KeepConversationLocal(session);
            }

            if (session.ClosingSince > 0.0f &&
                Time.unscaledTime - session.ClosingSince >= CleanupGraceSeconds &&
                !IsUnityObjectAlive(session.Wheel) &&
                !ReferenceEquals(_localConversationSession, session))
            {
                EndSession(session, FollowerSessionEndReason.CloseGrace, "close-grace-complete");
            }
        }

        _sessionBuffer.Clear();
    }

    /// <summary>
    /// Ends every session that is provably unusable and returns how many were removed.
    ///
    /// This is the only supported entry point for the recovery controller. Setting
    /// <see cref="FollowerLocalSession.Ended"/> from outside would make <see cref="EndSession"/> a
    /// no-op on its very first line, leaving the session registered in <c>_sessions</c> forever —
    /// the opposite of what recovery is for. Going through here runs the real cleanup: wheel,
    /// conversation, ownership, stock interaction state and dictionary removal.
    ///
    /// Idempotent: a second call with nothing left to do returns 0 and changes nothing.
    /// </summary>
    internal int ReleaseInvalidSessions(string reason, out string detail)
    {
        detail = string.Empty;

        if (_sessions.Count == 0)
        {
            return 0;
        }

        _sessionBuffer.Clear();
        int staleGeneration = 0;
        int destroyedParticipant = 0;

        foreach (LocalSession session in _sessions.Values)
        {
            if (session.Ended)
            {
                // Already finalized but still registered: remove it on this pass.
                _sessionBuffer.Add(session);
                continue;
            }

            if (!FollowerSceneGeneration.IsCurrent(session.Generation))
            {
                staleGeneration++;
                _sessionBuffer.Add(session);
                continue;
            }

            if (!IsUnityObjectAlive(session.Interaction) ||
                !IsUnityObjectAlive(session.Owner) ||
                !IsUnityObjectAlive(session.Follower))
            {
                destroyedParticipant++;
                _sessionBuffer.Add(session);
            }
        }

        int released = 0;
        for (int index = 0; index < _sessionBuffer.Count; index++)
        {
            LocalSession session = _sessionBuffer[index];

            // Free the stock interaction while its objects may still be valid, then run the normal
            // exit path. Both are safe on an already-destroyed object.
            ReleaseFollowerInteractionState(session);

            if (session.Ended)
            {
                // EndSession would short-circuit; remove the stale registration directly so the
                // dictionary cannot keep a finalized session alive.
                _sessions.Remove(session.InteractionId);
                if (ReferenceEquals(_localConversationSession, session))
                {
                    _localConversationSession = null;
                }
            }
            else
            {
                EndSession(session, FollowerSessionEndReason.SceneTransition, reason);
            }

            released++;
        }

        _sessionBuffer.Clear();

        if (released > 0)
        {
            detail = "stale=" + staleGeneration.ToString(CultureInfo.InvariantCulture) +
                " destroyed=" + destroyedParticipant.ToString(CultureInfo.InvariantCulture) +
                " total=" + released.ToString(CultureInfo.InvariantCulture);

            // Nothing local is executing any more; drop the scope depths so a leaked increment
            // cannot keep suppressing stock global side effects.
            if (_sessions.Count == 0)
            {
                _localInteractionCallDepth = 0;
                _localConversationCallDepth = 0;
            }
        }

        return released;
    }

    /// <summary>True when at least one registered session is provably unusable.</summary>
    internal bool HasInvalidSessions()
    {
        foreach (LocalSession session in _sessions.Values)
        {
            if (session.Ended ||
                !FollowerSceneGeneration.IsCurrent(session.Generation) ||
                !IsUnityObjectAlive(session.Interaction) ||
                !IsUnityObjectAlive(session.Owner) ||
                !IsUnityObjectAlive(session.Follower))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Typed access for the sibling follower controllers; replaces field reflection.</summary>
    internal static IndependentFollowerInteractionController? Active => _active;

    internal Dictionary<int, LocalSession>.ValueCollection Sessions => _sessions.Values;

    internal int SessionCount => _sessions.Count;

    internal LocalSession? LocalConversationSession => _localConversationSession;

    internal bool HasLocalConversation => _localConversationSession != null;

    internal bool TryGetSessionByInteraction(object? interaction, [NotNullWhen(true)] out LocalSession? session)
    {
        session = null;
        if (interaction == null)
        {
            return false;
        }

        return _sessions.TryGetValue(UnityLiveness.GetObjectId(interaction), out session);
    }

    internal LocalSession? FindSessionByWheel(object? wheel)
    {
        if (!UnityLiveness.IsAlive(wheel))
        {
            return null;
        }

        foreach (LocalSession candidate in _sessions.Values)
        {
            if (UnityLiveness.SameObject(candidate.Wheel, wheel))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Aborts every local session because the scene the sessions belong to is going away. Called by
    /// <see cref="FollowerSceneTransitionController"/> while the stock objects are still valid.
    /// </summary>
    internal int AbortAllSessions(string reason)
    {
        if (_sessions.Count == 0)
        {
            return 0;
        }

        _sessionBuffer.Clear();
        foreach (LocalSession candidate in _sessions.Values)
        {
            _sessionBuffer.Add(candidate);
        }

        int aborted = 0;
        for (int index = 0; index < _sessionBuffer.Count; index++)
        {
            LocalSession session = _sessionBuffer[index];
            if (session.Ended)
            {
                continue;
            }

            ReleaseFollowerInteractionState(session);
            EndSession(session, FollowerSessionEndReason.SceneTransition, reason);
            aborted++;
        }

        _sessionBuffer.Clear();
        _sessions.Clear();
        _localConversationSession = null;
        _localInteractionCallDepth = 0;
        _localConversationCallDepth = 0;
        return aborted;
    }

    /// <summary>
    /// Clears the stock interaction flag so the follower does not stay reserved after its session
    /// is torn down. Destroying only the wheel leaves interaction_FollowerInteraction.Activated set,
    /// which is what kept a follower locked after entering the church mid-interaction.
    /// </summary>
    private void ReleaseFollowerInteractionState(LocalSession session)
    {
        try
        {
            if (IsUnityObjectAlive(session.Interaction) &&
                _interactionActivatedField != null &&
                _interactionActivatedField.FieldType == typeof(bool))
            {
                _interactionActivatedField.SetValue(session.Interaction, false);
            }
        }
        catch
        {
        }

        TryInvokeStockClose(session);
    }

    /// <summary>
    /// Runs the stock Close on the interaction while its objects are still valid, so the follower's
    /// brain, animation and state machine leave the interaction through the original path instead
    /// of being abandoned mid-flight.
    /// </summary>
    private void TryInvokeStockClose(LocalSession session)
    {
        if (!IsUnityObjectAlive(session.Interaction))
        {
            return;
        }

        try
        {
            _interactionCloseMethod ??= _interactionType?
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                    string.Equals(method.Name, "Close", StringComparison.Ordinal) &&
                    method.GetParameters().Length == 0);

            _interactionCloseMethod?.Invoke(session.Interaction, null);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-TRANSITION] STOCK_CLOSE_FAILED owner=" +
                FormatUnityObject(session.Owner) +
                " error=" + Sanitize(Unwrap(exception).Message));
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

        // Prefix + postfix + finalizer, so the conversation scope depth stays balanced even when the
        // stock body throws. The depth is what replaced the per-call StackTrace scan.
        MethodInfo? showNextLine = FindMethodInHierarchy(conversationType, "ShowNextLine", 1);
        if (showNextLine != null)
        {
            Patch(
                showNextLine,
                nameof(ConversationFramePrefix),
                nameof(ConversationFramePostfix),
                nameof(ConversationFrameFinalizer));
        }

        MethodInfo? update = FindMethodInHierarchy(conversationType, "Update", 0);
        if (update != null)
        {
            Patch(
                update,
                nameof(ConversationFramePrefix),
                nameof(ConversationFramePostfix),
                nameof(ConversationFrameFinalizer));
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

        if (FollowerSceneTransitionController.InteractionsBlocked)
        {
            // A scene transition is in flight. Creating a session now would register objects that
            // are about to be unloaded, which is exactly how a follower used to stay reserved.
            OperationalLog.Detail(
                active._log,
                "[BF-FOLLOWER-TRANSITION] INTERACT_REFUSED reason=transition-in-flight " +
                $"interaction={FormatUnityObject(__instance)}");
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
        active.EndSession(session, FollowerSessionEndReason.LevelUpFallback, "level-up-fallback");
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
        active.KeepOwnerInput(session);

        active._log.LogInfo(
            $"[BF-FOLLOWER] WHEEL_LOCAL owner={FormatUnityObject(session.Owner)} " +
            $"wheel={FormatUnityObject(__instance)} layout=owner-layout-controller");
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
        _localConversationCallDepth++;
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
        _localConversationCallDepth = Math.Max(0, _localConversationCallDepth - 1);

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

    private static void ConversationFramePrefix(out bool __state)
    {
        __state = false;
        IndependentFollowerInteractionController? active = _active;
        LocalSession? session = active?._localConversationSession;
        if (active == null || session == null || session.IsStale)
        {
            return;
        }

        _localConversationCallDepth++;
        __state = true;
        active.KeepConversationLocal(session);
    }

    private static void ConversationFramePostfix(bool __state)
    {
        LeaveConversationScope(__state);
    }

    private static Exception? ConversationFrameFinalizer(Exception? __exception, bool __state)
    {
        LeaveConversationScope(__state);
        return __exception;
    }

    private static void LeaveConversationScope(bool entered)
    {
        if (entered)
        {
            _localConversationCallDepth = Math.Max(0, _localConversationCallDepth - 1);
        }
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

        // One line per method per window instead of one line per suppression. The volume used to
        // scale with interaction count and dominated the operational log.
        OperationalLog.Throttled(
            active._log,
            "suppress:" + (__originalMethod.DeclaringType?.Name ?? "?") + "." + __originalMethod.Name,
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
        [NotNullWhen(true)] out LocalSession? session,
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

    /// <summary>
    /// The single concurrency guard. Two prefixes used to override this method with different
    /// counting rules and only the higher Harmony priority one actually ran; the surviving rule is
    /// now implemented directly here.
    ///
    /// Rule: at most two concurrent local sessions. A session that already lost its wheel and its
    /// conversation and is only waiting for the close grace period does not occupy a slot.
    /// </summary>
    private bool TryGetDifferentActiveSession(
        object interaction,
        out LocalSession? blockingSession)
    {
        blockingSession = null;

        int interactionId = GetObjectId(interaction);
        int blocking = 0;
        int ignoredClosing = 0;
        LocalSession? firstBlocking = null;

        foreach (LocalSession session in _sessions.Values)
        {
            if (session.InteractionId == interactionId ||
                session.IsStale ||
                session.GlobalFallback ||
                !IsUnityObjectAlive(session.Interaction))
            {
                continue;
            }

            if (!session.IsBlocking)
            {
                ignoredClosing++;
                continue;
            }

            blocking++;
            firstBlocking ??= session;
        }

        if (blocking < MaximumConcurrentLocalSessions)
        {
            if (ignoredClosing > 0)
            {
                OperationalLog.Detail(
                    _log,
                    "[BF-FOLLOWER] CLOSING_SESSION_IGNORED count=" +
                    ignoredClosing.ToString(CultureInfo.InvariantCulture) +
                    " blocking=" + blocking.ToString(CultureInfo.InvariantCulture));
            }

            return false;
        }

        blockingSession = firstBlocking;
        return true;
    }

    private bool TryGetSession(object interaction, [NotNullWhen(true)] out LocalSession? session)
    {
        return _sessions.TryGetValue(GetObjectId(interaction), out session);
    }

    private bool TryGetSessionForFollower(object? follower, [NotNullWhen(true)] out LocalSession? session)
    {
        session = null;
        if (!IsUnityObjectAlive(follower))
        {
            return false;
        }

        int followerId = GetObjectId(follower!);
        foreach (LocalSession candidate in _sessions.Values)
        {
            if (candidate.FollowerId == followerId &&
                !candidate.GlobalFallback &&
                !candidate.IsStale)
            {
                session = candidate;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Resolves which local session originated the stock call currently running. The radial
    /// controller injects the precise session when it knows it; this is the fallback used while an
    /// interaction call is on the stack. Without an active local scope the method fails closed so a
    /// conversation started by unrelated stock code is never adopted as local.
    /// </summary>
    private bool TryResolveOriginSession([NotNullWhen(true)] out LocalSession? session)
    {
        session = null;
        if (_sessions.Count == 0 || _localInteractionCallDepth <= 0)
        {
            return false;
        }

        foreach (LocalSession candidate in _sessions.Values)
        {
            if (!candidate.GlobalFallback && !candidate.IsStale)
            {
                session = candidate;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// A global side effect is suppressed only while a local interaction or a local conversation is
    /// actually executing on this thread.
    ///
    /// Until 0.13.1 this was decided by building a StackTrace and scanning up to 28 frames for the
    /// interaction or conversation type. That ran inside every one of the fifteen patched global
    /// entry points and allocated on each call. The same information is now carried by explicit
    /// depth counters maintained by the prefix / postfix / finalizer triples that already wrap those
    /// calls, so the decision is a pair of integer comparisons.
    ///
    /// The fail-closed property is preserved: with no active local scope nothing is suppressed and
    /// the stock global behaviour runs untouched.
    /// </summary>
    private bool ShouldSuppressGlobalSideEffect()
    {
        if (_sessions.Count == 0)
        {
            return false;
        }

        if (_localInteractionCallDepth <= 0 && _localConversationCallDepth <= 0)
        {
            return false;
        }

        if (_localConversationCallDepth > 0 && _localConversationSession != null)
        {
            return !_localConversationSession.IsStale;
        }

        foreach (LocalSession session in _sessions.Values)
        {
            if (!session.GlobalFallback && !session.IsStale)
            {
                return true;
            }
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
        LocalSession? session = FindSessionByWheel(wheel);
        if (session == null || session.Ended)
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
        if (session.GlobalFallback || session.IsStale)
        {
            return;
        }

        SetNavigatorOwner(session.Owner);
    }

    /// <summary>
    /// All navigator writes go through <see cref="NavigatorOwnershipCoordinator"/>, which refuses
    /// destroyed, inactive or previous-generation owners instead of installing them blindly.
    /// </summary>
    private void SetNavigatorOwner(object? owner)
    {
        NavigatorOwnershipCoordinator.SetOwner(owner);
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

    // The wheel transform used to have two writers: this controller wrote a screen-space pose with
    // scale 0.72 from Update, and FollowerInteractionWheelLayoutController wrote a canvas-space pose
    // with scale 0.56 from Canvas.willRenderCanvases. The second always won, so the first was pure
    // per-frame waste (reflection, camera projection and two transform writes). The layout
    // controller is now the sole authority for wheel position and scale, and
    // FollowerWheelCloseLayoutRetentionController is the sole authority for hiding and restoring it.
    private void RestoreVisualScale(LocalSession session)
    {
        // Intentionally empty: scale capture and restoration belong to the close-retention
        // controller, which owns the pooled wheel's visual state across its whole hide lifecycle.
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

    /// <summary>
    /// Single, idempotent session exit. Every path (cancel, command, conversation close, modal
    /// release, wheel inactive, destroyed follower or owner, timeout, scene change, dispose) funnels
    /// through here, and a session that already ended is a no-op instead of touching state that now
    /// belongs to a newer session.
    /// </summary>
    private void EndSession(LocalSession session, FollowerSessionEndReason reason, string detail)
    {
        if (session.Ended)
        {
            return;
        }

        session.Ended = true;

        RestoreVisualScale(session);
        session.Wheel = null;
        session.LocalConversation = false;

        if (ReferenceEquals(_localConversationSession, session))
        {
            _localConversationSession = null;
        }

        _sessions.Remove(session.InteractionId);

        if (_sessions.Count == 0)
        {
            // Next local interaction reports again whether the global boundary engaged.
            FollowerConversationBoundaryPatch.ResetEngagedReport();
        }

        _log.LogInfo(
            $"[BF-FOLLOWER] LOCAL_END owner={FormatUnityObject(session.Owner)} " +
            $"follower={FormatUnityObject(session.Follower)} reason={Sanitize(detail)} " +
            $"kind={reason} generation={session.Generation.ToString(CultureInfo.InvariantCulture)}");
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

        object? vector = Activator.CreateInstance(vectorType, x, y, z) ??
            Activator.CreateInstance(vectorType);

        if (vector == null)
        {
            return;
        }

        SetMemberValue(vector, "x", x);
        SetMemberValue(vector, "y", y);
        SetMemberValue(vector, "z", z);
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
