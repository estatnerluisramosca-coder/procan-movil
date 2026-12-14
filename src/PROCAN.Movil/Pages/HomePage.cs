using PROCAN.Movil.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PROCAN.Movil.Pages;

public sealed class HomePage : ContentPage
{
    private readonly Label _products = Ui.Text("—", 25, Ui.Ink, true);
    private readonly Label _stock = Ui.Text("—", 25, Ui.Ink, true);
    private readonly Label _sales = Ui.Text("—", 25, Ui.Ink, true);
    private readonly Label _income = Ui.Text("—", 21, Ui.Ink, true);
    private readonly VerticalStackLayout _recent = new() { Spacing = 10 };

    public HomePage()
    {
        Title = "Inicio";
        BackgroundColor = Ui.Cream;
        var heroText = new VerticalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };
        heroText.Add(Ui.Text("PROCAN", 14, Ui.Sun, true));
        heroText.Add(Ui.Text("Tu puesto,\nbien organizado", 25, Colors.White, true));
        heroText.Add(Ui.Text($"{ProductsPage.DisplayBusinessType(App.BusinessType)}  ·  La Cancha", 14, Color.FromArgb("#F6DDB5")));
        var image = new Image { Source = "llama_procan.png", Aspect = Aspect.AspectFit, HeightRequest = 145, WidthRequest = 108, HorizontalOptions = LayoutOptions.End };
        var heroGrid = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = new GridLength(112) } }, ColumnSpacing = 5 };
        heroGrid.Add(heroText, 0, 0);
        heroGrid.Add(image, 1, 0);
        var hero = Ui.Card(heroGrid, Ui.Ink);
        hero.Stroke = Ui.Ink;
        hero.Padding = new Thickness(18, 14);

        var metrics = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Star } }, RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto } }, ColumnSpacing = 11, RowSpacing = 11 };
        metrics.Add(Metric("PRODUCTOS", _products, Ui.Terracotta), 0, 0);
        metrics.Add(Metric("PRODUCTOS CON STOCK", _stock, Ui.Turquoise), 1, 0);
        metrics.Add(Metric("VENTAS HOY", _sales, Ui.Berry), 0, 1);
        metrics.Add(Metric("INGRESO HOY", _income, Ui.Sun), 1, 1);

        var quick = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Star } }, ColumnSpacing = 11 };
        quick.Add(Ui.Button("＋  Producto", Ui.Turquoise, () => Shell.Current.GoToAsync("//productos")), 0, 0);
        quick.Add(Ui.Button("↗  Vender", Ui.Terracotta, () => Shell.Current.GoToAsync("//venta")), 1, 0);

        var content = new VerticalStackLayout { Padding = new Thickness(18, 14), Spacing = 17 };
        content.Add(Ui.Weave());
        content.Add(hero);
        content.Add(Ui.Section("Así va tu negocio"));
        content.Add(metrics);
        content.Add(quick);
        content.Add(Ui.Section("Últimos movimientos"));
        content.Add(Ui.Card(_recent));
        content.Add(Ui.Text("Con cariño desde Cochabamba  •  PROCAN", 13, Ui.Muted));
        Content = new ScrollView { Content = content };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var products = await App.Database.GetProductsAsync();
            var sales = await App.Database.GetSalesAsync();
            var today = sales.Where(x => x.SoldAt.Date == DateTime.Today).ToList();
            _products.Text = products.Count.ToString("N0");
            _stock.Text = products.Count(x => x.Stock > 0).ToString("N0");
            _sales.Text = today.Count.ToString("N0");
            _income.Text = Ui.Money(today.Sum(x => x.TotalCents));
            _recent.Clear();
            if (sales.Count == 0)
                _recent.Add(Ui.Text("Todavía no hay ventas. Cuando registres una, aparecerá aquí.", 16, Ui.Muted));
            else
                foreach (var sale in sales.Take(3))
                {
                    var details = new VerticalStackLayout
                    {
                        Spacing = 3,
                        Children =
                        {
                            Ui.Text(sale.ProductName, 16, Ui.Ink, true),
                            Ui.Text($"{BusinessRules.FormatQuantity(sale.Quantity)} {sale.Unit}  ·  {sale.SoldAt:HH:mm}", 14, Ui.Muted)
                        }
                    };
                    var row = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }, ColumnSpacing = 8 };
                    row.Add(details, 0, 0);
                    row.Add(Ui.Text(Ui.Money(sale.TotalCents), 16, Ui.Ink, true), 1, 0);
                    _recent.Add(row);
                }
        }
        catch (Exception ex)
        {
            await Ui.ShowError(this, $"No se pudo leer la base local. Detalle: {ex.GetBaseException().Message}");
        }
    }

    private static View Metric(string title, Label value, Color accent)
    {
        var stack = new VerticalStackLayout { Spacing = 6, Children = { Ui.Text(title, 12, Ui.Muted, true), value } };
        var border = Ui.Card(stack);
        border.Stroke = accent.WithAlpha(.38f);
        return border;
    }

}
