namespace SciFiGameUI.MAUI.Views;

public partial class SkillContextOverlay : Grid
{
    public SkillContextOverlay()
    {
        InitializeComponent();
    }

    // Called by SkillsView when IsVisible changes to true
    public async Task SlideIn()
    {
        SheetCard.TranslationY = 300;
        await SheetCard.TranslateTo(0, 0, 320, Easing.CubicOut);
    }

    public async Task SlideOut()
    {
        await SheetCard.TranslateTo(0, 300, 220, Easing.CubicIn);
    }
}