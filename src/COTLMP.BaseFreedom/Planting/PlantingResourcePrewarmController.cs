using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Planting;

internal sealed class PlantingResourcePrewarmController
{
    private const string ResourceTargetTypeName = "ResourceCustomTarget";
    private const string PrefabFieldName = "resourceCustomTargetPrefab";
    private const string ResourcePath = "Prefabs/Resources/ResourceCustomTarget";
    private const int PreparedPoolSize = 2;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private bool _started;

    internal PlantingResourcePrewarmController(ManualLogSource log, PluginConfig config)
    {
        _log = log;
        _config = config;
    }

    internal void Start()
    {
        if (_started || !_config.IndependentPlantingEnabled.Value)
        {
            return;
        }

        _started = true;

        Type? resourceTargetType = AccessTools.TypeByName(ResourceTargetTypeName);
        if (resourceTargetType == null)
        {
            _log.LogWarning(
                "[BF-PLANT-PREWARM] ResourceCustomTarget não encontrado. " +
                "A confirmação manterá o carregamento original sob demanda.");
            return;
        }

        FieldInfo? prefabField = resourceTargetType.GetField(PrefabFieldName, StaticFlags);
        MethodInfo? createPoolMethod = resourceTargetType
            .GetMethods(StaticFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "CreatePool", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1 &&
                method.GetParameters()[0].ParameterType == typeof(int));

        if (prefabField == null)
        {
            _log.LogWarning(
                "[BF-PLANT-PREWARM] Campo resourceCustomTargetPrefab não encontrado. " +
                "A confirmação manterá o carregamento original sob demanda.");
            return;
        }

        try
        {
            object? existingPrefab = prefabField.GetValue(null);
            bool loadedNow = !IsUnityObjectAlive(existingPrefab);

            if (loadedNow)
            {
                MethodInfo? loadMethod = typeof(Resources)
                    .GetMethods(BindingFlags.Static | BindingFlags.Public)
                    .FirstOrDefault(method =>
                    {
                        if (!string.Equals(method.Name, "Load", StringComparison.Ordinal) ||
                            method.IsGenericMethodDefinition)
                        {
                            return false;
                        }

                        ParameterInfo[] parameters = method.GetParameters();
                        return parameters.Length == 1 &&
                            parameters[0].ParameterType == typeof(string);
                    });

                if (loadMethod == null)
                {
                    _log.LogWarning(
                        "[BF-PLANT-PREWARM] Resources.Load(string) não encontrado. " +
                        "A confirmação manterá o carregamento original sob demanda.");
                    return;
                }

                long loadStartedAt = Stopwatch.GetTimestamp();
                object? loadedPrefab = loadMethod.Invoke(null, new object[] { ResourcePath });
                double loadDuration = GetElapsedMilliseconds(loadStartedAt);

                if (!IsUnityObjectAlive(loadedPrefab))
                {
                    _log.LogWarning(
                        $"[BF-PLANT-PREWARM] PREFAB_LOAD_FAILED path={ResourcePath} " +
                        $"durationMs={FormatMilliseconds(loadDuration)}");
                    return;
                }

                prefabField.SetValue(null, loadedPrefab);
                _log.LogInfo(
                    $"[BF-PLANT-PREWARM] PREFAB_READY path={ResourcePath} " +
                    $"durationMs={FormatMilliseconds(loadDuration)}");
            }
            else
            {
                _log.LogInfo("[BF-PLANT-PREWARM] PREFAB_ALREADY_READY");
            }

            if (!loadedNow || createPoolMethod == null)
            {
                if (createPoolMethod == null)
                {
                    _log.LogWarning(
                        "[BF-PLANT-PREWARM] ResourceCustomTarget.CreatePool(int) não encontrado. " +
                        "O prefab foi preparado, mas o pool continuará sob demanda.");
                }

                return;
            }

            try
            {
                long poolStartedAt = Stopwatch.GetTimestamp();
                createPoolMethod.Invoke(null, new object[] { PreparedPoolSize });
                double poolDuration = GetElapsedMilliseconds(poolStartedAt);

                _log.LogInfo(
                    $"[BF-PLANT-PREWARM] POOL_READY size={PreparedPoolSize.ToString(CultureInfo.InvariantCulture)} " +
                    $"durationMs={FormatMilliseconds(poolDuration)}");
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    $"[BF-PLANT-PREWARM] POOL_PREPARE_FAILED error={Sanitize(Unwrap(exception).Message)} " +
                    "fallback=prefab-only");
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-PREWARM] FAILED error={Sanitize(Unwrap(exception).Message)} " +
                "fallback=original-on-demand");
        }
    }

    private static bool IsUnityObjectAlive(object? instance)
    {
        return instance is UnityEngine.Object unityObject && unityObject != null;
    }

    private static double GetElapsedMilliseconds(long startedAt)
    {
        return (Stopwatch.GetTimestamp() - startedAt) * 1000.0 / Stopwatch.Frequency;
    }

    private static string FormatMilliseconds(double value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocationException
            ? invocationException.InnerException
            : exception;
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
