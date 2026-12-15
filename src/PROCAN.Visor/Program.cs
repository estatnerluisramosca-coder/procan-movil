using System.Globalization;
using System;
using System.Windows.Forms;

namespace PROCAN.Visor
{

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-BO");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("es-BO");
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}

}
