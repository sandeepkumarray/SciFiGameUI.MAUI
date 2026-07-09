using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace SciFiGameUI.MAUI;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, 
    LaunchMode = LaunchMode.SingleTop, 
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode 
    | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density ,
    ScreenOrientation = ScreenOrientation.Landscape)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Call this to initialize MAUI platform
        Platform.Init(this, savedInstanceState);

        // Hide the status bar and navigation bar for full screen
        MakeFullScreen();
    }

    private void MakeFullScreen()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
        {
            // For Android 11 (API 30) and above
            if (Window != null)
            {
                Window.SetDecorFitsSystemWindows(false);
                IWindowInsetsController controller = Window.InsetsController;
                if (controller != null)
                {
                    controller.Hide(WindowInsets.Type.StatusBars() | WindowInsets.Type.NavigationBars());
                    controller.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
                }
            }
        }
        else
        {
            // For older Android versions (API 29 and below)
            Android.Views.View decorView = Window.DecorView;
            var uiOptions = (int)decorView.SystemUiVisibility;

            uiOptions |= (int)SystemUiFlags.LowProfile;
            uiOptions |= (int)SystemUiFlags.Fullscreen;
            uiOptions |= (int)SystemUiFlags.HideNavigation;
            uiOptions |= (int)SystemUiFlags.Immersive;
            uiOptions |= (int)SystemUiFlags.ImmersiveSticky;

            decorView.SystemUiVisibility = (StatusBarVisibility)uiOptions;
        }
    }
}
