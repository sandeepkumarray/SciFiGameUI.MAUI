namespace SciFiGameUI.MAUI.Models;

public sealed class ItemModifier
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public StatType StatType { get; set; }
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
}
