using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace PROCAN.Movil.Pages;

public sealed class OnboardingPage : ContentPage
{
    private bool _saving;

    public OnboardingPage()
    {
        Title = "Tu puesto";
        BackgroundColor = Ui.Cream;
        Shell.SetNavBarIsVisible(this, false);

        var heroInfo = new VerticalStackLayout
        {
            Spacing = 8,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                Ui.Text("PROCAN  ·  LA CANCHA", 14, Ui.Sun, true),
                Ui.Text("Bienvenida,\ncaserita", 27, Colors.White, true),
                Ui.Text("Preparemos la aplicación para tu negocio.", 14, Color.FromArgb("#F6DDB5"))
            }
        };
        var logo = new Image { Source = "llama_procan.png", Aspect = Aspect.AspectFit, HeightRequest = 135, WidthRequest = 95 };
        var heroGrid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = new GridLength(100) } },
            ColumnSpacing = 8
        };
        heroGrid.Add(heroInfo, 0, 0);
        heroGrid.Add(logo, 1, 0);
        var hero = Ui.Card(heroGrid, Ui.Ink);
        hero.Stroke = Ui.Ink;
        hero.Padding = new Thickness(17, 13);

        var content = new VerticalStackLayout { Padding = new Thickness(18, 16), Spacing = 14 };
        content.Add(Ui.Weave(10));
        content.Add(hero);
        content.Add(Ui.Section("¿Qué vendes en tu puesto?"));
        content.Add(Ui.Text("Elige una opción. Así pondremos a mano las medidas que usas para vender.", 16, Ui.Muted));
        content.Add(BusinessOption("🥬", "Verduras", "Kilo · libra · arroba · cuartilla", "Verduras", Ui.Turquoise));
        content.Add(BusinessOption("🍎", "Frutas", "Kilo · libra · caja · canastilla", "Frutas", Ui.Terracotta));
        content.Add(BusinessOption("🧵", "Ropa y telas", "Unidad · par · cuarta · docena", "Ropa", Ui.Berry));
        content.Add(BusinessOption("🔌", "Electrodomésticos", "Unidad · par · juego · caja", "Electrodomésticos", Color.FromArgb("#B77C13")));
        content.Add(BusinessOption("🛍️", "Otro comercio", "Medidas que puedes personalizar", "Otro", Color.FromArgb("#354E9B")));
        content.Add(Ui.Text("Tu elección y tus productos se guardan en este teléfono.", 14, Ui.Muted));
        Content = new ScrollView { Content = content };
    }

    private View BusinessOption(string symbol, string title, string description, string type, Color accent)
    {
        var row = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(50) }, new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } },
            ColumnSpacing = 10,
            VerticalOptions = LayoutOptions.Center
        };
        row.Add(Ui.Text(symbol, 28, accent, true), 0, 0);
        row.Add(new VerticalStackLayout
        {
            Spacing = 3,
            VerticalOptions = LayoutOptions.Center,
            Children = { Ui.Text(title, 18, Ui.Ink, true), Ui.Text(description, 14, Ui.Muted) }
        }, 1, 0);
        row.Add(Ui.Text("›", 28, accent, true), 2, 0);
        var card = Ui.Card(row);
        card.Padding = new Thickness(14, 11);
        card.Stroke = accent.WithAlpha(.42f);
        card.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await ChooseAsync(type)) });
        return card;
    }

    private async Task ChooseAsync(string type)
    {
        if (_saving) return;
        _saving = true;
        try
        {
            await App.Database.SaveProfileAsync(type);
            App.BusinessType = type;
            Preferences.Set("procan.business_type", type);
            if (this.Window is { } window)
                window.Page = new AppShell();
        }
        catch (Exception ex)
        {
            await Ui.ShowError(this, ex.Message);
            _saving = false;
        }
    }
}
