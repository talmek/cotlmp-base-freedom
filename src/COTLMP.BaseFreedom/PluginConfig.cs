using BepInEx.Configuration;

namespace COTLMP.BaseFreedom;

internal sealed class PluginConfig
{
    private PluginConfig(
        ConfigEntry<bool> diagnosticsEnabled,
        ConfigEntry<bool> cameraEnabled,
        ConfigEntry<float> minimumZoom,
        ConfigEntry<float> maximumZoom,
        ConfigEntry<float> zoomMargin)
    {
        DiagnosticsEnabled = diagnosticsEnabled;
        CameraEnabled = cameraEnabled;
        MinimumZoom = minimumZoom;
        MaximumZoom = maximumZoom;
        ZoomMargin = zoomMargin;
    }

    internal ConfigEntry<bool> DiagnosticsEnabled { get; }
    internal ConfigEntry<bool> CameraEnabled { get; }
    internal ConfigEntry<float> MinimumZoom { get; }
    internal ConfigEntry<float> MaximumZoom { get; }
    internal ConfigEntry<float> ZoomMargin { get; }

    internal static PluginConfig Bind(ConfigFile config)
    {
        return new PluginConfig(
            config.Bind("Diagnostics", "Enabled", true, "Ativa logs de diagnóstico do plugin."),
            config.Bind("Base Camera", "Enabled", false, "Ativa a câmera dinâmica. Permanece desligada até a primeira implementação validada."),
            config.Bind("Base Camera", "MinimumZoom", 1.0f, "Zoom mínimo permitido."),
            config.Bind("Base Camera", "MaximumZoom", 2.4f, "Zoom máximo permitido."),
            config.Bind("Base Camera", "ZoomMargin", 3.0f, "Margem adicional ao calcular os limites dos jogadores."));
    }
}
