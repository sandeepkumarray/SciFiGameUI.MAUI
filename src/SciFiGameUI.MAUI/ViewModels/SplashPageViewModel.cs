using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SciFiGameUI.MAUI.ViewModels
{
    public partial class SplashPageViewModel(IConfiguration configuration, IServiceProvider services) : ViewModelBase
    {
        [ObservableProperty] private int _progress;
        [ObservableProperty] private string _statusText = "LOADING APPLICATION V " + configuration.GetValue<string>("version");

        private static readonly string[] Messages =
        [
            "INITIALIZING SYSTEMS...",
            "LOADING NEURAL PROTOCOLS...",
            "LOADING LOGIN SCREEN...",
        ];

        public async Task StartLoadingAsync()
        {
            for (int i = 0; i <= 45; i += 2)
            {
                await Task.Delay(70);
                Progress = i;
                StatusText = Messages[Math.Min(i / 14, Messages.Length - 1)];
            }
            await Task.Delay(400);
            await Application.Current.Dispatcher.DispatchAsync(async () =>
            {
                var shell = services.GetRequiredService<AppShell>();

                var window = Application.Current?.Windows.FirstOrDefault();
                if (window is not null)
                    window.Page = shell;

                await Shell.Current.GoToAsync("//loginpage");
            });
        }
    }
}
