using BepInEx.Logging;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerRoutineScopeConfigurator
{
    private static bool _configured;

    internal static void Configure(ManualLogSource log)
    {
        if (_configured)
        {
            return;
        }

        _configured = FollowerLocalScopePolicy.ConfigureLegacyControllerSets(log);
    }
}
