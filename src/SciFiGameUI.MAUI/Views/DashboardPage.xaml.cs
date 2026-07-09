using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class DashboardPage : ContentView
{
	public DashboardPage(DashboardViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    private void ShowHomePage(object sender, EventArgs e)
    {

    }
}