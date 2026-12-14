using System.Globalization;
using PROCAN.Movil.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PROCAN.Movil.Pages;

public sealed class ProductsPage : ContentPage
{
    private readonly VerticalStackLayout _list = new() { Spacing = 12 };
    private readonly SearchBar _search = new() { Placeholder = "Buscar por nombre", FontSize = 17, HeightRequest = 54, BackgroundColor = Ui.Paper };
    private readonly string _businessType = App.BusinessType;
    private List<Product> _all = new();

    public ProductsPage()
    {
        Title = "Productos";
        BackgroundColor = Ui.Cream;
        _search.TextChanged += (_, _) => Render();
        var add = Ui.Button("＋  Agregar producto", Ui.Turquoise, async () => await AddProduct());
        var content = new VerticalStackLayout { Padding = new Thickness(18, 14), Spacing = 15 };
        content.Add(Ui.Weave());
        content.Add(Ui.Section("Tu inventario"));
        content.Add(Ui.Text($"Comercio: {DisplayBusinessType(_businessType)}", 15, Ui.Muted));
        content.Add(_search);
        content.Add(add);
        content.Add(_list);
        Content = new ScrollView { Content = content };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _all = await App.Database.GetProductsAsync();
            Render();
        }
        catch (Exception ex) { await Ui.ShowError(this, ex.Message); }
    }

    private async Task AddProduct() => await OpenProductForm(null);
    private async Task EditProduct(Product product) => await OpenProductForm(product);

    private async Task OpenProductForm(Product? product)
    {
        var page = new ProductFormPage(product, _businessType, async changed =>
        {
            await App.Database.SaveProductAsync(changed, _businessType);
            _all = await App.Database.GetProductsAsync();
            Render();
        });
        await Navigation.PushModalAsync(new NavigationPage(page)
        {
            BarBackgroundColor = Ui.Ink,
            BarTextColor = Colors.White
        });
    }

    private void Render()
    {
        _list.Clear();
        var query = _search.Text?.Trim() ?? string.Empty;
        var matches = _all.Where(p => p.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (matches.Count == 0)
        {
            _list.Add(Ui.Card(new VerticalStackLayout
            {
                Spacing = 8,
                Children = { Ui.Text(_all.Count == 0 ? "Tu inventario empieza aquí" : "No encontramos ese producto", 20, Ui.Ink, true), Ui.Text(_all.Count == 0 ? "Agrega tu primer producto con el botón de arriba." : "Prueba con otro nombre.", 16, Ui.Muted) }
            }));
            return;
        }

        foreach (var product in matches)
        {
            var info = new VerticalStackLayout { Spacing = 5 };
            info.Add(Ui.Text(product.Name, 19, Ui.Ink, true));
            if (BusinessRules.SetsSaleDetailsAtSale(_businessType))
                info.Add(Ui.Text($"Existencias: {BusinessRules.FormatQuantity(product.Stock)}", 15, Ui.Muted));
            else
            {
                info.Add(Ui.Text($"{Ui.Money(product.PriceCents)} / {product.Unit}", 15, Ui.Muted));
                info.Add(Ui.Text($"Disponibles: {BusinessRules.FormatQuantity(product.Stock)} {product.Unit}", 14, Ui.Turquoise));
            }

            var arrow = Ui.Text("›", 28, Ui.Turquoise, true);
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }, ColumnSpacing = 10 };
            row.Add(info, 0, 0);
            row.Add(arrow, 1, 0);
            var border = Ui.Card(row);
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) => await EditProduct(product);
            border.GestureRecognizers.Add(tap);
            _list.Add(border);
        }
    }

    public static string DisplayBusinessType(string type) => type == "Ropa" ? "Ropa y telas" : type;
}

internal sealed class ProductFormPage : ContentPage
{
    private readonly Product? _original;
    private readonly Func<Product, Task> _save;
    private readonly string _businessType;
    private readonly bool _saleDetailsAtSale;
    private readonly bool _allowsFractions;
    private readonly Entry _name = new() { Placeholder = "Ej. Tomate", FontSize = 19, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Entry _price = new() { Placeholder = "Ej. 5,50", Keyboard = Keyboard.Numeric, FontSize = 19, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Entry _stock = new() { Placeholder = "Ej. 10", Keyboard = Keyboard.Numeric, FontSize = 19, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Entry _customUnit = new() { Placeholder = "Escribe la medida", FontSize = 18, HeightRequest = 56, BackgroundColor = Ui.Paper, TextColor = Ui.Ink, IsVisible = false };
    private readonly Picker _unit = new() { Title = "Elige una medida", FontSize = 18, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };

    public ProductFormPage(Product? original, string businessType, Func<Product, Task> save)
    {
        _original = original;
        _save = save;
        _businessType = businessType;
        _saleDetailsAtSale = BusinessRules.SetsSaleDetailsAtSale(businessType);
        _allowsFractions = BusinessRules.AllowsFractionalQuantity(businessType);
        Title = original == null ? "Nuevo producto" : "Editar producto";
        BackgroundColor = Ui.Cream;
        _name.Placeholder = businessType == "Ropa" ? "Ej. Polera" : businessType == "Electrodomésticos" ? "Ej. Licuadora" : "Ej. Tomate";

        _unit.ItemsSource = BusinessRules.SaleUnits(businessType);
        _unit.SelectedIndexChanged += (_, _) => _customUnit.IsVisible = _unit.SelectedItem?.ToString() == "Personalizada";
        if (_unit.ItemsSource.Cast<string>().Any()) _unit.SelectedIndex = 0;

        var content = new VerticalStackLayout { Padding = new Thickness(22, 14), Spacing = 11 };
        content.Add(Ui.Weave());
        content.Add(Ui.Section(original == null ? "Agregar producto" : "Editar producto"));
        content.Add(Ui.Text("Escribe los datos tal como los manejas en tu puesto.", 16, Ui.Muted));
        content.Add(Ui.Text("Nombre del producto", 16, Ui.Ink, true));
        content.Add(_name);

        if (!_saleDetailsAtSale)
        {
            content.Add(Ui.Text("¿Cómo lo vendes?", 16, Ui.Ink, true));
            content.Add(_unit);
            content.Add(_customUnit);
            content.Add(Ui.Text("Precio por cada medida (Bs)", 16, Ui.Ink, true));
            content.Add(_price);
        }

        content.Add(Ui.Text(_saleDetailsAtSale
            ? (businessType == "Ropa" ? "¿Cuántas prendas tienes?" : "¿Cuántos artículos tienes?")
            : $"Existencias en {(_unit.SelectedItem?.ToString() ?? "la medida elegida").ToLowerInvariant()}", 16, Ui.Ink, true));
        content.Add(_stock);
        content.Add(Ui.Text(_saleDetailsAtSale
            ? "Anota cuántos productos tienes. Al vender eliges la medida y escribes el precio de esa venta."
            : _allowsFractions
                ? "Puedes anotar cantidades con decimales, por ejemplo 2,5."
                : "Al editar, escribe cuántas existencias quedarán disponibles.", 14, Ui.Muted));
        content.Add(Ui.Button(original == null ? "Guardar producto" : "Guardar cambios", Ui.Terracotta, async () => await Save()));
        content.Add(Ui.Button("Volver", Color.FromArgb("#E8DED0"), async () => await Navigation.PopModalAsync(), Ui.Ink));
        Content = new ScrollView { Content = content };

        _unit.SelectedIndexChanged += (_, _) => RefreshStockCaption(content);
        if (original != null) LoadProduct(original);
    }

    private void LoadProduct(Product original)
    {
        _name.Text = original.Name;
        _stock.Text = BusinessRules.FormatQuantity(original.Stock);
        if (_saleDetailsAtSale) return;
        _price.Text = (original.PriceCents / 100m).ToString("0.00", CultureInfo.CurrentCulture);
        var unit = (IList<string>)_unit.ItemsSource;
        var index = unit.IndexOf(original.Unit);
        if (index >= 0) _unit.SelectedIndex = index;
        else
        {
            _unit.SelectedItem = "Personalizada";
            _customUnit.Text = original.Unit;
            _customUnit.IsVisible = true;
        }
    }

    private void RefreshStockCaption(VerticalStackLayout content)
    {
        if (_saleDetailsAtSale) return;
        var label = content.Children.OfType<Label>().FirstOrDefault(x => x.Text.StartsWith("Existencias en ", StringComparison.Ordinal));
        if (label != null)
        {
            var unit = _unit.SelectedItem?.ToString() == "Personalizada" ? "tu medida personalizada" : SelectedUnit().ToLowerInvariant();
            label.Text = $"Existencias en {unit}";
        }
    }

    private string SelectedUnit()
    {
        if (_unit.SelectedItem?.ToString() == "Personalizada") return _customUnit.Text?.Trim() ?? string.Empty;
        return _unit.SelectedItem?.ToString() ?? string.Empty;
    }

    private async Task Save()
    {
        var name = _name.Text?.Trim() ?? string.Empty;
        if (name.Length == 0) { await Ui.ShowError(this, "Escribe el nombre del producto."); return; }
        if (!decimal.TryParse(_stock.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var stock) || stock < 0 || stock > 1_000_000m || stock * 1000m != decimal.Truncate(stock * 1000m))
        { await Ui.ShowError(this, "Revisa las existencias. Puedes usar hasta tres decimales."); return; }
        if (!_allowsFractions && stock != decimal.Truncate(stock))
        { await Ui.ShowError(this, "Para este comercio, escribe las existencias como un número entero."); return; }

        long priceCents = 0;
        var unit = string.Empty;
        if (!_saleDetailsAtSale)
        {
            unit = SelectedUnit();
            if (string.IsNullOrWhiteSpace(unit)) { await Ui.ShowError(this, "Elige una medida o escribe una personalizada."); return; }
            if (!decimal.TryParse(_price.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price <= 0 || price > 1_000_000m || decimal.Round(price, 2) != price)
            { await Ui.ShowError(this, "Escribe un precio mayor a cero con hasta dos decimales, por ejemplo 5,50."); return; }
            priceCents = decimal.ToInt64(decimal.Round(price * 100m, MidpointRounding.AwayFromZero));
        }

        var item = _original ?? new Product();
        item.Name = name;
        item.Unit = unit;
        item.PriceCents = priceCents;
        item.Stock = stock;
        try
        {
            await _save(item);
            await Navigation.PopModalAsync();
        }
        catch (Exception ex) { await Ui.ShowError(this, ex.Message); }
    }
}
