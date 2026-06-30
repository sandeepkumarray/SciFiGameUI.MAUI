namespace SciFiGameUI.MAUI.Models;

public sealed class PlayerProfile
{
    public string Username { get; set; } = "Operator";
    public string CallSign { get; set; } = "NOVA-01";
    public string Faction { get; set; } = "Neon Syndicate";
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
    public int ExperienceToNextLevel { get; set; } = 100;
    public int AvailableSkillPoints { get; set; } = 5;
    public CurrencyWallet Wallet { get; set; } = new();
    public PlayerCustomization Customization { get; set; } = new();
}
