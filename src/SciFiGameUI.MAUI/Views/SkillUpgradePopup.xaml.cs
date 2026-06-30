using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class SkillUpgradePopup : CommunityToolkit.Maui.Views.Popup
{
	public SkillUpgradePopup(SkillsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}