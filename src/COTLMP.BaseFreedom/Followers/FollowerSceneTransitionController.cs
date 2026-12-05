using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Centralized boundary that tears down every local follower session before the game changes scene.
///
/// Observed defect this exists for: a player opened a follower wheel in the base while the other
/// player entered the church. The wheel lives on its own DontDestroyOnLoad canvas, so it survived
/// the transition and was still visible inside the church. Cancelling it there ran the stock hide,
/// but nothing ever cleared interaction_FollowerInteraction.Activated for a session whose scene had
/// already gone away, so the follower stayed reserved and the owner could not start any further
/// interaction.
///
/// MMTransition.Show is the last point at which every stock object involved is still valid, so the
/// abort runs there rather than from a SceneManager callback, which only fires once the old objects
/// are already destroyed. SceneManager callbacks are still used, both as a safety net for scene
/// changes that do not go through MMTransition and as the signal that the new scene is stable.
/// </summary>
internal sealed class FollowerSceneTransitionController : IDisposable
{
    private const string TransitionTypeName = "MMTools.MMTransition";
    private const float MaximumBlockSeconds = 12.0f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FollowerSceneTransitionController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;

    private IndependentFollowerInteractionController? _interactions;
    private FollowerInteractionRadialIsolationController? _radial;
    private FollowerGlobalModalOwnershipController? _modal;
    private FollowerWheelCloseLayoutRetentionController? _finalization;
    private FollowerInteractionWheelLayoutController? _layout;

    /// <summary>
    /// Typed hook the cooperative expansion registers so the transition boundary also tears down
    /// reservations, the player registry and every expansion module. Before 0.16.0 the context
    /// exposed ReleaseForSceneTransition but nothing ever called it, so expansion state survived a
    /// scene change while follower state did not.
    /// </summary>
    private Action<string>? _expansionRelease;

    private bool _started;
    private bool _blocking;
    private bool _inAbort;
    private float _blockingSince;
    private int _patchCount;

    internal FollowerSceneTransitionController(
        Harmony harmony,
        ManualLogSource log,
        PluginConfig config)
    {
        _harmony = harmony;
        _log = log;
        _config = config;
    }

    /// <summary>
    /// True while a scene transition is in flight. <see cref="IndependentFollowerInteractionController"/>
    /// consults this before creating a session, so a late interact input cannot resurrect a session
    /// into a scene that is being torn down.
    /// </summary>
    internal static bool InteractionsBlocked =>
        _active != null && _active._blocking;

    internal void Bind(
        IndependentFollowerInteractionController interactions,
        FollowerInteractionRadialIsolationController radial,
        FollowerGlobalModalOwnershipController modal,
        FollowerWheelCloseLayoutRetentionController finalization,
        FollowerInteractionWheelLayoutController layout)
    {
        _interactions = interactions;
        _radial = radial;
        _modal = modal;
        _finalization = finalization;
        _layout = layout;
    }

    /// <summary>Registers the cooperative expansion teardown. Called once during plugin startup.</summary>
    internal void BindExpansion(Action<string> expansionRelease)
    {
        _expansionRelease = expansionRelease;
    }

    internal void Start()
    {
        if (_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        _active = this;

        PatchTransitionEntryPoints();

        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        _started = true;

        _log.LogInfo(
            "[BF-FOLLOWER-TRANSITION] STARTED " +
            "preTransition=" + (_patchCount > 0 ? "mm-transition-prefix" : "scene-callbacks-only") +
            " patched=" + _patchCount.ToString(CultureInfo.InvariantCulture) +
            " sceneCallbacks=active-changed/unloaded/loaded " +
            "policy=abort-all-local-sessions-before-unload");
    }

    public void Dispose()
    {
        if (_started)
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        _blocking = false;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-TRANSITION] STOPPED");
    }

    internal void Tick()
    {
        if (!_blocking)
        {
            return;
        }

        // Defensive release: if a transition never reports completion the mod must not keep
        // follower interactions disabled for the rest of the session.
        if (Time.unscaledTime - _blockingSince >= MaximumBlockSeconds)
        {
            EndBlock("timeout");
        }
    }

    private void PatchTransitionEntryPoints()
    {
        Type? transitionType = AccessTools.TypeByName(TransitionTypeName) ??
            AccessTools.TypeByName("MMTransition");

        if (transitionType == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-TRANSITION] PATCH_FAILED reason=mm-transition-type-missing " +
                "behavior=scene-callback-cleanup-only");
            return;
        }

        // Show is the instance method every transition path funnels through, including the static
        // Play helper. Patching it captures room changes, biome changes and church entry alike.
        foreach (MethodInfo method in transitionType.GetMethods(InstanceFlags | StaticFlags))
        {
            if (!string.Equals(method.Name, "Show", StringComparison.Ordinal) &&
                !string.Equals(method.Name, "Play", StringComparison.Ordinal))
            {
                continue;
            }

            try
            {
                _harmony.Patch(
                    method,
                    prefix: new HarmonyMethod(
                        typeof(FollowerSceneTransitionController),
                        nameof(TransitionPrefix))
                    {
                        priority = 1000
                    });
                _patchCount++;
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    "[BF-FOLLOWER-TRANSITION] PATCH_FAILED method=" +
                    Text.Sanitize(method.Name) +
                    " error=" + Text.Sanitize(Text.Unwrap(exception).Message));
            }
        }
    }

    private static void TransitionPrefix(object[]? __args)
    {
        FollowerSceneTransitionController? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        string target = "<unknown>";
        if (__args != null)
        {
            for (int index = 0; index < __args.Length; index++)
            {
                if (__args[index] is string candidate && !string.IsNullOrEmpty(candidate))
                {
                    target = candidate;
                    break;
                }
            }
        }

        active.BeginTransition("mm-transition", target);
    }

    private void OnActiveSceneChanged(Scene previous, Scene next)
    {
        // Safety net for transitions that do not go through MMTransition. By this point the old
        // objects are already gone, so the abort runs in its destruction-safe form.
        BeginTransition("active-scene-changed", next.name);
        EndBlock("active-scene-changed");
    }

    private void OnSceneUnloaded(Scene scene)
    {
        BeginTransition("scene-unloaded", scene.name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EndBlock("scene-loaded:" + Text.Sanitize(scene.name));
    }

    /// <summary>
    /// Aborts every local session exactly once per transition. Re-entrancy is guarded because both
    /// MMTransition and the SceneManager callbacks can fire for the same logical transition.
    /// </summary>
    private void BeginTransition(string source, string target)
    {
        if (_inAbort)
        {
            return;
        }

        if (_blocking && _interactions != null && _interactions.SessionCount == 0)
        {
            // Already blocked and nothing left to abort.
            return;
        }

        _inAbort = true;
        try
        {
            int sessions = _interactions?.SessionCount ?? 0;

            _blocking = true;
            _blockingSince = Time.unscaledTime;

            if (sessions > 0)
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-TRANSITION] BEGIN source=" + Text.Sanitize(source) +
                    " target=" + Text.Sanitize(target) +
                    " sessions=" + sessions.ToString(CultureInfo.InvariantCulture) +
                    " generation=" + FollowerSceneGeneration.Current.ToString(CultureInfo.InvariantCulture));
            }

            // Order matters. Modal and conversation ownership are released first so that closing
            // the wheels cannot hand a global interface to a session that is about to disappear.
            int releasedModals = _modal?.ReleaseForSceneTransition() ?? 0;
            _radial?.ReleaseForSceneTransition();
            _finalization?.ReleaseForSceneTransition();
            _layout?.ReleaseForSceneTransition();

            int aborted = _interactions?.AbortAllSessions("scene-transition") ?? 0;

            // Expansion modules are released in the same boundary, before the generation advances,
            // so reservations, pings, indicators, prompts, cursors and work state from the outgoing
            // scene are gone while their objects are still identifiable.
            if (_expansionRelease != null)
            {
                try
                {
                    _expansionRelease(source);
                }
                catch (Exception exception)
                {
                    _log.LogWarning(
                        "[BF-FOLLOWER-TRANSITION] EXPANSION_RELEASE_FAILED error=" +
                        Text.Sanitize(Text.Unwrap(exception).Message));
                }
            }

            NavigatorOwnershipCoordinator.ResetForSceneTransition();

            if (aborted > 0 || releasedModals > 0)
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-TRANSITION] SESSION_ABORT aborted=" +
                    aborted.ToString(CultureInfo.InvariantCulture) +
                    " modalsReleased=" + releasedModals.ToString(CultureInfo.InvariantCulture) +
                    " source=" + Text.Sanitize(source));

                _log.LogInfo(
                    "[BF-FOLLOWER-TRANSITION] NAVIGATOR_RELEASE owner=stock selectable=validated");
            }

            // Everything created before this point belongs to the previous generation and will be
            // ignored by any delayed stock callback that arrives after the new scene is running.
            int generation = FollowerSceneGeneration.Advance();

            if (aborted > 0 || releasedModals > 0)
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-TRANSITION] COMPLETE generation=" +
                    generation.ToString(CultureInfo.InvariantCulture) +
                    " newInteractions=blocked-until-scene-stable");
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-TRANSITION] ABORT_FAILED error=" +
                Text.Sanitize(Text.Unwrap(exception).Message) +
                " behavior=sessions-invalidated-by-generation");
            FollowerSceneGeneration.Advance();
        }
        finally
        {
            _inAbort = false;
        }
    }

    private void EndBlock(string reason)
    {
        if (!_blocking)
        {
            return;
        }

        _blocking = false;
        NavigatorOwnershipCoordinator.DropInvalidSelectable("scene-transition-complete");

        OperationalLog.Detail(
            _log,
            "[BF-FOLLOWER-TRANSITION] UNBLOCKED reason=" + Text.Sanitize(reason) +
            " generation=" + FollowerSceneGeneration.Current.ToString(CultureInfo.InvariantCulture));
    }
}
