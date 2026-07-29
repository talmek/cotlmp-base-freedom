using BepInEx.Configuration;

namespace COTLMP.BaseFreedom;

internal sealed class PluginConfig
{
    private PluginConfig(
        ConfigEntry<bool> diagnosticsEnabled,
        ConfigEntry<float> snapshotIntervalSeconds,
        ConfigEntry<int> maximumSnapshotsPerScene,
        ConfigEntry<bool> logTypeInventory,
        ConfigEntry<bool> cameraEnabled,
        ConfigEntry<float> minimumZoom,
        ConfigEntry<float> maximumZoom,
        ConfigEntry<float> zoomMargin)
    {
        DiagnosticsEnabled = diagnosticsEnabled;
        SnapshotIntervalSeconds = snapshotIntervalSeconds;
        MaximumSnapshotsPerScene = maximumSnapshotsPerScene;
        LogTypeInventory = logTypeInventory;
        CameraEnabled = cameraEnabled;
        MinimumZoom = minimumZoom;
        MaximumZoom = maximumZoom;
        ZoomMargin = zoomMargin;
    }

    internal ConfigEntry<bool> DiagnosticsEnabled { get; }
    internal ConfigEntry<float> SnapshotIntervalSeconds { get; }
    internal ConfigEntry<int> MaximumSnapshotsPerScene { get; }
    internal ConfigEntry<bool> LogTypeInventory { get; }
    internal ConfigEntry<bool> CameraEnabled { get; }
    internal ConfigEntry<float> MinimumZoom { get; }
    internal ConfigEntry<float> MaximumZoom { get; }
    internal ConfigEntry<float> ZoomMargin { get; }

    internal static PluginConfig Bind(ConfigFile config)
    {
        return new PluginConfig(
            config.Bind("Diagnostics", "Enabled", true, "Ativa logs de diagnóstico do plugin."),
            config.Bind("Diagnostics", "SnapshotIntervalSeconds", 5.0f, "Intervalo entre snapshots de cena, câmera e candidatos a jogador."),
            config.Bind("Diagnostics", "MaximumSnapshotsPerScene", 36, "Limite de snapshots automáticos por cena para evitar excesso de log."),
            config.Bind("Diagnostics", "LogTypeInventory", true, "Registra uma vez os tipos relacionados a câmera e jogadores encontrados nas assemblies do jogo e dos mods."),
            config.Bind("Base Camera", "Enabled", false, "Ativa a câmera dinâmica. Permanece desligada até a primeira implementação validada."),
            config.Bind("Base Camera", "MinimumZoom", 1.0f, "Zoom mínimo permitido."),
            config.Bind("Base Camera", "MaximumZoom", 2.4f, "Zoom máximo permitido."),
            config.Bind("Base Camera", "ZoomMargin", 3.0f, "Margem adicional ao calcular os limites dos jogadores."));
    }
}
