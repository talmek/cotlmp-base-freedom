using System;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;

namespace COTLMP.BaseFreedom;

internal static class RuntimeEnvironmentValidator
{
    internal static void Validate(ManualLogSource log)
    {
        Assembly[] loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        LogAssemblyState(log, loadedAssemblies, "Assembly-CSharp", required: true);
        LogAssemblyState(log, loadedAssemblies, "0Harmony", required: true);

        bool bepInEx5Loaded = IsLoaded(loadedAssemblies, "BepInEx");
        bool bepInEx6CoreLoaded = IsLoaded(loadedAssemblies, "BepInEx.Core");
        bool bepInEx6UnityLoaded = IsLoaded(loadedAssemblies, "BepInEx.Unity.Mono");

        if (bepInEx5Loaded)
        {
            log.LogInfo("BepInEx runtime detected: v5-compatible monolithic assembly.");
        }
        else if (bepInEx6CoreLoaded && bepInEx6UnityLoaded)
        {
            log.LogInfo("BepInEx runtime detected: v6-compatible split assemblies.");
        }
        else
        {
            log.LogWarning("BepInEx runtime layout could not be classified.");
        }

        string[] cotlmpAssemblies = loadedAssemblies
            .Select(assembly => assembly.GetName().Name ?? string.Empty)
            .Where(name => name.IndexOf("COTLMP", StringComparison.OrdinalIgnoreCase) >= 0)
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (cotlmpAssemblies.Length == 0)
        {
            log.LogWarning("No COTLMP assembly was detected. Check plugin installation and load order.");
            return;
        }

        log.LogInfo($"COTLMP assemblies detected: {string.Join(", ", cotlmpAssemblies)}.");
    }

    private static void LogAssemblyState(
        ManualLogSource log,
        Assembly[] loadedAssemblies,
        string assemblyName,
        bool required)
    {
        if (IsLoaded(loadedAssemblies, assemblyName))
        {
            log.LogDebug($"Loaded dependency: {assemblyName}.");
            return;
        }

        if (required)
        {
            log.LogWarning($"Required dependency was not detected yet: {assemblyName}.");
        }
        else
        {
            log.LogDebug($"Optional dependency was not detected: {assemblyName}.");
        }
    }

    private static bool IsLoaded(Assembly[] loadedAssemblies, string assemblyName)
    {
        return loadedAssemblies.Any(assembly =>
            string.Equals(
                assembly.GetName().Name,
                assemblyName,
                StringComparison.OrdinalIgnoreCase));
    }
}
