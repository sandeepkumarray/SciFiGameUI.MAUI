namespace SciFiGameUI.MAUI.Models;

public sealed class PlayerCustomization
{
    public string HelmetId { get; set; } = "helmet-default";
    public string ArmorId { get; set; } = "armor-default";
    public string VisorId { get; set; } = "visor-blue";
    public string AccentColorHex { get; set; } = "#00BFFF";
    public string HologramColorHex { get; set; } = "#7DF9FF";
    public string BadgeId { get; set; } = "badge-rookie";
    public string PoseId { get; set; } = "pose-idle";

    public PlayerCustomization DeepClone() => new()
    {
        HelmetId = HelmetId,
        ArmorId = ArmorId,
        VisorId = VisorId,
        AccentColorHex = AccentColorHex,
        HologramColorHex = HologramColorHex,
        BadgeId = BadgeId,
        PoseId = PoseId
    };
}
