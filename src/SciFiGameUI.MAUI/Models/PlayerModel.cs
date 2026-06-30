using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{

    public class PlayerModel
    {
        public string Username { get; set; } = string.Empty;
        public string CallSign { get; set; } = string.Empty;
        public string Faction { get; set; } = string.Empty;
        public int Level { get; set; } = 1;
        public long Experience { get; set; }
        public long ExperienceToNextLevel { get; set; } = 1000;
        public int HealthPoints { get; set; } = 100;
        public int MaxHealthPoints { get; set; } = 100;
        public int EnergyPoints { get; set; } = 80;
        public int MaxEnergyPoints { get; set; } = 80;
        public long Gold { get; set; } = 5000;
        public int SkillPoints { get; set; } = 3;
        public int Rank { get; set; } = 1000;
        public int MissionsCompleted { get; set; }
        public int DaysActive { get; set; } = 1;
        public PlayerStats Stats { get; set; } = new();
        public List<SkillModel> Skills { get; set; } = new();
        public List<InventoryItem> Inventory { get; set; } = new();
    }

    public class PlayerStats
    {
        public int Strength { get; set; } = 42;
        public int Agility { get; set; } = 58;
        public int Intelligence { get; set; } = 71;
        public int Defense { get; set; } = 35;
        public int Stealth { get; set; } = 63;
        public int Hacking { get; set; } = 88;
    }
}
