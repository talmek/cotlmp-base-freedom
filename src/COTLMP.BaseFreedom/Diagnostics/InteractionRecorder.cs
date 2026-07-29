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
    private const int MaximumMemberValues = 16;
    private const int MaximumValueLength = 160;
    private const int MaximumObjectsInspectedPerTick = 32;
    private const int MaximumChangesLoggedPerTick = 20;
    private const float DiscoveryIntervalSeconds = 3.0f;
    private const float InitialDiscoveryDelaySeconds = 1.5f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly string[] RelevantMemberTerms =
    {
        "owner", "player", "coop", "input", "open", "active", "selected", "seed", "plant",
        "farm", "crop", "plot", "follower", "interaction", "dialog", "conversation", "menu",
        "camera", "target", "lock", "freeze", "state", "current", "close", "visible", "choice",
        "index", "item", "mode"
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

    private static readonly string[] FarmingTerms =
    {
        "seed", "plant", "farm", "crop", "fertili", "watering", "waterplot", "soil", "plot"
    };

    private static readonly string[] FollowerTerms =
    {
        "follower", "bless", "thought", "mind", "loyal", "inspire", "intimidate", "confess"
    };

    private static readonly string[] ConversationTerms =
    {
        "dialog", "dialogue", "conversation", "speech", "choice", "radial", "menu",
        "followercommand", "commandmenu"
    };

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, TrackedBehaviour> _tracked = new();
    private readonly List<int> _trackedOrder = new();
    private readonly Dictionary<Type, FieldInfo[]> _fieldCache = new();
    private readonly HashSet<string> _reportedTypes = new(StringComparer.OrdinalIgnoreCase);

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
            "[BF-INTERACT] Recorder focal iniciado. Somente plantio, seguidores, diálogos e câmera são acompanhados; nenhum valor do jogo é modificado.");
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
            RefreshFocusedTargets(activeScene);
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
        _log.LogInfo("[BF-INTERACT] Recorder focal encerrado.");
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

    private void RefreshFocusedTargets(Scene activeScene)
    {
        try
        {
            string[] extraKeywords = ParseKeywords(_config.InteractionRecorderKeywords.Value);
            int maximumObjects = Math.Max(10, _config.InteractionRecorderMaximumObjects.Value);
            var candidates = new List<Candidate>();

            foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                try
                {
                    if (behaviour == null || behaviour.gameObject.scene != activeScene)
                    {
                        continue;
                    }

                    Type type = behaviour.GetType();
                    string fullTypeName = type.FullName ?? type.Name;
                    if (!TryGetCategory(fullTypeName, type.Name, extraKeywords, out TargetCategory category))
                    {
                        continue;
                    }

                    candidates.Add(new Candidate(
                        behaviour,
                        behaviour.GetInstanceID(),
                        fullTypeName,
                        category,
                        GetCandidatePriority(behaviour, type.Name, category)));
                }
                catch
                {
                    // Unity objects may be destroyed while the resources array is enumerated.
                }
            }

            candidates.Sort(CompareCandidates);
            List<Candidate> selected = SelectBalancedCandidates(candidates, maximumObjects);
            var selectedIds = new HashSet<int>();
            var selectedOrder = new List<int>(selected.Count);
            var categoryCounts = new Dictionary<TargetCategory, int>();

            foreach (Candidate candidate in selected)
            {
                selectedIds.Add(candidate.InstanceId);
                selectedOrder.Add(candidate.InstanceId);

                if (!categoryCounts.TryGetValue(candidate.Category, out int count))
                {
                    count = 0;
                }

                categoryCounts[candidate.Category] = count + 1;
            }

            int evicted = EvictUnselectedTargets(selectedIds);
            int added = 0;

            foreach (Candidate candidate in selected)
            {
                if (_tracked.ContainsKey(candidate.InstanceId))
                {
                    continue;
                }

                string path = GetHierarchyPath(candidate.Behaviour.transform);
                string snapshot = BuildSnapshot(candidate.Behaviour);
                _tracked[candidate.InstanceId] = new TrackedBehaviour(
                    candidate.Behaviour,
                    candidate.TypeName,
                    path,
                    candidate.Category,
                    snapshot);
                added++;

                string reportKey = $"{candidate.Category}:{candidate.TypeName}";
                if (_reportedTypes.Add(reportKey))
                {
                    _log.LogInfo(
                        $"[BF-INTERACT] TARGET_TYPE category={candidate.Category} type={Sanitize(candidate.TypeName)}");
                }
            }

            _trackedOrder.Clear();
            foreach (int instanceId in selectedOrder)
            {
                if (_tracked.ContainsKey(instanceId))
                {
                    _trackedOrder.Add(instanceId);
                }
            }

            if (_scanCursor >= _trackedOrder.Count)
            {
                _scanCursor = 0;
            }

            if (!_baselineEstablished)
            {
                _baselineEstablished = true;
                _scanCursor = 0;
                _nextCaptureAt = Time.unscaledTime + Mathf.Max(0.25f, _config.InteractionRecorderIntervalSeconds.Value);
            }

            _log.LogInfo(
                $"[BF-INTERACT] TARGET_SET scene={Sanitize(activeScene.name)} candidates={candidates.Count} " +
                $"tracked={_tracked.Count} added={added} evicted={evicted} truncated={candidates.Count > maximumObjects} " +
                $"categories={FormatCategoryCounts(categoryCounts)}");
        }
        catch (Exception exception)
        {
            _log.LogWarning($"[BF-INTERACT] Falha na renovação dos alvos focais: {exception.Message}");
        }
    }

    private static List<Candidate> SelectBalancedCandidates(List<Candidate> candidates, int maximumObjects)
    {
        var selected = new List<Candidate>(Math.Min(maximumObjects, candidates.Count));
        var selectedIds = new HashSet<int>();

        AddCategoryCandidates(candidates, selected, selectedIds, TargetCategory.Farming, CalculateQuota(maximumObjects, 30), maximumObjects);
        AddCategoryCandidates(candidates, selected, selectedIds, TargetCategory.Follower, CalculateQuota(maximumObjects, 30), maximumObjects);
        AddCategoryCandidates(candidates, selected, selectedIds, TargetCategory.Conversation, CalculateQuota(maximumObjects, 25), maximumObjects);
        AddCategoryCandidates(candidates, selected, selectedIds, TargetCategory.Camera, CalculateQuota(maximumObjects, 10), maximumObjects);
        AddCategoryCandidates(candidates, selected, selectedIds, TargetCategory.Extra, CalculateQuota(maximumObjects, 5), maximumObjects);

        foreach (Candidate candidate in candidates)
        {
            if (selected.Count >= maximumObjects)
            {
                break;
            }

            if (selectedIds.Add(candidate.InstanceId))
            {
                selected.Add(candidate);
            }
        }

        selected.Sort(CompareCandidates);
        return selected;
    }

    private static void AddCategoryCandidates(
        IReadOnlyCollection<Candidate> candidates,
        ICollection<Candidate> selected,
        ISet<int> selectedIds,
        TargetCategory category,
        int quota,
        int maximumObjects)
    {
        int added = 0;

        foreach (Candidate candidate in candidates)
        {
            if (selected.Count >= maximumObjects || added >= quota)
            {
                break;
            }

            if (candidate.Category != category || !selectedIds.Add(candidate.InstanceId))
            {
                continue;
            }

            selected.Add(candidate);
            added++;
        }
    }

    private static int CalculateQuota(int maximumObjects, int percentage)
    {
        return Math.Max(1, maximumObjects * percentage / 100);
    }

    private int EvictUnselectedTargets(HashSet<int> selectedIds)
    {
        var idsToRemove = new List<int>();

        foreach (KeyValuePair<int, TrackedBehaviour> pair in _tracked)
        {
            if (pair.Value.Behaviour == null || !selectedIds.Contains(pair.Key))
            {
                idsToRemove.Add(pair.Key);
            }
        }

        foreach (int instanceId in idsToRemove)
        {
            _tracked.Remove(instanceId);
        }

        return idsToRemove.Count;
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
                    $"[BF-INTERACT] OBJECT_CHANGED id={instanceId} category={tracked.Category} " +
                    $"type={Sanitize(tracked.TypeName)} object={Sanitize(behaviour.gameObject.name)} " +
                    $"path={Sanitize(tracked.Path)} {currentSnapshot}");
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
                if (!field.IsStatic && MatchesRelevantMember(field.Name))
                {
                    relevantFields.Add(field);
                }
            }

            relevantFields.Sort((left, right) =>
                StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name));

            if (relevantFields.Count > MaximumMemberValues)
            {
                relevantFields.RemoveRange(MaximumMemberValues, relevantFields.Count - MaximumMemberValues);
            }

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

    private static bool TryGetCategory(
        string fullTypeName,
        string simpleTypeName,
        IReadOnlyCollection<string> extraKeywords,
        out TargetCategory category)
    {
        foreach (string prefix in ExcludedNamespacePrefixes)
        {
            if (fullTypeName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                category = TargetCategory.Extra;
                return false;
            }
        }

        if (simpleTypeName.Equals("PlayerFarming", StringComparison.OrdinalIgnoreCase) ||
            ContainsAny(simpleTypeName, FarmingTerms))
        {
            category = TargetCategory.Farming;
            return true;
        }

        if (ContainsAny(simpleTypeName, FollowerTerms))
        {
            category = TargetCategory.Follower;
            return true;
        }

        if (ContainsAny(simpleTypeName, ConversationTerms))
        {
            category = TargetCategory.Conversation;
            return true;
        }

        if (simpleTypeName.Equals("CameraFollowTarget", StringComparison.OrdinalIgnoreCase) ||
            simpleTypeName.Equals("SimpleSetCamera", StringComparison.OrdinalIgnoreCase))
        {
            category = TargetCategory.Camera;
            return true;
        }

        foreach (string keyword in extraKeywords)
        {
            if (keyword.Equals("interaction", StringComparison.OrdinalIgnoreCase) ||
                keyword.Equals("camera", StringComparison.OrdinalIgnoreCase) ||
                keyword.Equals("menu", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (simpleTypeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                category = TargetCategory.Extra;
                return true;
            }
        }

        category = TargetCategory.Extra;
        return false;
    }

    private static int GetCandidatePriority(MonoBehaviour behaviour, string simpleTypeName, TargetCategory category)
    {
        int priority;

        switch (category)
        {
            case TargetCategory.Farming:
                priority = simpleTypeName.Equals("PlayerFarming", StringComparison.OrdinalIgnoreCase) ? 0 : 10;
                break;
            case TargetCategory.Follower:
                priority = 30;
                break;
            case TargetCategory.Conversation:
                priority = 50;
                break;
            case TargetCategory.Camera:
                priority = 70;
                break;
            default:
                priority = 100;
                break;
        }

        if (behaviour.gameObject.activeInHierarchy)
        {
            priority -= 8;
        }

        if (behaviour.enabled)
        {
            priority -= 1;
        }

        return priority;
    }

    private static int CompareCandidates(Candidate left, Candidate right)
    {
        int priorityComparison = left.Priority.CompareTo(right.Priority);
        if (priorityComparison != 0)
        {
            return priorityComparison;
        }

        int typeComparison = StringComparer.OrdinalIgnoreCase.Compare(left.TypeName, right.TypeName);
        if (typeComparison != 0)
        {
            return typeComparison;
        }

        return left.InstanceId.CompareTo(right.InstanceId);
    }

    private static string FormatCategoryCounts(Dictionary<TargetCategory, int> counts)
    {
        var parts = new List<string>();
        foreach (TargetCategory category in Enum.GetValues(typeof(TargetCategory)))
        {
            counts.TryGetValue(category, out int count);
            parts.Add($"{category}:{count}");
        }

        return string.Join(",", parts);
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
        _reportedTypes.Clear();
        _scanCursor = 0;
        _recordingBaseScene = false;
        _baselineEstablished = false;
    }

    private static string[] ParseKeywords(string? configuredKeywords)
    {
        string source = string.IsNullOrWhiteSpace(configuredKeywords)
            ? "seed,plant,farm,crop,follower,dialog,conversation,bless,thought,mind"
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

    private static bool ContainsAny(string value, IReadOnlyCollection<string> terms)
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

    private enum TargetCategory
    {
        Farming,
        Follower,
        Conversation,
        Camera,
        Extra
    }

    private sealed class Candidate
    {
        internal Candidate(
            MonoBehaviour behaviour,
            int instanceId,
            string typeName,
            TargetCategory category,
            int priority)
        {
            Behaviour = behaviour;
            InstanceId = instanceId;
            TypeName = typeName;
            Category = category;
            Priority = priority;
        }

        internal MonoBehaviour Behaviour { get; }
        internal int InstanceId { get; }
        internal string TypeName { get; }
        internal TargetCategory Category { get; }
        internal int Priority { get; }
    }

    private sealed class TrackedBehaviour
    {
        internal TrackedBehaviour(
            MonoBehaviour behaviour,
            string typeName,
            string path,
            TargetCategory category,
            string lastSnapshot)
        {
            Behaviour = behaviour;
            TypeName = typeName;
            Path = path;
            Category = category;
            LastSnapshot = lastSnapshot;
        }

        internal MonoBehaviour Behaviour { get; }
        internal string TypeName { get; }
        internal string Path { get; }
        internal TargetCategory Category { get; }
        internal string LastSnapshot { get; set; }
    }
}
