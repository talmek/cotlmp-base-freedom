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
    private const float PollIntervalSeconds = 0.05f;
    private const float MinimumRebindBackoffSeconds = 0.25f;
    private const float MaximumRebindBackoffSeconds = 4.0f;
    private const float VerticalSpreadWeight = 1.15f;
    private const float StatusLogIntervalSeconds = 2.0f;
    private const string BaseScenePrefix = "Base Biome";
    private const string CameraControllerTypeName = "CameraFollowTarget";
    private const string MainPlayerName = "PlayerPrefab(Clone)";
    private const string CoopPlayerPrefix = "COOP PLAYER";
    private const int MaximumCoopPlayerIndex = 4;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;

    private float _nextPollAt;
    private float _lastPollAt;
    private float _rebindBackoffSeconds;
    private float _nextStatusLogAt;
    private MonoBehaviour? _cameraController;
    private FieldInfo? _minimumZoomField;
    private FieldInfo? _maximumZoomField;
    private FieldInfo? _targetCameraField;
    private FieldInfo? _targetField;
    private FieldInfo? _disablePlayerLookField;
    private float _originalMinimumZoom;
    private float _originalMaximumZoom;
    private bool _originalValuesCaptured;
    private bool _overrideApplied;
    private int _lastLoggedPlayerCount = -1;
    private float _lastLoggedTargetZoom = float.NaN;
    private bool _warnedControllerMissing;
    private bool _warnedFieldsMissing;

    internal BaseCameraZoomController(ManualLogSource log, PluginConfig config)
    {
        _log = log;
        _config = config;
    }

    internal void Tick()
    {
        float now = Time.unscaledTime;
        if (now < _nextPollAt)
        {
            return;
        }

        float elapsedSeconds = _lastPollAt > 0.0f
            ? Mathf.Clamp(now - _lastPollAt, 0.001f, 0.25f)
            : PollIntervalSeconds;

        _lastPollAt = now;
        _nextPollAt = now + PollIntervalSeconds;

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

        List<Transform> activePlayers = CollectActivePlayers(activeScene);
        if (activePlayers.Count < 2)
        {
            Restore("fewer-than-two-players");
            return;
        }

        if (!EnsureCameraBinding(activeScene))
        {
            return;
        }

        if (IsSpecialCameraStateActive())
        {
            Restore("special-camera-state");
            return;
        }

        Apply(activePlayers, elapsedSeconds, now);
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
                            "A câmera dinâmica não será aplicada.");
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
                            "A câmera dinâmica não será aplicada.");
                    }

                    return false;
                }

                _cameraController = behaviour;
                _minimumZoomField = minimumZoomField;
                _maximumZoomField = maximumZoomField;
                _targetCameraField = controllerType.GetField("TargetCamera", InstanceFlags);
                _targetField = controllerType.GetField("target", InstanceFlags);
                _disablePlayerLookField = controllerType.GetField("DisablePlayerLook", InstanceFlags);
                _originalMinimumZoom = minimumZoom;
                _originalMaximumZoom = maximumZoom;
                _originalValuesCaptured = true;
                _rebindBackoffSeconds = 0.0f;
                _warnedControllerMissing = false;
                _warnedFieldsMissing = false;

                _log.LogInfo(
                    $"[BF-CAMERA] DYNAMIC_BOUND object={Sanitize(behaviour.gameObject.name)} " +
                    $"scene={Sanitize(activeScene.name)} originalMinZoom={Format(minimumZoom)} " +
                    $"originalMaxZoom={Format(maximumZoom)}");

                return true;
            }
            catch
            {
                // Unity objects may be destroyed while the scene is being enumerated.
            }
        }

        // Resources.FindObjectsOfTypeAll is a full object-graph scan. While the controller is bound
        // this method exits on the first comparison, but a scene without CameraFollowTarget used to
        // rescan every 0.05 s forever. Back off progressively instead; a scene change resets the
        // interval through ClearBinding.
        _rebindBackoffSeconds = _rebindBackoffSeconds <= 0.0f
            ? MinimumRebindBackoffSeconds
            : Mathf.Min(MaximumRebindBackoffSeconds, _rebindBackoffSeconds * 2.0f);
        _nextPollAt = Time.unscaledTime + _rebindBackoffSeconds;

        if (!_warnedControllerMissing)
        {
            _warnedControllerMissing = true;
            _log.LogWarning(
                $"[BF-CAMERA] CameraFollowTarget ativo não encontrado em {Sanitize(activeScene.name)}. " +
                $"Nova busca em até {MaximumRebindBackoffSeconds.ToString("0.#", CultureInfo.InvariantCulture)}s.");
        }

        return false;
    }

    private void Apply(IReadOnlyList<Transform> activePlayers, float elapsedSeconds, float now)
    {
        if (_cameraController == null ||
            _minimumZoomField == null ||
            _maximumZoomField == null ||
            !_originalValuesCaptured)
        {
            return;
        }

        CalculateSpread(activePlayers, out float spreadX, out float spreadY);
        float effectiveSpread = Mathf.Max(spreadX, spreadY * VerticalSpreadWeight);

        float deadZone = Mathf.Max(0.0f, _config.CameraSeparationDeadZone.Value);
        float zoomPerUnit = Mathf.Max(0.0f, _config.CameraZoomPerUnit.Value);
        float configuredMaximum = Mathf.Max(_originalMaximumZoom, _config.CameraMaximumDistance.Value);

        float desiredMaximumZoom = Mathf.Clamp(
            _originalMaximumZoom + (Mathf.Max(0.0f, effectiveSpread - deadZone) * zoomPerUnit),
            _originalMaximumZoom,
            configuredMaximum);

        if (!TryReadFloat(_maximumZoomField, _cameraController, out float currentMaximumZoom))
        {
            currentMaximumZoom = _originalMaximumZoom;
        }

        float speed = desiredMaximumZoom >= currentMaximumZoom
            ? Mathf.Max(0.1f, _config.CameraZoomOutSpeed.Value)
            : Mathf.Max(0.1f, _config.CameraZoomInSpeed.Value);

        float appliedMaximumZoom = Mathf.MoveTowards(
            currentMaximumZoom,
            desiredMaximumZoom,
            speed * elapsedSeconds);

        bool minimumWritten = TryWriteFloat(_minimumZoomField, _cameraController, _originalMinimumZoom);
        bool maximumWritten = TryWriteFloat(_maximumZoomField, _cameraController, appliedMaximumZoom);

        if (!minimumWritten || !maximumWritten)
        {
            _log.LogWarning(
                "[BF-CAMERA] Falha ao aplicar o limite dinâmico. Os valores originais serão restaurados quando possível.");
            return;
        }

        _overrideApplied = true;

        bool shouldLog = _lastLoggedPlayerCount != activePlayers.Count ||
            float.IsNaN(_lastLoggedTargetZoom) ||
            Mathf.Abs(_lastLoggedTargetZoom - desiredMaximumZoom) >= 1.0f ||
            now >= _nextStatusLogAt;

        if (!shouldLog)
        {
            return;
        }

        _lastLoggedPlayerCount = activePlayers.Count;
        _lastLoggedTargetZoom = desiredMaximumZoom;
        _nextStatusLogAt = now + StatusLogIntervalSeconds;

        _log.LogInfo(
            $"[BF-CAMERA] DYNAMIC_ZOOM players={activePlayers.Count} " +
            $"spreadX={Format(spreadX)} spreadY={Format(spreadY)} effectiveSpread={Format(effectiveSpread)} " +
            $"targetMaxZoom={Format(desiredMaximumZoom)} appliedMaxZoom={Format(appliedMaximumZoom)} " +
            $"cap={Format(configuredMaximum)} deadZone={Format(deadZone)} zoomPerUnit={Format(zoomPerUnit)}");
    }

    private bool IsSpecialCameraStateActive()
    {
        if (_cameraController == null)
        {
            return false;
        }

        if (TryReadBool(_disablePlayerLookField, _cameraController, out bool disablePlayerLook) && disablePlayerLook)
        {
            return true;
        }

        return HasNonNullValue(_targetCameraField, _cameraController) ||
            HasNonNullValue(_targetField, _cameraController);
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
                $"[BF-CAMERA] DYNAMIC_RESTORED reason={Sanitize(reason)} " +
                $"minZoom={Format(_originalMinimumZoom)} maxZoom={Format(_originalMaximumZoom)}");
        }
        else
        {
            _log.LogWarning(
                $"[BF-CAMERA] Não foi possível restaurar todos os valores da câmera. reason={Sanitize(reason)}");
        }

        _overrideApplied = false;
        _lastLoggedPlayerCount = -1;
        _lastLoggedTargetZoom = float.NaN;
        _nextStatusLogAt = 0.0f;
    }

    private void ClearBinding()
    {
        // A scene change is the one event that justifies searching again immediately.
        _rebindBackoffSeconds = 0.0f;
        _cameraController = null;
        _minimumZoomField = null;
        _maximumZoomField = null;
        _targetCameraField = null;
        _targetField = null;
        _disablePlayerLookField = null;
        _originalMinimumZoom = 0.0f;
        _originalMaximumZoom = 0.0f;
        _originalValuesCaptured = false;
        _overrideApplied = false;
        _lastLoggedPlayerCount = -1;
        _lastLoggedTargetZoom = float.NaN;
        _nextStatusLogAt = 0.0f;
    }

    private static List<Transform> CollectActivePlayers(Scene activeScene)
    {
        var players = new List<Transform>(MaximumCoopPlayerIndex + 1);

        AddPlayerIfActive(players, GameObject.Find(MainPlayerName), activeScene);

        for (int playerIndex = 1; playerIndex <= MaximumCoopPlayerIndex; playerIndex++)
        {
            AddPlayerIfActive(players, GameObject.Find($"{CoopPlayerPrefix}{playerIndex}"), activeScene);
        }

        return players;
    }

    private static void AddPlayerIfActive(List<Transform> players, GameObject? playerObject, Scene activeScene)
    {
        if (playerObject != null &&
            playerObject.activeInHierarchy &&
            playerObject.scene == activeScene)
        {
            players.Add(playerObject.transform);
        }
    }

    private static void CalculateSpread(IReadOnlyList<Transform> players, out float spreadX, out float spreadY)
    {
        Vector3 firstPosition = players[0].position;
        float minimumX = firstPosition.x;
        float maximumX = firstPosition.x;
        float minimumY = firstPosition.y;
        float maximumY = firstPosition.y;

        for (int index = 1; index < players.Count; index++)
        {
            Vector3 position = players[index].position;
            minimumX = Mathf.Min(minimumX, position.x);
            maximumX = Mathf.Max(maximumX, position.x);
            minimumY = Mathf.Min(minimumY, position.y);
            maximumY = Mathf.Max(maximumY, position.y);
        }

        spreadX = maximumX - minimumX;
        spreadY = maximumY - minimumY;
    }

    private static bool IsBaseScene(Scene scene)
    {
        return scene.IsValid() &&
            scene.isLoaded &&
            scene.name.StartsWith(BaseScenePrefix, StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasNonNullValue(FieldInfo? field, object instance)
    {
        if (field == null)
        {
            return false;
        }

        try
        {
            object? value = field.GetValue(instance);
            if (value is UnityEngine.Object unityObject)
            {
                return unityObject != null;
            }

            return value != null;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryReadBool(FieldInfo? field, object instance, out bool value)
    {
        if (field == null)
        {
            value = false;
            return false;
        }

        try
        {
            object? rawValue = field.GetValue(instance);
            if (rawValue is bool boolean)
            {
                value = boolean;
                return true;
            }
        }
        catch
        {
            // Ignored; a missing optional state must not break camera handling.
        }

        value = false;
        return false;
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
