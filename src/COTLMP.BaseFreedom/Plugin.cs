using System;
using BepInEx;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Camera;
using COTLMP.BaseFreedom.Diagnostics;
using HarmonyLib;

namespace COTLMP.BaseFreedom;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.kauay.cotlmp.basefreedom";
    public const string PluginName = "COTLMP Base Freedom";
    public const string PluginVersion = "0.3.1";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginConfig Settings { get; private set; } = null!;

    private Harmony? _harmony;
    private RuntimeDiagnostics? _runtimeDiagnostics;
    private BaseCameraZoomController? _baseCameraZoomController;

    private void Awake()
    {
        Log = Logger;
        Settings = PluginConfig.Bind(Config);

        Log.LogInfo($"Carregando {PluginName} v{PluginVersion}.");

        RuntimeEnvironmentValidator.Validate(Log);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Plugin).Assembly);

        _baseCameraZoomController = new BaseCameraZoomController(Log, Settings);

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

    private void LateUpdate()
    {
        _baseCameraZoomController?.Tick();
    }

    private void OnDestroy()
    {
        try
        {
            _baseCameraZoomController?.Dispose();
            _baseCameraZoomController = null;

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
