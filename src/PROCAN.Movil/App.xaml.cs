using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using PROCAN.Movil.Services;

namespace PROCAN.Movil;

public partial class App : Application
{
    private static LocalDatabase? _database;

    public static LocalDatabase Database => _database ??= new LocalDatabase();
    public static string BusinessType { get; set; } = "";

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        BusinessType = Preferences.Get("procan.business_type", "");
        Page firstPage = string.IsNullOrWhiteSpace(BusinessType)
            ? new NavigationPage(new Pages.OnboardingPage())
            : new AppShell();

        return new Window(firstPage);
    }
}
