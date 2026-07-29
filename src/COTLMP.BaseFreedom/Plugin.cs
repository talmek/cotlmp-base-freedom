using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace COTLMP.BaseFreedom;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.kauay.cotlmp.basefreedom";
    public const string PluginName = "COTLMP Base Freedom";
    public const string PluginVersion = "0.1.0";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginConfig Settings { get; private set; } = null!;

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        Settings = PluginConfig.Bind(Config);

        Log.LogInfo($"Carregando {PluginName} v{PluginVersion}.");

        RuntimeEnvironmentValidator.Validate(Log);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Plugin).Assembly);

        Log.LogInfo($"{PluginName} carregado com sucesso.");
    }

    private void OnDestroy()
    {
        try
        {
            _harmony?.UnpatchSelf();
            Log.LogInfo($"{PluginName} descarregado.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Falha ao remover patches: {exception}");
        }
    }
}
