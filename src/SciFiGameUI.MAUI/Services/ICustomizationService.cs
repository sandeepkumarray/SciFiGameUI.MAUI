using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public interface ICustomizationService
{
    PlayerCustomization CreatePreview(PlayerCustomization source);
    void Apply(PlayerCustomization customization);
}
