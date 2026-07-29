using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;

namespace COTLMP.BaseFreedom.Diagnostics;

internal static class DiagnosticTypeCatalog
{
    private static readonly string[] RelevantTerms =
    {
        "camera",
        "player",
        "lamb",
        "goat",
        "coop",
        "co-op",
        "multiplayer",
        "split",
        "zoom"
    };

    internal static void LogInventory(ManualLogSource log)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies().OrderBy(GetAssemblyName, StringComparer.OrdinalIgnoreCase))
        {
            string assemblyName = GetAssemblyName(assembly);
            if (ShouldSkipAssembly(assemblyName))
            {
                continue;
            }

            string[] relevantTypes = GetTypesSafely(assembly, log)
                .Select(type => type.FullName ?? type.Name)
                .Where(MatchesRelevantTerm)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .Take(160)
                .ToArray();

            if (relevantTypes.Length == 0)
            {
                continue;
            }

            log.LogInfo($"[BF-DIAG] TYPE_INVENTORY assembly={Sanitize(assemblyName)} count={relevantTypes.Length} types={string.Join(";", relevantTypes.Select(Sanitize))}");
        }
    }

    private static IEnumerable<Type> GetTypesSafely(Assembly assembly, ManualLogSource log)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            log.LogDebug($"[BF-DIAG] Partial type inventory for {GetAssemblyName(assembly)}: {exception.Message}");
            return exception.Types.Where(type => type != null).Cast<Type>();
        }
        catch (Exception exception)
        {
            log.LogDebug($"[BF-DIAG] Type inventory skipped for {GetAssemblyName(assembly)}: {exception.Message}");
            return Array.Empty<Type>();
        }
    }

    private static bool MatchesRelevantTerm(string value)
    {
        return RelevantTerms.Any(term => value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static bool ShouldSkipAssembly(string assemblyName)
    {
        string[] prefixes =
        {
            "System",
            "Microsoft",
            "mscorlib",
            "netstandard",
            "UnityEngine",
            "Unity.",
            "Mono.",
            "BepInEx",
            "0Harmony",
            "HarmonyX",
            "Sirenix",
            "Newtonsoft"
        };

        return prefixes.Any(prefix => assemblyName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    private static string GetAssemblyName(Assembly assembly)
    {
        return assembly.GetName().Name ?? "<unknown>";
    }

    private static string Sanitize(string value)
    {
        return value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
