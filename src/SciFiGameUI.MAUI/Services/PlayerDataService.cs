using SciFiGameUI.MAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Services
{
    public class PlayerDataService : IPlayerDataService
    {
        private readonly PlayerModel _player = CreateSample();
        public PlayerModel GetCurrentPlayer() => _player;
        public bool ValidateLogin(string u, string p) =>
            !string.IsNullOrWhiteSpace(u) && !string.IsNullOrWhiteSpace(p);

        private static PlayerModel CreateSample() => new()
        {
            Username = "NOVA_7",
            CallSign = "Ghost Protocol",
            Faction = "Neon Syndicate",
            Level = 42,
            Experience = 82500,
            ExperienceToNextLevel = 100000,
            HealthPoints = 87,
            MaxHealthPoints = 100,
            EnergyPoints = 65,
            MaxEnergyPoints = 80,
            Gold = 127_450,
            SkillPoints = 5,
            MissionsCompleted = 247,
            DaysActive = 86,
            Rank = 318,
            Stats = new() { Strength = 55, Agility = 72, Intelligence = 89, Defense = 48, Stealth = 81, Hacking = 94 },
            Skills =
            [
                new(){ Name="Neural Hack",      Category=SkillCategory.Tech,    Tier=SkillTier.Elite,    Level=4,MaxLevel=5,IsUnlocked=true, IsActive=true, IconGlyph="\uFB06",Description="Breach enemy neural implants."},
            new(){ Name="Stealth Protocol", Category=SkillCategory.Passive,  Tier=SkillTier.Advanced, Level=3,MaxLevel=5,IsUnlocked=true, IsActive=true, IconGlyph="\uFC26",Description="Reduce detection radius."},
            new(){ Name="Plasma Slash",     Category=SkillCategory.Combat,   Tier=SkillTier.Advanced, Level=3,MaxLevel=5,IsUnlocked=true, IsActive=true, IconGlyph="\uF40C;",Description="AoE plasma melee strike."},
            new(){ Name="Nano Regen",       Category=SkillCategory.Support,  Tier=SkillTier.Advanced, Level=2,MaxLevel=5,IsUnlocked=true, IsActive=false,IconGlyph="\uFCA5",Description="Deploy health nano-bots."},
            new(){ Name="Overclock",        Category=SkillCategory.Tech,     Tier=SkillTier.Elite,    Level=2,MaxLevel=5,IsUnlocked=true, IsActive=true, IconGlyph="\uFFF5",Description="Boost all stats temporarily."},
            new(){ Name="Ghost Step",       Category=SkillCategory.Combat,   Tier=SkillTier.Legendary,Level=1,MaxLevel=3,IsUnlocked=true, IsActive=false,IconGlyph="\uF68A",Description="Blink behind target."},
            new(){ Name="EMP Burst",        Category=SkillCategory.Tech,     Tier=SkillTier.Basic,    Level=5,MaxLevel=5,IsUnlocked=true, IsActive=true, IconGlyph="\uFCBB",Description="Disable all electronics in range."},
            new(){ Name="Quantum Shield",   Category=SkillCategory.Support,  Tier=SkillTier.Elite,    Level=0,MaxLevel=5,IsUnlocked=false,IsActive=false,IconGlyph="\uFC57",Description="Quantum deflection barrier."},
            new(){ Name="Dark Matter",      Category=SkillCategory.Passive,  Tier=SkillTier.Legendary,Level=0,MaxLevel=3,IsUnlocked=false,IsActive=false,IconGlyph="\uFCA5",Description="Convert energy to dark matter."},
        ],
            Inventory =
            [
                new(){ Name="Phantom Blade MkIV",Type=ItemType.Weapon,  Rarity=ItemRarity.Legendary,Level=7,MaxLevel=10,BasePrice=45000,IsEquipped=true, IconGlyph="\uF40C",Stats=[new(){Name="DMG",Value="+340"},new(){Name="Crit",Value="+22%"}]},
            new(){ Name="Stealth Exo-Suit",   Type=ItemType.Armor,   Rarity=ItemRarity.Epic,     Level=5,MaxLevel=10,BasePrice=28000,IsEquipped=true, IconGlyph="\uF77A",Stats=[new(){Name="DEF",Value="+180"},new(){Name="Stealth",Value="+15"}]},
            new(){ Name="Neural Chip X9",     Type=ItemType.Implant, Rarity=ItemRarity.Rare,     Level=3,MaxLevel=5, BasePrice=12000,IsEquipped=true, IconGlyph="\uF228",Stats=[new(){Name="INT",Value="+25"}]},
            new(){ Name="Stim Pack",          Type=ItemType.Consumable,Rarity=ItemRarity.Uncommon,Level=1,MaxLevel=1, BasePrice=250,  Quantity=8,     IconGlyph="\uFCA5",Stats=[new(){Name="HP",Value="+40"}]},
            new(){ Name="EMP Grenade",        Type=ItemType.Consumable,Rarity=ItemRarity.Rare,   Level=1,MaxLevel=1, BasePrice=800,  Quantity=3,     IconGlyph="\uFCBB",Stats=[new(){Name="AOE",Value="8m"}]},
            new(){ Name="Holo Scope",         Type=ItemType.Module,  Rarity=ItemRarity.Rare,     Level=2,MaxLevel=5, BasePrice=6500,                 IconGlyph="\uF949",Stats=[new(){Name="ACC",Value="+35%"}]},
            new(){ Name="Reflex Booster",     Type=ItemType.Implant, Rarity=ItemRarity.Epic,     Level=4,MaxLevel=5, BasePrice=18000,                IconGlyph="\uFB06",Stats=[new(){Name="AGI",Value="+30"}]},
        ]
        };
    }
}
