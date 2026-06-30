using CommunityToolkit;
using CommunityToolkit.Maui.Alerts;
using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class SkillsView : ContentView
{
	public SkillsView(SkillsViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
	}

    private async void Close_Clicked(object sender, EventArgs e)
    {
        //await CloseAsync();
    }
}