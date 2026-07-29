using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace COTLMP.BaseFreedom.Camera;

internal sealed class BaseCameraZoomController : IDisposable
{
    private const float PollIntervalSeconds = 0.20f;
    private const string BaseScenePrefix = "Base Biome";
    private const string CameraControllerTypeName = "CameraFollowTarget";
    private const string MainPlayerName = "PlayerPrefab(Clone)";
    private const string CoopPlayerPrefix = "COOP PLAYER";

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;

    private float _nextPollAt;
    private MonoBehaviour? _cameraController;
    private FieldInfo? _minimumZoomField;
    private FieldInfo? _maximumZoomField;
    private float _originalMinimumZoom;
    private float _originalMaximumZoom;
    private bool _originalValuesCaptured;
    private bool _overrideApplied;
    private int _lastLoggedPlayerCount = -1;
    private float _lastLoggedMinimumZoom = float.NaN;
    private float _lastLoggedMaximumZoom = float.NaN;
    private bool _warnedControllerMissing;
    private bool _warnedFieldsMissing;

    internal BaseCameraZoomController(ManualLogSource log, PluginConfig config)
    {
        _log = log;
        _config = config;
    }

    internal void Tick()
    {
        if (Time.unscaledTime < _nextPollAt)
        {
            return;
        }

        _nextPollAt = Time.unscaledTime + PollIntervalSeconds;

        if (!_config.CameraEnabled.Value)
        {
            Restore("disabled");
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (!IsBaseScene(activeScene))
        {
            Restore("outside-base");
            ClearBinding();
            return;
        }

        int activePlayerCount = CountActivePlayers(activeScene);
        if (activePlayerCount < 2)
        {
            Restore("fewer-than-two-players");
            return;
        }

        if (!EnsureCameraBinding(activeScene))
        {
            return;
        }

        Apply(activePlayerCount);
    }

    public void Dispose()
    {
        Restore("dispose");
        ClearBinding();
    }

    private bool EnsureCameraBinding(Scene activeScene)
    {
        if (_cameraController != null &&
            _cameraController.gameObject.scene == activeScene &&
            _cameraController.gameObject.activeInHierarchy)
        {
            return _originalValuesCaptured;
        }

        Restore("camera-rebind");
        ClearBinding();

        foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            try
            {
                if (behaviour == null ||
                    behaviour.gameObject.scene != activeScene ||
                    !behaviour.gameObject.activeInHierarchy ||
                    !string.Equals(behaviour.GetType().Name, CameraControllerTypeName, StringComparison.Ordinal))
                {
                    continue;
                }

                Type controllerType = behaviour.GetType();
                FieldInfo? minimumZoomField = controllerType.GetField("MinZoom", InstanceFlags);
                FieldInfo? maximumZoomField = controllerType.GetField("MaxZoom", InstanceFlags);

                if (minimumZoomField == null || maximumZoomField == null)
                {
                    if (!_warnedFieldsMissing)
                    {
                        _warnedFieldsMissing = true;
                        _log.LogWarning(
                            "[BF-CAMERA] CameraFollowTarget encontrado, mas MinZoom/MaxZoom não estão disponíveis. " +
                            "O protótipo não alterará a câmera.");
                    }

                    return false;
                }

                if (!TryReadFloat(minimumZoomField, behaviour, out float minimumZoom) ||
                    !TryReadFloat(maximumZoomField, behaviour, out float maximumZoom))
                {
                    if (!_warnedFieldsMissing)
                    {
                        _warnedFieldsMissing = true;
                        _log.LogWarning(
                            "[BF-CAMERA] MinZoom/MaxZoom não puderam ser lidos como valores numéricos. " +
                            "O protótipo não alterará a câmera.");
                    }

                    return false;
                }

                _cameraController = behaviour;
                _minimumZoomField = minimumZoomField;
                _maximumZoomField = maximumZoomField;
                _originalMinimumZoom = minimumZoom;
                _originalMaximumZoom = maximumZoom;
                _originalValuesCaptured = true;
                _warnedControllerMissing = false;
                _warnedFieldsMissing = false;

                _log.LogInfo(
                    $"[BF-CAMERA] PROTOTYPE_BOUND object={Sanitize(behaviour.gameObject.name)} " +
                    $"scene={Sanitize(activeScene.name)} originalMinZoom={Format(minimumZoom)} " +
                    $"originalMaxZoom={Format(maximumZoom)}");

                return true;
            }
            catch
            {
                // Unity objects may be destroyed while the scene is being enumerated.
            }
        }

        if (!_warnedControllerMissing)
        {
            _warnedControllerMissing = true;
            _log.LogWarning(
                $"[BF-CAMERA] CameraFollowTarget ativo não encontrado em {Sanitize(activeScene.name)}. " +
                "O protótipo aguardará o próximo ciclo.");
        }

        return false;
    }

    private void Apply(int activePlayerCount)
    {
        if (_cameraController == null ||
            _minimumZoomField == null ||
            _maximumZoomField == null ||
            !_originalValuesCaptured)
        {
            return;
        }

        float minimumMultiplier = Mathf.Max(0.1f, _config.MinimumZoom.Value);
        float maximumMultiplier = Mathf.Max(1.0f, _config.MaximumZoom.Value);
        float margin = Mathf.Max(0.0f, _config.ZoomMargin.Value);

        float desiredMinimumZoom = Mathf.Max(0.1f, _originalMinimumZoom * minimumMultiplier);
        float desiredMaximumZoom = Mathf.Max(
            desiredMinimumZoom + 0.1f,
            (_originalMaximumZoom * maximumMultiplier) + margin);

        if (!TryWriteFloat(_minimumZoomField, _cameraController, desiredMinimumZoom) ||
            !TryWriteFloat(_maximumZoomField, _cameraController, desiredMaximumZoom))
        {
            _log.LogWarning(
                "[BF-CAMERA] Falha ao aplicar MinZoom/MaxZoom. Os valores originais serão restaurados quando possível.");
            return;
        }

        bool stateChanged = !_overrideApplied ||
            _lastLoggedPlayerCount != activePlayerCount ||
            !Approximately(_lastLoggedMinimumZoom, desiredMinimumZoom) ||
            !Approximately(_lastLoggedMaximumZoom, desiredMaximumZoom);

        _overrideApplied = true;

        if (!stateChanged)
        {
            return;
        }

        _lastLoggedPlayerCount = activePlayerCount;
        _lastLoggedMinimumZoom = desiredMinimumZoom;
        _lastLoggedMaximumZoom = desiredMaximumZoom;

        _log.LogInfo(
            $"[BF-CAMERA] PROTOTYPE_APPLIED players={activePlayerCount} " +
            $"minZoom={Format(desiredMinimumZoom)} maxZoom={Format(desiredMaximumZoom)} " +
            $"multiplier={Format(maximumMultiplier)} margin={Format(margin)}");
    }

    private void Restore(string reason)
    {
        if (!_overrideApplied ||
            _cameraController == null ||
            _minimumZoomField == null ||
            _maximumZoomField == null ||
            !_originalValuesCaptured)
        {
            return;
        }

        bool minimumRestored = TryWriteFloat(_minimumZoomField, _cameraController, _originalMinimumZoom);
        bool maximumRestored = TryWriteFloat(_maximumZoomField, _cameraController, _originalMaximumZoom);

        if (minimumRestored && maximumRestored)
        {
            _log.LogInfo(
                $"[BF-CAMERA] PROTOTYPE_RESTORED reason={Sanitize(reason)} " +
                $"minZoom={Format(_originalMinimumZoom)} maxZoom={Format(_originalMaximumZoom)}");
        }
        else
        {
            _log.LogWarning(
                $"[BF-CAMERA] Não foi possível restaurar todos os valores da câmera. reason={Sanitize(reason)}");
        }

        _overrideApplied = false;
        _lastLoggedPlayerCount = -1;
        _lastLoggedMinimumZoom = float.NaN;
        _lastLoggedMaximumZoom = float.NaN;
    }

    private void ClearBinding()
    {
        _cameraController = null;
        _minimumZoomField = null;
        _maximumZoomField = null;
        _originalMinimumZoom = 0.0f;
        _originalMaximumZoom = 0.0f;
        _originalValuesCaptured = false;
        _overrideApplied = false;
        _lastLoggedPlayerCount = -1;
        _lastLoggedMinimumZoom = float.NaN;
        _lastLoggedMaximumZoom = float.NaN;
    }

    private static int CountActivePlayers(Scene activeScene)
    {
        var playerObjectIds = new HashSet<int>();

        foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            try
            {
                if (behaviour == null ||
                    behaviour.gameObject.scene != activeScene ||
                    !behaviour.gameObject.activeInHierarchy ||
                    !IsPlayerRootName(behaviour.gameObject.name))
                {
                    continue;
                }

                playerObjectIds.Add(behaviour.gameObject.GetInstanceID());
            }
            catch
            {
                // Unity objects may be destroyed while the scene is being enumerated.
            }
        }

        return playerObjectIds.Count;
    }

    private static bool IsBaseScene(Scene scene)
    {
        return scene.IsValid() &&
            scene.isLoaded &&
            scene.name.StartsWith(BaseScenePrefix, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPlayerRootName(string name)
    {
        if (string.Equals(name, MainPlayerName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (!name.StartsWith(CoopPlayerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        string suffix = name.Substring(CoopPlayerPrefix.Length).Trim();
        return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
    }

    private static bool TryReadFloat(FieldInfo field, object instance, out float value)
    {
        try
        {
            object? rawValue = field.GetValue(instance);
            if (rawValue == null)
            {
                value = 0.0f;
                return false;
            }

            value = Convert.ToSingle(rawValue, CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            value = 0.0f;
            return false;
        }
    }

    private static bool TryWriteFloat(FieldInfo field, object instance, float value)
    {
        try
        {
            object convertedValue = Convert.ChangeType(value, field.FieldType, CultureInfo.InvariantCulture);
            field.SetValue(instance, convertedValue);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool Approximately(float first, float second)
    {
        return !float.IsNaN(first) && Mathf.Abs(first - second) < 0.001f;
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
