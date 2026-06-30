using System;
using System.Collections.Generic;

namespace SciFiGameUI.MAUI.Models;

public sealed class SaveGameData
{
    public int SaveVersion { get; set; } = 1;
    public DateTimeOffset LastSavedUtc { get; set; } = DateTimeOffset.UtcNow;
    public PlayerProfile Player { get; set; } = new();
    public List<ItemInstance> Inventory { get; set; } = new();
    public List<string> UnlockedSkillIds { get; set; } = new();
    public Dictionary<string, int> SkillLevels { get; set; } = new();
}
