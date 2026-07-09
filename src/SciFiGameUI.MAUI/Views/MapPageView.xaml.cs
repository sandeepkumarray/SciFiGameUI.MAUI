namespace SciFiGameUI.MAUI.Views;

public partial class MapPageView : ContentView
{
    private double _startTranslationX;
    private double _startTranslationY;

    // Image dimensions
    private const double ImageWidth = 1920;
    private const double ImageHeight = 1080;

    public MapPageView()
    {
        InitializeComponent();
    }

    private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _startTranslationX = BgImage.TranslationX;
                _startTranslationY = BgImage.TranslationY;
                break;

            case GestureStatus.Running:
                double newX = _startTranslationX + e.TotalX;
                double newY = _startTranslationY + e.TotalY;

                // Clamp so the image never reveals empty space
                double screenW = RootGrid.Width;
                double screenH = RootGrid.Height;

                double minX = -(ImageWidth - screenW);
                double minY = -(ImageHeight - screenH);

                BgImage.TranslationX = Math.Clamp(newX, minX, 0);
                BgImage.TranslationY = Math.Clamp(newY, minY, 0);
                break;

            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                // Optionally snap or animate to nearest anchor
                break;
        }
    }
}