using CommunityToolkit.Maui.Views;
using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views.PopUps;

public partial class ProfilePopup : Popup
{
	public ProfilePopup(DashboardViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}