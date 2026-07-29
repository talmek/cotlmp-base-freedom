using System;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;

namespace COTLMP.BaseFreedom;

internal static class RuntimeEnvironmentValidator
{
    private static readonly string[] ExpectedAssemblies =
    {
        "Assembly-CSharp",
        "0Harmony",
        "BepInEx.Core",
        "BepInEx.Unity.Mono"
    };

    internal static void Validate(ManualLogSource log)
    {
        Assembly[] loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        foreach (string expectedAssembly in ExpectedAssemblies)
        {
            bool loaded = loadedAssemblies.Any(assembly =>
                string.Equals(
                    assembly.GetName().Name,
                    expectedAssembly,
                    StringComparison.OrdinalIgnoreCase));

            if (loaded)
            {
                log.LogDebug($"Dependência carregada: {expectedAssembly}.");
            }
            else
            {
                log.LogWarning($"Dependência ainda não detectada: {expectedAssembly}.");
            }
        }

        string[] cotlmpAssemblies = loadedAssemblies
            .Select(assembly => assembly.GetName().Name ?? string.Empty)
            .Where(name => name.Contains("COTLMP", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (cotlmpAssemblies.Length == 0)
        {
            log.LogWarning("Nenhuma assembly do COTLMP foi detectada. Verifique a instalação e a ordem de carregamento dos plugins.");
            return;
        }

        log.LogInfo($"Assemblies COTLMP detectadas: {string.Join(", ", cotlmpAssemblies)}.");
    }
}
