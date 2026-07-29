using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Diagnostics;

internal sealed class TargetedMethodTracer : IDisposable
{
    private const int MaximumFields = 12;
    private const int MaximumArguments = 6;
    private const int MaximumValueLength = 140;

    private static readonly BindingFlags MethodFlags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly BindingFlags FieldFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly TraceSpec[] TraceSpecs =
    {
        new("FarmPlot", "OnInteract", 1, "planting"),
        new("FarmPlot", "OnBecomeCurrent", 1, "planting"),
        new("FarmPlot", "OnBecomeNotCurrent", 1, "planting"),
        new("FarmPlot", "PlantSeed", 0, "planting"),
        new("Interaction_SiloSeeder", "OnInteract", 1, "seed-selector"),
        new("Interaction_SiloSeeder", "OnSecondaryInteract", 1, "seed-selector"),
        new("Interaction_SiloSeeder", "OnBecomeCurrent", 1, "seed-selector"),
        new("Interaction_SiloSeeder", "OnBecomeNotCurrent", 1, "seed-selector"),
        new("PlayerFarming", "SetMainPlayer", 1, "ownership"),
        new("PlayerFarming", "SetStateForAllPlayers", 3, "ownership"),
        new("interaction_FollowerInteraction", "OnEnableInteraction", 0, "follower"),
        new("interaction_FollowerInteraction", "OnDisableInteraction", 0, "follower"),
        new("interaction_FollowerInteraction", "CacheAndSetFollower", 2, "follower"),
        new("interaction_FollowerInteraction", "BlessRoutine", 2, "follower"),
        new("interaction_FollowerInteraction", "OnConversationEnd", 2, "follower"),
        new("interaction_FollowerInteraction", "Close", null, "follower"),
        new("interaction_FollowerInteraction", "HideOtherFollowers", 0, "follower"),
        new("interaction_FollowerInteraction", "ShowOtherFollowers", 0, "follower"),
        new("CameraFollowTarget", "SetTargetCamera", 3, "camera"),
        new("CameraFollowTarget", "ResetTargetCamera", 1, "camera"),
        new("CameraFollowTarget", "AddTarget", 2, "camera"),
        new("CameraFollowTarget", "RemoveTarget", 1, "camera"),
        new("CameraFollowTarget", "ClearAllTargets", 0, "camera"),
        new("Lamb.UI.MMUIDialogWindow", "OnEnable", 0, "dialog-ui"),
        new("RadialControllerNonUI", "OnEnable", 0, "dialog-ui")
    };

    private static readonly string[] RelevantFieldTerms =
    {
        "player", "owner", "rewired", "interactor", "currentinteraction", "previousinteraction",
        "inventorymenu", "indicatorplayerfarming", "iscurrentinteraction", "activated", "follower",
        "wheel", "conversation", "dialog", "selected", "state", "target", "distance", "zoom",
        "inc_onversation", "in_conversation", "active", "open"
    };

    private static readonly Dictionary<Type, FieldInfo[]> FieldCache = new();
    private static readonly object Sync = new();
    private static ManualLogSource? ActiveLog;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly List<MethodBase> _patchedMethods = new();
    private bool _started;

    internal TargetedMethodTracer(Harmony harmony, ManualLogSource log)
    {
        _harmony = harmony;
        _log = log;
    }

    internal void Start()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        ActiveLog = _log;

        var prefix = new HarmonyMethod(typeof(TargetedMethodTracer), nameof(Prefix));
        var postfix = new HarmonyMethod(typeof(TargetedMethodTracer), nameof(Postfix));
        int missingTypes = 0;
        int missingMethods = 0;

        foreach (TraceSpec spec in TraceSpecs)
        {
            Type? type = AccessTools.TypeByName(spec.TypeName);
            if (type == null)
            {
                missingTypes++;
                _log.LogWarning($"[BF-METHOD] TYPE_MISSING type={spec.TypeName} method={spec.MethodName}");
                continue;
            }

            MethodInfo[] matches = type
                .GetMethods(MethodFlags)
                .Where(method =>
                    string.Equals(method.Name, spec.MethodName, StringComparison.Ordinal) &&
                    (!spec.ParameterCount.HasValue || method.GetParameters().Length == spec.ParameterCount.Value))
                .ToArray();

            if (matches.Length == 0)
            {
                missingMethods++;
                _log.LogWarning(
                    $"[BF-METHOD] METHOD_MISSING type={spec.TypeName} method={spec.MethodName} " +
                    $"parameters={(spec.ParameterCount.HasValue ? spec.ParameterCount.Value.ToString(CultureInfo.InvariantCulture) : "any")}");
                continue;
            }

            foreach (MethodInfo method in matches)
            {
                try
                {
                    _harmony.Patch(method, prefix, postfix);
                    _patchedMethods.Add(method);
                    _log.LogInfo(
                        $"[BF-METHOD] PATCHED category={spec.Category} type={spec.TypeName} " +
                        $"method={spec.MethodName} parameters={method.GetParameters().Length}");
                }
                catch (Exception exception)
                {
                    _log.LogWarning(
                        $"[BF-METHOD] PATCH_FAILED type={spec.TypeName} method={spec.MethodName} " +
                        $"error={Sanitize(exception.Message)}");
                }
            }
        }

        _log.LogInfo(
            $"[BF-METHOD] STARTED patched={_patchedMethods.Count} missingTypes={missingTypes} missingMethods={missingMethods}");
    }

    public void Dispose()
    {
        if (!_started)
        {
            return;
        }

        ActiveLog = null;
        FieldCache.Clear();
        _patchedMethods.Clear();
        _started = false;
        _log.LogInfo("[BF-METHOD] STOPPED");
    }

    private static void Prefix(
        MethodBase __originalMethod,
        object? __instance,
        object[]? __args,
        out TraceState __state)
    {
        float startedAt = Time.unscaledTime;
        string before = BuildContext(__instance);
        __state = new TraceState(startedAt, before);

        ManualLogSource? log = ActiveLog;
        if (log == null)
        {
            return;
        }

        log.LogInfo(
            $"[BF-METHOD] ENTER type={Sanitize(__originalMethod.DeclaringType?.FullName)} " +
            $"method={__originalMethod.Name} instance={FormatInstance(__instance)} " +
            $"args=[{FormatArguments(__args)}] state=[{before}]");
    }

    private static void Postfix(
        MethodBase __originalMethod,
        object? __instance,
        object[]? __args,
        TraceState __state)
    {
        ManualLogSource? log = ActiveLog;
        if (log == null)
        {
            return;
        }

        string after = BuildContext(__instance);
        float durationMs = Math.Max(0f, Time.unscaledTime - __state.StartedAt) * 1000f;

        log.LogInfo(
            $"[BF-METHOD] EXIT type={Sanitize(__originalMethod.DeclaringType?.FullName)} " +
            $"method={__originalMethod.Name} instance={FormatInstance(__instance)} " +
            $"durationMs={durationMs.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"stateBefore=[{__state.Before}] stateAfter=[{after}]");
    }

    private static string BuildContext(object? instance)
    {
        if (instance == null)
        {
            return "<static>";
        }

        Type type = instance.GetType();
        FieldInfo[] fields;

        lock (Sync)
        {
            if (!FieldCache.TryGetValue(type, out fields!))
            {
                fields = type
                    .GetFields(FieldFlags)
                    .Where(field => !field.IsStatic && IsRelevantField(field.Name))
                    .OrderBy(field => field.Name, StringComparer.OrdinalIgnoreCase)
                    .Take(MaximumFields)
                    .ToArray();
                FieldCache[type] = fields;
            }
        }

        if (fields.Length == 0)
        {
            return FormatInstance(instance);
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

    private static string FormatArguments(object[]? arguments)
    {
        if (arguments == null || arguments.Length == 0)
        {
            return "<none>";
        }

        int count = Math.Min(arguments.Length, MaximumArguments);
        var formatted = new string[count + (arguments.Length > count ? 1 : 0)];

        for (int index = 0; index < count; index++)
        {
            formatted[index] = $"{index}:{FormatValue(arguments[index])}";
        }

        if (arguments.Length > count)
        {
            formatted[count] = $"...+{arguments.Length - count}";
        }

        return string.Join(",", formatted);
    }

    private static string FormatInstance(object? instance)
    {
        if (instance == null)
        {
            return "<static>";
        }

        if (instance is UnityEngine.Object unityObject)
        {
            return unityObject == null
                ? "<destroyed-unity-object>"
                : $"{Sanitize(instance.GetType().FullName)}:{Sanitize(unityObject.name)}#{unityObject.GetInstanceID()}";
        }

        return $"<{Sanitize(instance.GetType().FullName)}>";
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
                    return $"({FormatNumber(vector2.x)},{FormatNumber(vector2.y)})";
                case Vector3 vector3:
                    return $"({FormatNumber(vector3.x)},{FormatNumber(vector3.y)},{FormatNumber(vector3.z)})";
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

    private static bool IsRelevantField(string fieldName)
    {
        string normalized = fieldName.Replace("_", string.Empty).ToLowerInvariant();
        foreach (string term in RelevantFieldTerms)
        {
            string normalizedTerm = term.Replace("_", string.Empty).ToLowerInvariant();
            if (normalized.Contains(normalizedTerm))
            {
                return true;
            }
        }

        return false;
    }

    private static string FormatNumber(float value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static string Limit(string value)
    {
        return value.Length <= MaximumValueLength
            ? value
            : value.Substring(0, MaximumValueLength) + "...";
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrEmpty(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private readonly struct TraceState
    {
        internal TraceState(float startedAt, string before)
        {
            StartedAt = startedAt;
            Before = before;
        }

        internal float StartedAt { get; }
        internal string Before { get; }
    }

    private sealed class TraceSpec
    {
        internal TraceSpec(string typeName, string methodName, int? parameterCount, string category)
        {
            TypeName = typeName;
            MethodName = methodName;
            ParameterCount = parameterCount;
            Category = category;
        }

        internal string TypeName { get; }
        internal string MethodName { get; }
        internal int? ParameterCount { get; }
        internal string Category { get; }
    }
}
