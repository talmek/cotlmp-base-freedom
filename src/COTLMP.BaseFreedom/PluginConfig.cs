using BepInEx.Configuration;

namespace COTLMP.BaseFreedom;

internal sealed class PluginConfig
{
    private PluginConfig(
        ConfigEntry<bool> diagnosticsEnabled,
        ConfigEntry<float> snapshotIntervalSeconds,
        ConfigEntry<int> maximumSnapshotsPerScene,
        ConfigEntry<bool> logTypeInventory,
        ConfigEntry<bool> logAllCamerasEverySnapshot,
        ConfigEntry<bool> logGenericPlayerCandidates,
        ConfigEntry<bool> logFocusedRuntimeState,
        ConfigEntry<bool> cameraEnabled,
        ConfigEntry<float> minimumZoom,
        ConfigEntry<float> maximumZoom,
        ConfigEntry<float> zoomMargin)
    {
        DiagnosticsEnabled = diagnosticsEnabled;
        SnapshotIntervalSeconds = snapshotIntervalSeconds;
        MaximumSnapshotsPerScene = maximumSnapshotsPerScene;
        LogTypeInventory = logTypeInventory;
        LogAllCamerasEverySnapshot = logAllCamerasEverySnapshot;
        LogGenericPlayerCandidates = logGenericPlayerCandidates;
        LogFocusedRuntimeState = logFocusedRuntimeState;
        CameraEnabled = cameraEnabled;
        MinimumZoom = minimumZoom;
        MaximumZoom = maximumZoom;
        ZoomMargin = zoomMargin;
    }

    internal ConfigEntry<bool> DiagnosticsEnabled { get; }
    internal ConfigEntry<float> SnapshotIntervalSeconds { get; }
    internal ConfigEntry<int> MaximumSnapshotsPerScene { get; }
    internal ConfigEntry<bool> LogTypeInventory { get; }
    internal ConfigEntry<bool> LogAllCamerasEverySnapshot { get; }
    internal ConfigEntry<bool> LogGenericPlayerCandidates { get; }
    internal ConfigEntry<bool> LogFocusedRuntimeState { get; }
    internal ConfigEntry<bool> CameraEnabled { get; }
    internal ConfigEntry<float> MinimumZoom { get; }
    internal ConfigEntry<float> MaximumZoom { get; }
    internal ConfigEntry<float> ZoomMargin { get; }

    internal static PluginConfig Bind(ConfigFile config)
    {
        return new PluginConfig(
            config.Bind("Diagnostics", "Enabled", true, "Ativa logs de diagnóstico do plugin."),
            config.Bind("Diagnostics", "SnapshotIntervalSeconds", 5.0f, "Intervalo entre snapshots de cena, câmera, jogadores e entradas."),
            config.Bind("Diagnostics", "MaximumSnapshotsPerScene", 36, "Limite de snapshots automáticos por cena para evitar excesso de log."),
            config.Bind("Diagnostics", "LogTypeInventoryOnStartup", false, "Registra o inventário amplo de tipos. Desligado por padrão após o primeiro levantamento."),
            config.Bind("Diagnostics", "LogAllCamerasEverySnapshot", false, "Registra todas as câmeras em todos os snapshots. Por padrão, o inventário completo ocorre apenas uma vez por cena."),
            config.Bind("Diagnostics", "LogGenericPlayerCandidates", false, "Registra a busca heurística ampla por objetos relacionados a jogadores. Pode gerar milhares de linhas."),
            config.Bind("Diagnostics", "LogFocusedRuntimeState", true, "Registra jogadores reais, câmera principal, slots COTLMP e atribuições Rewired."),
            config.Bind("Base Camera", "Enabled", false, "Ativa o protótipo de ampliação do limite de zoom somente na base e com pelo menos dois jogadores ativos."),
            config.Bind("Base Camera", "MinimumZoom", 1.0f, "Multiplicador aplicado ao MinZoom original da câmera. O valor 1 preserva o comportamento original."),
            config.Bind("Base Camera", "MaximumZoom", 2.4f, "Multiplicador aplicado ao MaxZoom original da câmera. O valor 2.4 transforma o limite observado de 13 em aproximadamente 31.2 antes da margem."),
            config.Bind("Base Camera", "ZoomMargin", 3.0f, "Margem absoluta somada ao MaxZoom calculado para evitar que jogadores fiquem encostados nas bordas."));
    }
}
