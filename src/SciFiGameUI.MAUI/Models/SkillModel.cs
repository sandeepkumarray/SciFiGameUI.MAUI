using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{
    public enum SkillCategory { Combat, Tech, Support, Passive }
    public enum SkillTier { Basic, Advanced, Elite, Legendary }

    public partial class SkillModel : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SkillCategory Category { get; set; }
        public SkillTier Tier { get; set; }
        [ObservableProperty]
        private int _Level;
        [ObservableProperty]
        private int _MaxLevel = 5;
        [ObservableProperty]
        private int _SkillPointCost = 1;
        [ObservableProperty]
        private bool _IsUnlocked;
        [ObservableProperty]
        private bool _IsActive;
        public string IconGlyph { get; set; } = "★";
    }
}
