using System;
using BepInEx;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Diagnostics;
using HarmonyLib;

namespace COTLMP.BaseFreedom;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.kauay.cotlmp.basefreedom";
    public const string PluginName = "COTLMP Base Freedom";
    public const string PluginVersion = "0.2.1";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginConfig Settings { get; private set; } = null!;

    private Harmony? _harmony;
    private RuntimeDiagnostics? _runtimeDiagnostics;

    private void Awake()
    {
        Log = Logger;
        Settings = PluginConfig.Bind(Config);

        Log.LogInfo($"Carregando {PluginName} v{PluginVersion}.");

        RuntimeEnvironmentValidator.Validate(Log);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Plugin).Assembly);

        if (Settings.DiagnosticsEnabled.Value)
        {
            _runtimeDiagnostics = new RuntimeDiagnostics(Log, Settings);
            _runtimeDiagnostics.Start();
        }

        Log.LogInfo($"{PluginName} carregado com sucesso.");
    }

    private void Update()
    {
        _runtimeDiagnostics?.Tick();
    }

    private void OnDestroy()
    {
        try
        {
            _runtimeDiagnostics?.Dispose();
            _runtimeDiagnostics = null;

            _harmony?.UnpatchSelf();
            Log.LogInfo($"{PluginName} descarregado.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Falha ao descarregar o plugin: {exception}");
        }
    }
}
