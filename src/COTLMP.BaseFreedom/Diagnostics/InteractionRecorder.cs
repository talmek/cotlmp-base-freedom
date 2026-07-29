using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace COTLMP.BaseFreedom.Diagnostics;

internal sealed class InteractionRecorder : IDisposable
{
    private const string BaseScenePrefix = "Base Biome";
    private const int MaximumMemberValues = 12;
    private const int MaximumValueLength = 160;
    private const int MaximumObjectsInspectedPerTick = 32;
    private const int MaximumChangesLoggedPerTick = 20;
    private const float DiscoveryIntervalSeconds = 8.0f;
    private const float InitialDiscoveryDelaySeconds = 1.5f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly string[] RelevantMemberTerms =
    {
        "owner", "player", "input", "open", "active", "selected", "seed", "plant", "farm",
        "follower", "interaction", "dialog", "conversation", "menu", "camera", "target", "lock",
        "freeze", "state", "current", "close", "visible"
    };

    private static readonly string[] ExcludedNamespacePrefixes =
    {
        "UnityEngine.",
        "TMPro.",
        "Spine.",
        "DG.Tweening.",
        "Pathfinding.",
        "System."
    };

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, TrackedBehaviour> _tracked = new();
    private readonly List<int> _trackedOrder = new();
    private readonly Dictionary<Type, FieldInfo[]> _fieldCache = new();

    private float _nextCaptureAt;
    private float _nextDiscoveryAt;
    private int _scanCursor;
    private bool _started;
    private bool _recordingBaseScene;
    private bool _baselineEstablished;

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
        _nextCaptureAt = Time.unscaledTime + InitialDiscoveryDelaySeconds;
        _nextDiscoveryAt = Time.unscaledTime + InitialDiscoveryDelaySeconds;

        _log.LogInfo(
            "[BF-INTERACT] Recorder iniciado em modo incremental. Apenas observa estados; nenhum valor do jogo é modificado.");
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

        Scene activeScene = SceneManager.GetActiveScene();
        if (!IsBaseScene(activeScene))
        {
            ResetTracking("outside-base");
            return;
        }

        float now = Time.unscaledTime;

        if (!_recordingBaseScene)
        {
            _recordingBaseScene = true;
            _log.LogInfo(
                $"[BF-INTERACT] CAPTURE_STARTED scene={Sanitize(activeScene.name)} " +
                $"interval={Format(_config.InteractionRecorderIntervalSeconds.Value)} discoveryInterval={Format(DiscoveryIntervalSeconds)}");
        }

        if (now >= _nextDiscoveryAt)
        {
            DiscoverRelevantObjects(activeScene);
            _nextDiscoveryAt = now + DiscoveryIntervalSeconds;
        }

        if (now < _nextCaptureAt || !_baselineEstablished)
        {
            return;
        }

        float interval = Mathf.Max(0.25f, _config.InteractionRecorderIntervalSeconds.Value);
        _nextCaptureAt = now + interval;
        CaptureTrackedChanges(activeScene, now);
    }

    public void Dispose()
    {
        if (!_started)
        {
            return;
        }

        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        ResetTracking("dispose");
        _fieldCache.Clear();
        _started = false;
        _log.LogInfo("[BF-INTERACT] Recorder encerrado.");
    }

    private void OnActiveSceneChanged(Scene previousScene, Scene nextScene)
    {
        ResetTracking("scene-changed");
        _nextCaptureAt = Time.unscaledTime + InitialDiscoveryDelaySeconds;
        _nextDiscoveryAt = Time.unscaledTime + InitialDiscoveryDelaySeconds;

        if (_config.InteractionRecorderEnabled.Value)
        {
            _log.LogInfo(
                $"[BF-INTERACT] SCENE_CHANGED from={Sanitize(previousScene.name)}:{previousScene.handle} " +
                $"to={Sanitize(nextScene.name)}:{nextScene.handle}");
        }
    }

    private void DiscoverRelevantObjects(Scene activeScene)
    {
        try
        {
            string[] keywords = ParseKeywords(_config.InteractionRecorderKeywords.Value);
            int maximumObjects = Math.Max(10, _config.InteractionRecorderMaximumObjects.Value);
            int removed = RemoveDestroyedOrForeignObjects(activeScene);
            var candidates = new List<MonoBehaviour>();

            foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                try
                {
                    if (behaviour == null || behaviour.gameObject.scene != activeScene)
                    {
                        continue;
                    }

                    Type type = behaviour.GetType();
                    string typeName = type.FullName ?? type.Name;
                    if (!IsRelevantType(typeName, type.Name, keywords))
                    {
                        continue;
                    }

                    candidates.Add(behaviour);
                }
                catch
                {
                    // Unity objects may be destroyed while the resources array is enumerated.
                }
            }

            candidates.Sort(CompareCandidates);

            int added = 0;
            foreach (MonoBehaviour behaviour in candidates)
            {
                if (_tracked.Count >= maximumObjects)
                {
                    break;
                }

                int instanceId;
                try
                {
                    instanceId = behaviour.GetInstanceID();
                }
                catch
                {
                    continue;
                }

                if (_tracked.ContainsKey(instanceId))
                {
                    continue;
                }

                string typeName = behaviour.GetType().FullName ?? behaviour.GetType().Name;
                string path = GetHierarchyPath(behaviour.transform);
                string snapshot = BuildSnapshot(behaviour);
                _tracked[instanceId] = new TrackedBehaviour(behaviour, typeName, path, snapshot);
                _trackedOrder.Add(instanceId);
                added++;
            }

            if (!_baselineEstablished)
            {
                _baselineEstablished = true;
                _scanCursor = 0;
                _nextCaptureAt = Time.unscaledTime + Mathf.Max(0.25f, _config.InteractionRecorderIntervalSeconds.Value);

                _log.LogInfo(
                    $"[BF-INTERACT] BASELINE_READY scene={Sanitize(activeScene.name)} candidates={candidates.Count} " +
                    $"tracked={_tracked.Count} skipped={Math.Max(0, candidates.Count - _tracked.Count)} " +
                    $"memberValues={_config.InteractionRecorderLogMemberValues.Value}");
                return;
            }

            if (added > 0 || removed > 0 || candidates.Count > maximumObjects)
            {
                _log.LogInfo(
                    $"[BF-INTERACT] DISCOVERY scene={Sanitize(activeScene.name)} candidates={candidates.Count} " +
                    $"tracked={_tracked.Count} added={added} removed={removed} " +
                    $"truncated={candidates.Count > maximumObjects}");
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning($"[BF-INTERACT] Falha na descoberta incremental: {exception.Message}");
        }
    }

    private void CaptureTrackedChanges(Scene activeScene, float now)
    {
        if (_trackedOrder.Count == 0)
        {
            return;
        }

        int inspected = 0;
        int changed = 0;
        int suppressedChanges = 0;
        int attempts = 0;
        int maximumAttempts = _trackedOrder.Count;

        while (inspected < MaximumObjectsInspectedPerTick && attempts < maximumAttempts && _trackedOrder.Count > 0)
        {
            if (_scanCursor >= _trackedOrder.Count)
            {
                _scanCursor = 0;
            }

            int instanceId = _trackedOrder[_scanCursor];
            _scanCursor++;
            attempts++;

            if (!_tracked.TryGetValue(instanceId, out TrackedBehaviour? tracked))
            {
                continue;
            }

            MonoBehaviour behaviour = tracked.Behaviour;
            if (behaviour == null || behaviour.gameObject.scene != activeScene)
            {
                continue;
            }

            inspected++;

            string currentSnapshot;
            try
            {
                currentSnapshot = BuildSnapshot(behaviour);
            }
            catch
            {
                continue;
            }

            if (string.Equals(currentSnapshot, tracked.LastSnapshot, StringComparison.Ordinal))
            {
                continue;
            }

            tracked.LastSnapshot = currentSnapshot;
            changed++;

            if (changed <= MaximumChangesLoggedPerTick)
            {
                _log.LogInfo(
                    $"[BF-INTERACT] OBJECT_CHANGED id={instanceId} type={Sanitize(tracked.TypeName)} " +
                    $"object={Sanitize(behaviour.gameObject.name)} path={Sanitize(tracked.Path)} {currentSnapshot}");
            }
            else
            {
                suppressedChanges++;
            }
        }

        if (changed > 0)
        {
            _log.LogInfo(
                $"[BF-INTERACT] CAPTURE time={Format(now)} scene={Sanitize(activeScene.name)} " +
                $"tracked={_tracked.Count} inspected={inspected} changes={changed} suppressed={suppressedChanges}");
        }
    }

    private int RemoveDestroyedOrForeignObjects(Scene activeScene)
    {
        var idsToRemove = new List<int>();

        foreach (KeyValuePair<int, TrackedBehaviour> pair in _tracked)
        {
            MonoBehaviour behaviour = pair.Value.Behaviour;
            if (behaviour == null || behaviour.gameObject.scene != activeScene)
            {
                idsToRemove.Add(pair.Key);
            }
        }

        foreach (int instanceId in idsToRemove)
        {
            _tracked.Remove(instanceId);
            _trackedOrder.Remove(instanceId);
        }

        if (_scanCursor >= _trackedOrder.Count)
        {
            _scanCursor = 0;
        }

        return idsToRemove.Count;
    }

    private string BuildSnapshot(MonoBehaviour behaviour)
    {
        string memberValues = _config.InteractionRecorderLogMemberValues.Value
            ? ReadRelevantFields(behaviour)
            : "<disabled>";

        return
            $"active={behaviour.gameObject.activeInHierarchy} enabled={behaviour.enabled} " +
            $"members=[{memberValues}]";
    }

    private string ReadRelevantFields(object instance)
    {
        Type type = instance.GetType();
        if (!_fieldCache.TryGetValue(type, out FieldInfo[]? fields))
        {
            var relevantFields = new List<FieldInfo>();

            foreach (FieldInfo field in type.GetFields(InstanceFlags))
            {
                if (field.IsStatic || !MatchesRelevantMember(field.Name))
                {
                    continue;
                }

                relevantFields.Add(field);
                if (relevantFields.Count >= MaximumMemberValues)
                {
                    break;
                }
            }

            relevantFields.Sort((left, right) =>
                StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name));
            fields = relevantFields.ToArray();
            _fieldCache[type] = fields;
        }

        if (fields.Length == 0)
        {
            return "<none>";
        }

        var values = new List<string>(fields.Length);
        foreach (FieldInfo field in fields)
        {
            try
            {
                values.Add($"{field.Name}={FormatValue(field.GetValue(instance))}");
            }
            catch
            {
                values.Add($"{field.Name}=<unavailable>");
            }
        }

        return string.Join(";", values);
    }

    private static int CompareCandidates(MonoBehaviour left, MonoBehaviour right)
    {
        int priorityComparison = GetCandidatePriority(left).CompareTo(GetCandidatePriority(right));
        if (priorityComparison != 0)
        {
            return priorityComparison;
        }

        return left.GetInstanceID().CompareTo(right.GetInstanceID());
    }

    private static int GetCandidatePriority(MonoBehaviour behaviour)
    {
        string typeName = behaviour.GetType().Name;
        int priority;

        if (typeName.StartsWith("Interaction_", StringComparison.OrdinalIgnoreCase) ||
            typeName.IndexOf("Interaction", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            priority = 0;
        }
        else if (ContainsAny(typeName, "farm", "seed", "plant"))
        {
            priority = 10;
        }
        else if (ContainsAny(typeName, "follower", "bless", "thought", "mind"))
        {
            priority = 20;
        }
        else if (ContainsAny(typeName, "dialog", "conversation", "menu"))
        {
            priority = 30;
        }
        else if (ContainsAny(typeName, "camera", "zoom"))
        {
            priority = 40;
        }
        else
        {
            priority = 50;
        }

        return behaviour.gameObject.activeInHierarchy ? priority : priority + 5;
    }

    private static bool IsRelevantType(string fullTypeName, string simpleTypeName, IReadOnlyCollection<string> keywords)
    {
        foreach (string prefix in ExcludedNamespacePrefixes)
        {
            if (fullTypeName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (simpleTypeName.Equals("CameraFollowTarget", StringComparison.OrdinalIgnoreCase) ||
            simpleTypeName.Equals("SimpleSetCamera", StringComparison.OrdinalIgnoreCase) ||
            simpleTypeName.Equals("PlayerFarming", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        foreach (string keyword in keywords)
        {
            if (simpleTypeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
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
        if (_tracked.Count == 0 && !_recordingBaseScene && !_baselineEstablished)
        {
            return;
        }

        if (_config.InteractionRecorderEnabled.Value)
        {
            _log.LogInfo(
                $"[BF-INTERACT] CAPTURE_STOPPED reason={Sanitize(reason)} tracked={_tracked.Count}");
        }

        _tracked.Clear();
        _trackedOrder.Clear();
        _scanCursor = 0;
        _recordingBaseScene = false;
        _baselineEstablished = false;
    }

    private static string[] ParseKeywords(string? configuredKeywords)
    {
        string source = string.IsNullOrWhiteSpace(configuredKeywords)
            ? "seed,plant,farm,follower,interaction,dialog,conversation,menu,camera,zoom,bless,thought,mind"
            : configuredKeywords;

        string[] rawKeywords = source.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
        var uniqueKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string rawKeyword in rawKeywords)
        {
            string keyword = rawKeyword.Trim();
            if (keyword.Length > 1)
            {
                uniqueKeywords.Add(keyword);
            }
        }

        var result = new string[uniqueKeywords.Count];
        uniqueKeywords.CopyTo(result);
        return result;
    }

    private static bool ContainsAny(string value, params string[] terms)
    {
        foreach (string term in terms)
        {
            if (value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static bool MatchesRelevantMember(string memberName)
    {
        foreach (string term in RelevantMemberTerms)
        {
            if (memberName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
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

    private sealed class TrackedBehaviour
    {
        internal TrackedBehaviour(MonoBehaviour behaviour, string typeName, string path, string lastSnapshot)
        {
            Behaviour = behaviour;
            TypeName = typeName;
            Path = path;
            LastSnapshot = lastSnapshot;
        }

        internal MonoBehaviour Behaviour { get; }
        internal string TypeName { get; }
        internal string Path { get; }
        internal string LastSnapshot { get; set; }
    }
}
