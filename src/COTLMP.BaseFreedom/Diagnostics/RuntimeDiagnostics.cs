using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityCamera = UnityEngine.Camera;

namespace COTLMP.BaseFreedom.Diagnostics;

internal sealed class RuntimeDiagnostics : IDisposable
{
    private const int MaximumLoggedPlayerCandidates = 80;

    private static readonly string[] PlayerTerms =
    {
        "player",
        "lamb",
        "goat",
        "coop",
        "co-op",
        "multiplayer",
        "cotlmp"
    };

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;

    private float _nextSnapshotAt;
    private int _snapshotsInCurrentScene;
    private bool _cameraInventoryLoggedInCurrentScene;
    private bool _started;

    internal RuntimeDiagnostics(ManualLogSource log, PluginConfig config)
    {
        _log = log;
        _config = config;
    }

    internal void Start()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;

        if (_config.LogTypeInventory.Value)
        {
            DiagnosticTypeCatalog.LogInventory(_log);
        }

        _nextSnapshotAt = Time.unscaledTime + 1.0f;
        _log.LogInfo("[BF-DIAG] Runtime diagnostics started. No gameplay, input or camera values are modified.");
    }

    internal void Tick()
    {
        if (!_started || !_config.DiagnosticsEnabled.Value)
        {
            return;
        }

        int maximumSnapshots = Math.Max(1, _config.MaximumSnapshotsPerScene.Value);
        if (_snapshotsInCurrentScene >= maximumSnapshots)
        {
            return;
        }

        if (Time.unscaledTime < _nextSnapshotAt)
        {
            return;
        }

        CaptureSnapshot("interval");
        _nextSnapshotAt = Time.unscaledTime + Math.Max(1.0f, _config.SnapshotIntervalSeconds.Value);
    }

    public void Dispose()
    {
        if (!_started)
        {
            return;
        }

        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        _started = false;
        _log.LogInfo("[BF-DIAG] Runtime diagnostics stopped.");
    }

    private void OnActiveSceneChanged(Scene previousScene, Scene nextScene)
    {
        _snapshotsInCurrentScene = 0;
        _cameraInventoryLoggedInCurrentScene = false;
        _nextSnapshotAt = Time.unscaledTime + 1.0f;

        _log.LogInfo(
            $"[BF-DIAG] SCENE_CHANGED from={Sanitize(previousScene.name)}:{previousScene.handle} " +
            $"to={Sanitize(nextScene.name)}:{nextScene.handle}");
    }

    private void CaptureSnapshot(string reason)
    {
        try
        {
            Scene activeScene = SceneManager.GetActiveScene();
            _snapshotsInCurrentScene++;

            _log.LogInfo(
                $"[BF-DIAG] SNAPSHOT_BEGIN number={_snapshotsInCurrentScene} reason={reason} " +
                $"scene={Sanitize(activeScene.name)} handle={activeScene.handle} loaded={activeScene.isLoaded} " +
                $"time={Format(Time.unscaledTime)}");

            bool shouldLogAllCameras = !_cameraInventoryLoggedInCurrentScene
                                       || _config.LogAllCamerasEverySnapshot.Value;

            if (shouldLogAllCameras)
            {
                LogCameras(activeOnly: false);
                _cameraInventoryLoggedInCurrentScene = true;
            }
            else
            {
                LogCameras(activeOnly: true);
            }

            if (_config.LogFocusedRuntimeState.Value)
            {
                FocusedRuntimeDiagnostics.LogSnapshot(
                    _log,
                    includeMemberInventory: _snapshotsInCurrentScene == 1);
            }

            if (_config.LogGenericPlayerCandidates.Value)
            {
                LogPlayerCandidates();
            }

            _log.LogInfo("[BF-DIAG] SNAPSHOT_END");
        }
        catch (Exception exception)
        {
            _log.LogError($"[BF-DIAG] Snapshot failed: {exception}");
        }
    }

    private void LogCameras(bool activeOnly)
    {
        UnityCamera[] cameras = Resources.FindObjectsOfTypeAll<UnityCamera>()
            .Where(IsRuntimeCamera)
            .Where(camera => !activeOnly || (camera.gameObject.activeInHierarchy && camera.enabled))
            .OrderBy(camera => camera.gameObject.scene.name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(camera => camera.name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(camera => camera.GetInstanceID())
            .ToArray();

        _log.LogInfo($"[BF-DIAG] CAMERAS count={cameras.Length} activeOnly={activeOnly}");

        foreach (UnityCamera camera in cameras)
        {
            LogCamera(camera);
        }
    }

    private void LogCamera(UnityCamera camera)
    {
        try
        {
            Transform transform = camera.transform;
            string componentTypes = string.Join(
                ",",
                camera.GetComponents<Component>()
                    .Where(component => component != null && component is not Transform && component is not UnityCamera)
                    .Select(component => component.GetType().FullName ?? component.GetType().Name)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .Select(Sanitize));

            _log.LogInfo(
                $"[BF-DIAG] CAMERA id={camera.GetInstanceID()} object={Sanitize(camera.name)} " +
                $"scene={Sanitize(camera.gameObject.scene.name)} active={camera.gameObject.activeInHierarchy} enabled={camera.enabled} " +
                $"orthographic={camera.orthographic} orthoSize={Format(camera.orthographicSize)} fov={Format(camera.fieldOfView)} " +
                $"aspect={Format(camera.aspect)} depth={Format(camera.depth)} targetDisplay={camera.targetDisplay} " +
                $"pixel={camera.pixelWidth}x{camera.pixelHeight} rect={FormatRect(camera.rect)} " +
                $"position={FormatVector(transform.position)} rotation={FormatVector(transform.eulerAngles)} " +
                $"path={Sanitize(GetHierarchyPath(transform))} components={componentTypes}");
        }
        catch (Exception exception)
        {
            _log.LogWarning($"[BF-DIAG] Camera inspection failed: {exception.Message}");
        }
    }

    private void LogPlayerCandidates()
    {
        var candidates = new List<MonoBehaviour>();

        foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            try
            {
                if (behaviour == null)
                {
                    continue;
                }

                Scene scene = behaviour.gameObject.scene;
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    continue;
                }

                string typeName = behaviour.GetType().FullName ?? behaviour.GetType().Name;
                string objectName = behaviour.gameObject.name;
                if (!MatchesPlayerTerm(typeName) && !MatchesPlayerTerm(objectName))
                {
                    continue;
                }

                candidates.Add(behaviour);
            }
            catch
            {
                // Objects can be destroyed while Unity enumerates them. They are irrelevant to this snapshot.
            }
        }

        MonoBehaviour[] orderedCandidates = candidates
            .GroupBy(candidate => candidate.GetInstanceID())
            .Select(group => group.First())
            .OrderBy(candidate => candidate.gameObject.scene.name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(candidate => candidate.gameObject.name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(candidate => candidate.GetType().FullName, StringComparer.OrdinalIgnoreCase)
            .Take(MaximumLoggedPlayerCandidates)
            .ToArray();

        _log.LogInfo(
            $"[BF-DIAG] PLAYER_CANDIDATES count={candidates.Count} logged={orderedCandidates.Length} " +
            $"truncated={candidates.Count > MaximumLoggedPlayerCandidates}");

        foreach (MonoBehaviour candidate in orderedCandidates)
        {
            try
            {
                Transform transform = candidate.transform;
                string typeName = candidate.GetType().FullName ?? candidate.GetType().Name;

                _log.LogInfo(
                    $"[BF-DIAG] PLAYER_CANDIDATE id={candidate.GetInstanceID()} type={Sanitize(typeName)} " +
                    $"object={Sanitize(candidate.gameObject.name)} scene={Sanitize(candidate.gameObject.scene.name)} " +
                    $"active={candidate.gameObject.activeInHierarchy} enabled={candidate.enabled} " +
                    $"position={FormatVector(transform.position)} path={Sanitize(GetHierarchyPath(transform))}");
            }
            catch (Exception exception)
            {
                _log.LogWarning($"[BF-DIAG] Player candidate inspection failed: {exception.Message}");
            }
        }
    }

    private static bool IsRuntimeCamera(UnityCamera camera)
    {
        if (camera == null)
        {
            return false;
        }

        Scene scene = camera.gameObject.scene;
        return scene.IsValid() && scene.isLoaded;
    }

    private static bool MatchesPlayerTerm(string value)
    {
        return PlayerTerms.Any(term => value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static string GetHierarchyPath(Transform transform)
    {
        var names = new Stack<string>();
        Transform? current = transform;

        while (current != null)
        {
            names.Push(current.name);
            current = current.parent;
        }

        return string.Join("/", names);
    }

    private static string FormatVector(Vector3 value)
    {
        return $"({Format(value.x)},{Format(value.y)},{Format(value.z)})";
    }

    private static string FormatRect(Rect value)
    {
        return $"({Format(value.x)},{Format(value.y)},{Format(value.width)},{Format(value.height)})";
    }

    private static string Format(float value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrEmpty(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
