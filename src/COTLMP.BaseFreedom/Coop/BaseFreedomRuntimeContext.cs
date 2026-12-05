using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Contract every cooperative feature implements.
///
/// A feature that cannot bind its game contract disables only itself and logs a single
/// START_FAILED line naming the stock behaviour that remains. It must never prevent the other
/// features, or the rest of Base Freedom, from loading.
/// </summary>
internal interface ICoopFeature : IDisposable
{
    /// <summary>Log prefix, e.g. "BF-PING". Used for the single startup line and failures.</summary>
    string FeatureId { get; }

    /// <summary>False when the feature flag is off; the feature is then never constructed's Start.</summary>
    bool IsEnabledByConfig { get; }

    /// <summary>True once Start bound every contract it needs.</summary>
    bool IsStarted { get; }

    /// <summary>Binds contracts and installs patches. Must not throw.</summary>
    void Start();

    /// <summary>Per-frame work. Must be cheap and allocation free.</summary>
    void Tick();

    /// <summary>Drops every reference belonging to the outgoing scene generation.</summary>
    void ReleaseForSceneTransition();
}

/// <summary>
/// Shared services handed to every cooperative feature, so none of them re-derives player identity,
/// reservations, scene generation or liveness on its own.
///
/// This is the seam that keeps the expansion from becoming eight isolated implementations of the
/// same four concerns.
/// </summary>
internal sealed class BaseFreedomRuntimeContext
{
    private readonly List<ICoopFeature> _features = new(8);

    internal BaseFreedomRuntimeContext(
        Harmony harmony,
        ManualLogSource log,
        PluginConfig config)
    {
        Harmony = harmony;
        Log = log;
        Config = config;
        Players = new CoopPlayerRegistry(log);
        GlobalSurfaces = new CoopGlobalSurfaceCoordinator(log);
        Reservations = new CoopInteractionReservationService(log);
    }

    internal Harmony Harmony { get; }
    internal ManualLogSource Log { get; }
    internal PluginConfig Config { get; }
    internal CoopPlayerRegistry Players { get; }
    internal CoopInteractionReservationService Reservations { get; }

    internal int SceneGeneration => FollowerSceneGeneration.Current;

    internal IReadOnlyList<ICoopFeature> Features => _features;

    /// <summary>Global singleton UI surfaces, shared by the work and building modules.</summary>
    internal CoopGlobalSurfaceCoordinator GlobalSurfaces { get; }

    /// <summary>
    /// Typed feature lookup, so one module can reach another without reflection and without
    /// depending on a fragile static. Registration order does not matter: a module that starts
    /// earlier simply gets null until the other one is registered.
    /// </summary>
    internal bool TryGetFeature<TFeature>(out TFeature? feature)
        where TFeature : class, ICoopFeature
    {
        for (int index = 0; index < _features.Count; index++)
        {
            if (_features[index] is TFeature match)
            {
                feature = match;
                return true;
            }
        }

        feature = null;
        return false;
    }

    internal bool Bind()
    {
        return Players.Bind();
    }

    /// <summary>
    /// Starts a feature in isolation. A configuration-disabled feature is skipped silently; a
    /// feature whose Start throws is reported and dropped without affecting the others.
    /// </summary>
    internal void Register(ICoopFeature feature)
    {
        if (!feature.IsEnabledByConfig)
        {
            return;
        }

        try
        {
            feature.Start();
        }
        catch (Exception exception)
        {
            Log.LogWarning(
                "[" + feature.FeatureId + "] START_FAILED reason=exception error=" +
                Text.Sanitize(Text.Unwrap(exception).Message) +
                " behavior=stock");
            DisposeFailedFeature(feature, "start-threw");
            return;
        }

        if (!feature.IsStarted)
        {
            // The feature already logged why. It may still have created a canvas, a texture, a
            // Harmony patch or a static _active before giving up, so it is disposed rather than
            // simply dropped.
            DisposeFailedFeature(feature, "start-incomplete");
            return;
        }

        _features.Add(feature);
    }

    /// <summary>
    /// Best-effort teardown of a feature that never reached a started state. Its own Dispose is the
    /// only thing that knows what it managed to create.
    /// </summary>
    private void DisposeFailedFeature(ICoopFeature feature, string reason)
    {
        try
        {
            feature.Dispose();
            OperationalLog.Detail(
                Log,
                "[" + feature.FeatureId + "] PARTIAL_STATE_RELEASED reason=" + reason);
        }
        catch (Exception exception)
        {
            Log.LogWarning(
                "[" + feature.FeatureId + "] PARTIAL_STATE_RELEASE_FAILED error=" +
                Text.Sanitize(Text.Unwrap(exception).Message));
        }
    }

    internal void Tick()
    {
        Players.Tick();
        Reservations.Tick();

        // Owned by the context, not by an optional feature: BuildCatalog must keep being released
        // even when IndependentBaseWork is disabled and only CoopBuilding is on.
        GlobalSurfaces.Tick();

        for (int index = 0; index < _features.Count; index++)
        {
            ICoopFeature feature = _features[index];
            try
            {
                feature.Tick();
            }
            catch (Exception exception)
            {
                // One failing feature must not stop the others in the same frame. The message is
                // throttled because a broken feature would otherwise log every frame.
                OperationalLog.Throttled(
                    Log,
                    "tick-failed:" + feature.FeatureId,
                    "[" + feature.FeatureId + "] TICK_FAILED error=" +
                    Text.Sanitize(Text.Unwrap(exception).Message));
            }
        }
    }

    internal void ReleaseForSceneTransition(string reason)
    {
        // Runs before FollowerSceneGeneration.Advance, so the outgoing reservations still carry the
        // current generation. ReleaseAllForScene compares against the current generation and would
        // therefore match nothing here, leaving them alive until the one-second sweep. No
        // reservation may cross a scene, so the boundary clears all of them outright.
        // Ordered so each feature closes its own durable state through its own exit path first,
        // and the shared services only sweep whatever is genuinely left over. Reversing this would
        // pull the tokens out from under a feature that still needs them to close cleanly.
        for (int index = 0; index < _features.Count; index++)
        {
            ICoopFeature feature = _features[index];
            try
            {
                feature.ReleaseForSceneTransition();
            }
            catch (Exception exception)
            {
                Log.LogWarning(
                    "[" + feature.FeatureId + "] SCENE_RELEASE_FAILED error=" +
                    Text.Sanitize(Text.Unwrap(exception).Message));
            }
        }

        GlobalSurfaces.ReleaseAll(reason);
        Reservations.ReleaseAllForTransition(reason);
        Players.Reset(reason);
    }

    internal void Dispose()
    {
        for (int index = _features.Count - 1; index >= 0; index--)
        {
            try
            {
                _features[index].Dispose();
            }
            catch
            {
            }
        }

        _features.Clear();
        Reservations.ReleaseAll("plugin-dispose");
        GlobalSurfaces.ReleaseAll("plugin-dispose");
        Players.Reset("plugin-dispose");

        // Frees the runtime-generated sprites and textures shared by every overlay. Stock assets
        // are never touched.
        CoopMarkerVisual.Dispose();
    }

    /// <summary>Single line naming every feature that actually started. Emitted once at startup.</summary>
    internal void LogStartupSummary()
    {
        if (_features.Count == 0)
        {
            Log.LogInfo("[BF-COOP] EXPANSION_IDLE features=0 reason=all-disabled-or-unavailable");
            return;
        }

        string names = string.Empty;
        for (int index = 0; index < _features.Count; index++)
        {
            names += index == 0 ? _features[index].FeatureId : "," + _features[index].FeatureId;
        }

        Log.LogInfo(
            "[BF-COOP] EXPANSION_STARTED features=" +
            _features.Count.ToString(CultureInfo.InvariantCulture) +
            " active=" + names +
            " players=" + Players.BoundPlayerCount.ToString(CultureInfo.InvariantCulture) +
            " maxPlayers=2");
    }

    /// <summary>Cheap snapshot for the diagnostic export. Performs no scanning.</summary>
    internal string DescribeState()
    {
        return "features=" + _features.Count.ToString(CultureInfo.InvariantCulture) +
            " players=" + Players.BoundPlayerCount.ToString(CultureInfo.InvariantCulture) +
            " generation=" + SceneGeneration.ToString(CultureInfo.InvariantCulture) +
            " reservations=" + Reservations.ActiveCount.ToString(CultureInfo.InvariantCulture) +
            " surfaces=" + GlobalSurfaces.ActiveCount.ToString(CultureInfo.InvariantCulture);
    }
}
