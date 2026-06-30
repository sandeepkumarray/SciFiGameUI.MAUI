using CommunityToolkit.Maui.Views;

namespace SciFiGameUI.MAUI.Views;

public partial class PopupContentView : Popup
{
	public PopupContentView()
	{
		InitializeComponent();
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