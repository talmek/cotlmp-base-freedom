using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerRoutineScopeConfigurator
{
    private static bool _configured;

    internal static void Configure(Harmony harmony, ManualLogSource log)
    {
        if (_configured)
        {
            return;
        }

        bool commandScopeConfigured =
            FollowerLocalScopePolicy.ConfigureLegacyControllerSets(log);
        MethodBase? tutorialScopePatch =
            FollowerTutorialEligibilityPatch.Install(harmony, log);

        _configured = commandScopeConfigured && tutorialScopePatch != null;
    }
}
