using System;
using System.Collections.Generic;

namespace SciFiGameUI.MAUI.Models;

public sealed class ItemInstance
{
    public Guid InstanceId { get; set; } = Guid.NewGuid();
    public string DefinitionId { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int EnhancementRank { get; set; }
    public bool IsEquipped { get; set; }
    public int Quantity { get; set; } = 1;
    public List<RolledStat> BonusStats { get; set; } = new();
}
