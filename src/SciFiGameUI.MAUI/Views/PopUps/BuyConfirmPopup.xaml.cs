using CommunityToolkit.Maui.Views;

namespace SciFiGameUI.MAUI.Views.PopUps;

public partial class BuyConfirmPopup : Popup
{
    public BuyConfirmPopup(string name, string description, string priceText)
    {
        InitializeComponent();
        ItemNameLabel.Text = name;
        ItemDescLabel.Text = description;
        PriceLabel.Text = priceText;
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }

    private async void Confirm_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}