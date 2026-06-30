using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public sealed class CustomizationService : ICustomizationService
{
    private readonly IPlayerService _player;

    public CustomizationService(IPlayerService player) => _player = player;

    public PlayerCustomization CreatePreview(PlayerCustomization source) => source.DeepClone();

    public void Apply(PlayerCustomization customization) => _player.UpdateCustomization(customization);
}
