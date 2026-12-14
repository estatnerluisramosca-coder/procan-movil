namespace PROCAN.Movil.Pages;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

internal static class Ui
{
    public static readonly Color Ink = Color.FromArgb("#24211F");
    public static readonly Color Cream = Color.FromArgb("#F7F1E7");
    public static readonly Color Paper = Color.FromArgb("#FFFCF6");
    public static readonly Color Terracotta = Color.FromArgb("#B95035");
    public static readonly Color Turquoise = Color.FromArgb("#087F83");
    public static readonly Color Sun = Color.FromArgb("#F2B544");
    public static readonly Color Berry = Color.FromArgb("#BE3F74");
    public static readonly Color Muted = Color.FromArgb("#6F6961");

    public static Label Text(string value, double size = 16, Color? color = null, bool bold = false) => new()
    {
        Text = value,
        FontSize = size,
        TextColor = color ?? Ink,
        FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        VerticalTextAlignment = TextAlignment.Center
    };

    public static Border Card(View content, Color? background = null) => new()
    {
        Content = content,
        BackgroundColor = background ?? Paper,
        Stroke = Color.FromArgb("#E8DED0"),
        StrokeThickness = 1,
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 22 },
        Padding = 18
    };

    public static Button Button(string title, Color color, Action tapped, Color? foreground = null) => new()
    {
        Text = title,
        BackgroundColor = color,
        TextColor = foreground ?? Colors.White,
        FontSize = 18,
        FontAttributes = FontAttributes.Bold,
        CornerRadius = 17,
        HeightRequest = 58,
        Padding = new Thickness(18, 10),
        Command = new Command(tapped)
    };

    public static Grid Weave(double height = 9)
    {
        var row = new Grid { HeightRequest = height, ColumnSpacing = 0, RowSpacing = 0 };
        row.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
        var colors = new[] { Terracotta, Sun, Turquoise, Berry, Color.FromArgb("#354E9B"), Color.FromArgb("#75A84B") };
        for (var i = 0; i < 24; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            row.Add(new BoxView { Color = colors[i % colors.Length] }, i, 0);
        }
        return row;
    }

    public static string Money(long cents) => $"Bs {cents / 100m:N2}";
    public static Label Section(string title) => Text(title, 22, Ink, true);
    public static Task ShowError(Page page, string message) => page.DisplayAlert("Revisa este dato", message, "Entendido");
}
