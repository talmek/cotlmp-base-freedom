using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace COTLMP.BaseFreedom.Diagnostics;

internal sealed class InteractionRecorder : IDisposable
{
    private const string BaseScenePrefix = "Base Biome";
    private const int MaximumMemberValues = 24;
    private const int MaximumValueLength = 180;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly string[] RelevantMemberTerms =
    {
        "owner", "player", "input", "open", "active", "selected", "seed", "plant", "farm",
        "follower", "interaction", "dialog", "conversation", "menu", "camera", "target", "lock",
        "freeze", "state", "current", "close", "visible"
    };

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, string> _previousSnapshots = new();

    private float _nextCaptureAt;
    private bool _started;
    private bool _recordingBaseScene;

    internal InteractionRecorder(ManualLogSource log, PluginConfig config)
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
        _nextCaptureAt = Time.unscaledTime + 0.5f;

        _log.LogInfo(
            "[BF-INTERACT] Recorder iniciado. Apenas observa transições de objetos e estados; nenhum valor do jogo é modificado.");
    }

    internal void Tick()
    {
        if (!_started)
        {
            return;
        }

        if (!_config.InteractionRecorderEnabled.Value)
        {
            ResetTracking("disabled");
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextCaptureAt)
        {
            return;
        }

        float interval = Mathf.Max(0.10f, _config.InteractionRecorderIntervalSeconds.Value);
        _nextCaptureAt = now + interval;

        Scene activeScene = SceneManager.GetActiveScene();
        if (!IsBaseScene(activeScene))
        {
            ResetTracking("outside-base");
            return;
        }

        Capture(activeScene, now);
    }

    public void Dispose()
    {
        if (!_started)
        {
            return;
        }

        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        ResetTracking("dispose");
        _started = false;
        _log.LogInfo("[BF-INTERACT] Recorder encerrado.");
    }

    private void OnActiveSceneChanged(Scene previousScene, Scene nextScene)
    {
        ResetTracking("scene-changed");
        _nextCaptureAt = Time.unscaledTime + 0.5f;

        if (_config.InteractionRecorderEnabled.Value)
        {
            _log.LogInfo(
                $"[BF-INTERACT] SCENE_CHANGED from={Sanitize(previousScene.name)}:{previousScene.handle} " +
                $"to={Sanitize(nextScene.name)}:{nextScene.handle}");
        }
    }

    private void Capture(Scene activeScene, float now)
    {
        try
        {
            string[] keywords = ParseKeywords(_config.InteractionRecorderKeywords.Value);
            int maximumObjects = Math.Max(10, _config.InteractionRecorderMaximumObjects.Value);
            var currentSnapshots = new Dictionary<int, string>();
            int matchedObjects = 0;

            foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                try
                {
                    if (behaviour == null || behaviour.gameObject.scene != activeScene)
                    {
                        continue;
                    }

                    string path = GetHierarchyPath(behaviour.transform);
                    string typeName = behaviour.GetType().FullName ?? behaviour.GetType().Name;
                    string searchable = $"{typeName} {behaviour.gameObject.name} {path}";
                    if (!MatchesAny(searchable, keywords))
                    {
                        continue;
                    }

                    matchedObjects++;
                    if (currentSnapshots.Count >= maximumObjects)
                    {
                        continue;
                    }

                    int instanceId = behaviour.GetInstanceID();
                    currentSnapshots[instanceId] = BuildSnapshot(behaviour, typeName, path);
                }
                catch
                {
                    // Unity objects can be destroyed while Resources is being enumerated.
                }
            }

            int changes = 0;

            foreach (KeyValuePair<int, string> current in currentSnapshots.OrderBy(pair => pair.Key))
            {
                if (!_previousSnapshots.TryGetValue(current.Key, out string? previous))
                {
                    changes++;
                    _log.LogInfo($"[BF-INTERACT] OBJECT_ADDED id={current.Key} {current.Value}");
                }
                else if (!string.Equals(previous, current.Value, StringComparison.Ordinal))
                {
                    changes++;
                    _log.LogInfo($"[BF-INTERACT] OBJECT_CHANGED id={current.Key} {current.Value}");
                }
            }

            foreach (KeyValuePair<int, string> previous in _previousSnapshots.OrderBy(pair => pair.Key))
            {
                if (currentSnapshots.ContainsKey(previous.Key))
                {
                    continue;
                }

                changes++;
                _log.LogInfo($"[BF-INTERACT] OBJECT_REMOVED id={previous.Key} {previous.Value}");
            }

            _previousSnapshots.Clear();
            foreach (KeyValuePair<int, string> current in currentSnapshots)
            {
                _previousSnapshots[current.Key] = current.Value;
            }

            if (!_recordingBaseScene)
            {
                _recordingBaseScene = true;
                _log.LogInfo(
                    $"[BF-INTERACT] CAPTURE_STARTED scene={Sanitize(activeScene.name)} " +
                    $"keywords={Sanitize(string.Join(",", keywords))} interval={Format(_config.InteractionRecorderIntervalSeconds.Value)}");
            }

            if (changes > 0 || matchedObjects > maximumObjects)
            {
                _log.LogInfo(
                    $"[BF-INTERACT] CAPTURE time={Format(now)} scene={Sanitize(activeScene.name)} " +
                    $"matched={matchedObjects} tracked={currentSnapshots.Count} changes={changes} " +
                    $"truncated={matchedObjects > maximumObjects}");
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning($"[BF-INTERACT] Falha no ciclo de captura: {exception.Message}");
        }
    }

    private string BuildSnapshot(MonoBehaviour behaviour, string typeName, string path)
    {
        string memberValues = _config.InteractionRecorderLogMemberValues.Value
            ? ReadRelevantMembers(behaviour)
            : "<disabled>";

        return
            $"type={Sanitize(typeName)} object={Sanitize(behaviour.gameObject.name)} " +
            $"active={behaviour.gameObject.activeInHierarchy} enabled={behaviour.enabled} " +
            $"path={Sanitize(path)} members=[{memberValues}]";
    }

    private static string ReadRelevantMembers(object instance)
    {
        var values = new List<string>();
        Type type = instance.GetType();

        foreach (FieldInfo field in type.GetFields(InstanceFlags)
                     .Where(field => !field.IsStatic && MatchesRelevantMember(field.Name))
                     .OrderBy(field => field.Name, StringComparer.OrdinalIgnoreCase))
        {
            if (values.Count >= MaximumMemberValues)
            {
                break;
            }

            try
            {
                values.Add($"field:{field.Name}={FormatValue(field.GetValue(instance))}");
            }
            catch
            {
                values.Add($"field:{field.Name}=<unavailable>");
            }
        }

        foreach (PropertyInfo property in type.GetProperties(InstanceFlags)
                     .Where(property => MatchesRelevantMember(property.Name))
                     .OrderBy(property => property.Name, StringComparer.OrdinalIgnoreCase))
        {
            if (values.Count >= MaximumMemberValues)
            {
                break;
            }

            MethodInfo? getter = property.GetGetMethod(nonPublic: true);
            if (getter == null || getter.IsStatic || property.GetIndexParameters().Length != 0)
            {
                continue;
            }

            try
            {
                values.Add($"property:{property.Name}={FormatValue(property.GetValue(instance, null))}");
            }
            catch
            {
                values.Add($"property:{property.Name}=<unavailable>");
            }
        }

        return values.Count == 0 ? "<none>" : string.Join(";", values);
    }

    private static string FormatValue(object? value)
    {
        if (value == null)
        {
            return "<null>";
        }

        try
        {
            switch (value)
            {
                case string text:
                    return Limit(Sanitize(text));
                case bool boolean:
                    return boolean ? "true" : "false";
                case Enum enumeration:
                    return Sanitize(enumeration.ToString());
                case char character:
                    return Sanitize(character.ToString());
                case byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal:
                    return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "<number>";
                case Vector2 vector2:
                    return $"({Format(vector2.x)},{Format(vector2.y)})";
                case Vector3 vector3:
                    return $"({Format(vector3.x)},{Format(vector3.y)},{Format(vector3.z)})";
                case Quaternion quaternion:
                    return $"({Format(quaternion.x)},{Format(quaternion.y)},{Format(quaternion.z)},{Format(quaternion.w)})";
                case UnityEngine.Object unityObject:
                    return unityObject == null
                        ? "<destroyed-unity-object>"
                        : $"{Sanitize(unityObject.GetType().Name)}:{Sanitize(unityObject.name)}#{unityObject.GetInstanceID()}";
                case ICollection collection:
                    return $"{Sanitize(value.GetType().Name)}(count={collection.Count})";
                default:
                    return $"<{Sanitize(value.GetType().FullName ?? value.GetType().Name)}>";
            }
        }
        catch
        {
            return "<unavailable>";
        }
    }

    private void ResetTracking(string reason)
    {
        if (_previousSnapshots.Count == 0 && !_recordingBaseScene)
        {
            return;
        }

        if (_config.InteractionRecorderEnabled.Value)
        {
            _log.LogInfo(
                $"[BF-INTERACT] CAPTURE_STOPPED reason={Sanitize(reason)} tracked={_previousSnapshots.Count}");
        }

        _previousSnapshots.Clear();
        _recordingBaseScene = false;
    }

    private static string[] ParseKeywords(string? configuredKeywords)
    {
        string source = string.IsNullOrWhiteSpace(configuredKeywords)
            ? "seed,plant,farm,follower,interaction,dialog,conversation,menu,camera,zoom,bless,thought,mind"
            : configuredKeywords;

        return source
            .Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(keyword => keyword.Trim())
            .Where(keyword => keyword.Length > 1)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static bool MatchesAny(string value, IReadOnlyCollection<string> keywords)
    {
        return keywords.Any(keyword => value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static bool MatchesRelevantMember(string memberName)
    {
        return RelevantMemberTerms.Any(term =>
            memberName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static bool IsBaseScene(Scene scene)
    {
        return scene.IsValid() &&
               scene.isLoaded &&
               scene.name.StartsWith(BaseScenePrefix, StringComparison.OrdinalIgnoreCase);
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

    private static string Limit(string value)
    {
        return value.Length <= MaximumValueLength
            ? value
            : value.Substring(0, MaximumValueLength) + "...";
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
