using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Keeps a local follower conversation from applying the game's global cinematic boundary.
///
/// The stock path is <c>GameManager.OnConversationNew</c>, and reading it is what finally explained
/// why the second player froze and the camera pinned itself to the follower even with the wheel
/// running locally:
///
/// <code>
/// public void OnConversationNew(bool SetPlayerInactive, bool SnapLetterBox, bool showLetterBox, PlayerFarming playerFarming)
/// {
///     shouldPlayerBeInactiveDuringConversation = SetPlayerInactive;
///     ResetCachedCameraTargets();
///     CameraSetConversationMode(toggle: true);      // CamFollowTarget.IN_CONVERSATION = true
///     CacheCameraTargets();
///     RemoveAllFromCamera();                        // BOTH players dropped from the camera
///     if (SetPlayerInactive &amp;&amp; playerFarming != null)
///     {
///         foreach (PlayerFarming player in PlayerFarming.players)
///         {
///             player.SetInactive();                 // EVERY player frozen, not just the initiator
///         }
///         FreezeAllies();
///     }
///     ...HUD_Manager.Hide / LetterBox.Show / dither...
/// }
/// </code>
///
/// <c>OnConversationNext</c> then calls <c>RemoveAllFromCamera(); AddToCamera(Speaker)</c>, which is
/// what leaves the camera framing the follower alone.
///
/// The previous approach only cleared <c>MMConversation.isPlaying</c> around
/// <c>CameraFollowTarget.LateUpdate</c>. That hides one symptom; it does not stop the camera targets
/// being cleared, nor the other player being set inactive.
///
/// While a local conversation is running this patch therefore:
/// <list type="bullet">
/// <item>sets only the owning player inactive, leaving the other free to move and interact;</item>
/// <item>leaves the shared camera targets alone, so both players stay framed;</item>
/// <item>skips the conversation camera mode, the letterbox and the HUD hide.</item>
/// </list>
///
/// Everything else — quests, tutorials, level-up, rituals and scripted sequences — never opens a
/// local session, so <see cref="FollowerInteractionRuntimeState.HasLocalRoutineScope"/> is false and
/// every one of these patches falls straight through to the stock body.
/// </summary>
internal static class FollowerConversationBoundaryPatch
{
    private const BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static MethodInfo? _setInactiveMethod;
    private static MethodInfo? _setStateForAllPlayersMethod;
    private static bool _resolved;
    private static ManualLogSource? _log;
    private static bool _engagedReported;

    /// <summary>True once ConversationNewPrefix has taken over the current conversation.</summary>
    private static bool _boundaryEngaged;

    /// <summary>
    /// Installs the boundary. Returns the methods that were patched so the caller can report the
    /// count; an unavailable contract leaves the stock path untouched.
    /// </summary>
    internal static IReadOnlyList<MethodBase> Install(Harmony harmony, ManualLogSource log)
    {
        List<MethodBase> patched = new(5);
        _log = log;
        _engagedReported = false;
        _boundaryEngaged = false;

        Type? gameManager = AccessTools.TypeByName("GameManager");
        if (gameManager == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER] CONVERSATION_BOUNDARY_UNAVAILABLE reason=game-manager-missing " +
                "behavior=stock-global-conversation");
            return patched;
        }

        // The four-argument overload is the one every other overload funnels into.
        MethodInfo? conversationNew = gameManager.GetMethod(
            "OnConversationNew",
            InstanceFlags,
            binder: null,
            types: new[]
            {
                typeof(bool),
                typeof(bool),
                typeof(bool),
                AccessTools.TypeByName("PlayerFarming") ?? typeof(object)
            },
            modifiers: null);

        TryPatch(harmony, log, conversationNew, nameof(ConversationNewPrefix), patched);

        MethodInfo? conversationNext = gameManager.GetMethod("OnConversationNext", InstanceFlags);
        TryPatch(harmony, log, conversationNext, nameof(ConversationNextPrefix), patched);

        MethodInfo? conversationEnd = gameManager.GetMethod("OnConversationEnd", InstanceFlags);
        TryPatch(harmony, log, conversationEnd, nameof(ConversationEndPrefix), patched);

        MethodInfo? cameraMode = gameManager.GetMethod("CameraSetConversationMode", InstanceFlags);
        TryPatch(harmony, log, cameraMode, nameof(CameraConversationModePrefix), patched);

        MethodInfo? removeAll = gameManager.GetMethod("RemoveAllFromCamera", InstanceFlags);
        TryPatch(harmony, log, removeAll, nameof(RemoveAllFromCameraPrefix), patched);

        log.LogInfo(
            "[BF-FOLLOWER] CONVERSATION_BOUNDARY patched=" + patched.Count +
            " scope=local-owner-only camera=shared-targets-kept letterbox=skipped " +
            "otherPlayer=stays-active fallback=stock-for-quests-and-sequences");

        return patched;
    }

    private static void TryPatch(
        Harmony harmony,
        ManualLogSource log,
        MethodBase? target,
        string prefixName,
        List<MethodBase> patched)
    {
        if (target == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER] CONVERSATION_BOUNDARY_PARTIAL missing=" + prefixName +
                " behavior=that-step-stays-stock");
            return;
        }

        try
        {
            harmony.Patch(
                target,
                prefix: new HarmonyMethod(typeof(FollowerConversationBoundaryPatch), prefixName));
            patched.Add(target);
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER] CONVERSATION_BOUNDARY_FAILED patch=" + prefixName +
                " error=" + Text.Sanitize(Text.Unwrap(exception).Message));
        }
    }

    /// <summary>
    /// Replaces the global conversation entry with an owner-scoped one while a local conversation
    /// is running. Returning false skips the stock body, which is the only way to stop it freezing
    /// the other player and clearing the camera targets.
    /// </summary>
    private static bool ConversationNewPrefix(object[] __args)
    {
        if (!FollowerInteractionRuntimeState.HasLocalRoutineScope())
        {
            return true;
        }

        // The named player is not necessarily the one who interacted. interaction_FollowerInteraction
        // calls GameManager.OnConversationNew() with no arguments, and the stock overload then fills
        // in PlayerFarming.Instance — the lamb — even when the interaction belongs to the other
        // player. Honouring only the named player therefore declined exactly the case this boundary
        // exists for, and the stock body froze BOTH players and showed the letterbox.
        object? candidate = __args.Length > 3 ? __args[3] : null;
        object? owner = FollowerInteractionRuntimeState.ResolveLocalOwner(candidate) ??
            FollowerInteractionRuntimeState.ResolveLocalOwner(null);

        if (owner == null)
        {
            // Ambiguous: two local sessions and no usable name. Stock, and the end stays stock too.
            return true;
        }

        bool setPlayerInactive = __args.Length > 0 && __args[0] is true;
        if (setPlayerInactive)
        {
            SetInactive(owner);
        }

        // From here the boundary owns this conversation. Only a boundary that opened may close: the
        // stock entry shows the letterbox, hides the HUD and freezes the allies, and only the stock
        // exit undoes those. Taking over one side and not the other left LetterBox.IsPlaying true
        // forever, which makes Interactor.IsInStateToInteract false for every player.
        _boundaryEngaged = true;
        ReportEngaged("conversation-new", owner);
        return false;
    }

    /// <summary>
    /// One line the first time the boundary actually takes over in a session, so a runtime log
    /// shows whether it engaged instead of only that it was installed. The 0.19.3 session could
    /// only be diagnosed by spotting the stock <c>Debug.Log</c> from <c>OnConversationNext</c>.
    /// </summary>
    private static void ReportEngaged(string step, object? owner)
    {
        if (_engagedReported || _log == null)
        {
            return;
        }

        _engagedReported = true;
        _log.LogInfo(
            "[BF-FOLLOWER] CONVERSATION_BOUNDARY_ENGAGED step=" + step +
            " owner=" + UnityLiveness.Describe(owner) +
            " otherPlayer=active camera=shared");
    }


    /// <summary>
    /// <c>OnConversationNext</c> clears every camera target and adds only the speaker. That is what
    /// pins the camera to the follower, so a local conversation skips it entirely.
    /// </summary>
    private static bool ConversationNextPrefix()
    {
        // Only for a conversation this boundary opened. Skipping the camera framing of a stock
        // conversation would leave that conversation half-applied.
        if (!_boundaryEngaged || !FollowerInteractionRuntimeState.HasLocalRoutineScope())
        {
            return true;
        }

        ReportEngaged("conversation-next", FollowerInteractionRuntimeState.ResolveLocalOwner(null));
        return false;
    }

    /// <summary>
    /// The matching exit, and only for a conversation this boundary actually opened.
    ///
    /// The stock exit is what calls <c>LetterBox.Hide</c>, <c>UnFreezeAllies</c> and
    /// <c>CameraSetConversationMode(false)</c>. When the stock entry ran — because the boundary
    /// declined it — those are the only things that undo it, so skipping the exit left
    /// <c>LetterBox.IsPlaying</c> true and every player unable to interact.
    /// </summary>
    private static bool ConversationEndPrefix(object[] __args)
    {
        if (!_boundaryEngaged)
        {
            // The stock opened this conversation; the stock has to close it.
            return true;
        }

        _boundaryEngaged = false;

        bool setPlayerToIdle = __args.Length == 0 || __args[0] is not false;
        if (setPlayerToIdle)
        {
            // Releases the owner from the InActive the boundary's own entry applied.
            SetStateForAllPlayers();
        }

        _log?.LogInfo(
            "[BF-FOLLOWER] CONVERSATION_BOUNDARY_RELEASED setPlayerToIdle=" +
            Text.Bool(setPlayerToIdle) +
            " players=restored letterbox=never-shown hud=never-hidden");

        return false;
    }

    private static bool CameraConversationModePrefix(object[] __args)
    {
        // Turning the mode OFF is always allowed: it can only ever restore the shared camera.
        if (__args.Length > 0 && __args[0] is false)
        {
            return true;
        }

        return !(_boundaryEngaged && FollowerInteractionRuntimeState.HasLocalRoutineScope());
    }

    private static bool RemoveAllFromCameraPrefix()
    {
        return !(_boundaryEngaged && FollowerInteractionRuntimeState.HasLocalRoutineScope());
    }

    /// <summary>
    /// Hard reset. A local session ending, a scene boundary or teardown must never leave the
    /// boundary believing it still owns a conversation, or the next stock exit would be skipped.
    /// </summary>
    internal static void Reset()
    {
        _boundaryEngaged = false;
        _engagedReported = false;
        _boundaryEngaged = false;
    }

    /// <summary>True while this boundary owns the conversation currently running.</summary>
    internal static bool IsEngaged => _boundaryEngaged;

    private static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            Type? playerType = AccessTools.TypeByName("PlayerFarming");
            _setInactiveMethod = playerType?.GetMethod(
                "SetInactive",
                InstanceFlags,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);

            _setStateForAllPlayersMethod = playerType?.GetMethod(
                "SetStateForAllPlayers",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        }
        catch
        {
        }
    }

    private static void SetInactive(object owner)
    {
        EnsureResolved();

        try
        {
            _setInactiveMethod?.Invoke(owner, null);
        }
        catch
        {
        }
    }

    private static void SetStateForAllPlayers()
    {
        EnsureResolved();

        try
        {
            _setStateForAllPlayersMethod?.Invoke(null, null);
        }
        catch
        {
        }
    }
}
