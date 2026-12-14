using PROCAN.Movil.Services;
using Microsoft.Maui;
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
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(CreateLoadingPage());
        _ = InitializeRootPageAsync(window);
        return window;
    }

    private static ContentPage CreateLoadingPage() => new()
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

    private static async Task InitializeRootPageAsync(Window window)
    {
        try
        {
            var profile = await Database.GetProfileAsync();
            BusinessType = profile?.BusinessType ?? "";
            Page rootPage = string.IsNullOrEmpty(BusinessType)
                ? new NavigationPage(new Pages.OnboardingPage())
                : new AppShell();

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                window.Page = rootPage;
            });
        }
        catch (Exception exception)
        {
            var detail = exception.GetBaseException().Message;
            if (string.IsNullOrWhiteSpace(detail))
                detail = exception.GetBaseException().GetType().Name;

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                window.Page = CreateStartupErrorPage(detail);
            });
        }
    }

    private static ContentPage CreateStartupErrorPage(string detail) => new()
    {
        BackgroundColor = Color.FromArgb("#F7F1E7"),
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 26,
                Spacing = 15,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label { Text = "No pudimos iniciar PROCAN.", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#24211F") },
                    new Label { Text = "Envía una captura de este mensaje para que podamos corregirlo.", FontSize = 16, TextColor = Color.FromArgb("#6F6961") },
                    new Label { Text = $"Detalle: {detail}", FontSize = 14, TextColor = Color.FromArgb("#6F6961") }
                }
            }
        }
    };
}
