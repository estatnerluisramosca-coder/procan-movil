using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace PROCAN.Movil;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo("es-BO");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }
        catch (CultureNotFoundException)
        {
            // Keep the device culture if the runtime does not include this locale.
        }

        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        return builder.Build();
    }
}
