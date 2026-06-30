using System.Collections.Generic;

namespace SciFiGameUI.MAUI.Models;

public sealed class ComputedItemStats
{
    public Dictionary<StatType, int> Values { get; set; } = new();
}
