using CommunityToolkit.Maui.Views;

namespace SciFiGameUI.MAUI.Views;

public partial class PopupContentView : Popup
{
	public PopupContentView()
	{
		InitializeComponent();
        Loaded += Popup_Loaded;
    }
    private void Popup_Loaded(object? sender, EventArgs e)
    {
        var display = DeviceDisplay.Current.MainDisplayInfo;
        var density = display.Density;

        var screenWidthDp = display.Width / density;
        var screenHeightDp = display.Height / density;

        PageHost.MaximumWidthRequest = Math.Min(screenWidthDp - 24, 900);
        PageHost.MaximumHeightRequest = Math.Min(screenHeightDp - 24, 730);

#if ANDROID
        PageHost.Margin = new Thickness(8);
#endif
    }

    public void AttachContent(ContentView contentView)
	{
        PageHost.Content = contentView;
	}

    private async void Close_Clicked(object sender, EventArgs e)
    {
		await CloseAsync();
    }
}