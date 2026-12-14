using PROCAN.Movil.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace PROCAN.Movil;

public partial class App : Application
{
    public static LocalDatabase Database { get; private set; } = null!;
    public static string BusinessType { get; set; } = "";

    public App(LocalDatabase database)
    {
        InitializeComponent();
        Database = database;
        MainPage = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#F7F1E7"),
            Content = new ActivityIndicator
            {
                IsRunning = true,
                Color = Color.FromArgb("#087F83"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };
        _ = InitializeRootPageAsync();
    }

    private static async Task InitializeRootPageAsync()
    {
        try
        {
            var profile = await Database.GetProfileAsync();
            BusinessType = profile?.BusinessType ?? "";
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Current!.MainPage = string.IsNullOrEmpty(BusinessType)
                    ? new NavigationPage(new Pages.OnboardingPage())
                    : new AppShell();
            });
        }
        catch
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Current!.MainPage = new ContentPage
                {
                    BackgroundColor = Color.FromArgb("#F7F1E7"),
                    Content = new VerticalStackLayout
                    {
                        Padding = 26,
                        Spacing = 15,
                        VerticalOptions = LayoutOptions.Center,
                        Children =
                        {
                            new Label { Text = "No pudimos abrir los datos de PROCAN.", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#24211F") },
                            new Label { Text = "Cierra la aplicación y vuelve a intentarlo.", FontSize = 16, TextColor = Color.FromArgb("#6F6961") }
                        }
                    }
                };
            });
        }
    }
}
