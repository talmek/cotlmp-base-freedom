using System;
using System.Collections.Generic;
using System.IO;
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

        string[] cotlmpAssemblies = DetectCotlmpAssemblies(loadedAssemblies);

        if (cotlmpAssemblies.Length == 0)
        {
            log.LogWarning(
                "No external COTLMP assembly was detected. " +
                "Check plugin installation and load order.");
            return;
        }

        log.LogInfo($"External COTLMP assemblies detected: {string.Join(", ", cotlmpAssemblies)}.");
    }

    private static string[] DetectCotlmpAssemblies(IEnumerable<Assembly> loadedAssemblies)
    {
        Assembly ownAssembly = typeof(Plugin).Assembly;

        return loadedAssemblies
            .Where(assembly => !ReferenceEquals(assembly, ownAssembly))
            .Select(CreateAssemblyDescriptor)
            .Where(descriptor =>
                IsCotlmpIdentifier(descriptor.AssemblyName) ||
                IsCotlmpIdentifier(descriptor.FileName))
            .Select(descriptor => descriptor.DisplayName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static AssemblyDescriptor CreateAssemblyDescriptor(Assembly assembly)
    {
        string assemblyName = assembly.GetName().Name ?? "<unnamed>";
        string fileName = TryGetAssemblyFileName(assembly);

        string displayName = string.IsNullOrWhiteSpace(fileName) ||
                             string.Equals(fileName, assemblyName, StringComparison.OrdinalIgnoreCase)
            ? assemblyName
            : $"{fileName} [assembly: {assemblyName}]";

        return new AssemblyDescriptor(assemblyName, fileName, displayName);
    }

    private static string TryGetAssemblyFileName(Assembly assembly)
    {
        try
        {
            string location = assembly.Location;
            return string.IsNullOrWhiteSpace(location)
                ? string.Empty
                : Path.GetFileNameWithoutExtension(location) ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static bool IsCotlmpIdentifier(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return value.IndexOf("COTLMP", StringComparison.OrdinalIgnoreCase) >= 0 ||
               value.IndexOf("COTL Multiplayer", StringComparison.OrdinalIgnoreCase) >= 0 ||
               value.IndexOf("Multiplayer Expansion", StringComparison.OrdinalIgnoreCase) >= 0 ||
               value.IndexOf("Enemy Spawn Scaling", StringComparison.OrdinalIgnoreCase) >= 0 ||
               value.IndexOf("Room Size Scaling", StringComparison.OrdinalIgnoreCase) >= 0 ||
               value.IndexOf("Tarot Addon", StringComparison.OrdinalIgnoreCase) >= 0;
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

    private static bool IsLoaded(IEnumerable<Assembly> loadedAssemblies, string assemblyName)
    {
        return loadedAssemblies.Any(assembly =>
            string.Equals(
                assembly.GetName().Name,
                assemblyName,
                StringComparison.OrdinalIgnoreCase));
    }

    private sealed class AssemblyDescriptor
    {
        internal AssemblyDescriptor(string assemblyName, string fileName, string displayName)
        {
            AssemblyName = assemblyName;
            FileName = fileName;
            DisplayName = displayName;
        }

        internal string AssemblyName { get; }
        internal string FileName { get; }
        internal string DisplayName { get; }
    }
}
