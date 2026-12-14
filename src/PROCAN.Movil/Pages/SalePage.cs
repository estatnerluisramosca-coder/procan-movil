using System.Globalization;
using PROCAN.Movil.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PROCAN.Movil.Pages;

public sealed class SalePage : ContentPage
{
    private readonly string _businessType = App.BusinessType;
    private readonly bool _saleDetailsAtSale;
    private readonly bool _allowsFractions;
    private readonly Picker _picker = new() { Title = "Elige un producto", FontSize = 18, HeightRequest = 60, BackgroundColor = Ui.Paper };
    private readonly Label _priceStock = Ui.Text("Primero elige un producto", 15, Ui.Muted);
    private readonly Picker _saleUnit = new() { Title = "Elige una medida", FontSize = 18, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Entry _customUnit = new() { Placeholder = "Escribe otra medida", FontSize = 18, HeightRequest = 56, BackgroundColor = Ui.Paper, TextColor = Ui.Ink, IsVisible = false };
    private readonly Entry _salePrice = new() { Placeholder = "Ej. 8,50", Keyboard = Keyboard.Numeric, FontSize = 19, HeightRequest = 58, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Entry _quantityEntry = new() { Text = "1", Keyboard = Keyboard.Numeric, FontSize = 26, HeightRequest = 60, HorizontalTextAlignment = TextAlignment.Center, BackgroundColor = Ui.Paper, TextColor = Ui.Ink };
    private readonly Label _quantityHint = Ui.Text("Cantidad", 14, Ui.Muted);
    private readonly Label _total = Ui.Text("Bs 0,00", 30, Ui.Ink, true);
    private List<Product> _products = new();
    private decimal _quantity = 1m;
    private VerticalStackLayout _saleSetupContent = new() { Spacing = 10 };

    public SalePage()
    {
        _saleDetailsAtSale = BusinessRules.SetsSaleDetailsAtSale(_businessType);
        _allowsFractions = BusinessRules.AllowsFractionalQuantity(_businessType);
        Title = "Vender";
        BackgroundColor = Ui.Cream;
        _picker.ItemDisplayBinding = new Binding(nameof(Product.DisplayName));
        _picker.SelectedIndexChanged += (_, _) =>
        {
            _quantity = 1m;
            _quantityEntry.Text = "1";
            if (_saleDetailsAtSale)
            {
                _salePrice.Text = string.Empty;
                _customUnit.Text = string.Empty;
                if (_saleUnit.SelectedIndex != 0) _saleUnit.SelectedIndex = 0;
            }
            UpdateSummary();
        };
        _saleUnit.ItemsSource = BusinessRules.SaleUnits(_businessType);
        _saleUnit.SelectedIndexChanged += (_, _) =>
        {
            _customUnit.IsVisible = _saleUnit.SelectedItem?.ToString() == "Personalizada";
            UpdateSummary();
        };
        _customUnit.TextChanged += (_, _) => UpdateSummary();
        _salePrice.TextChanged += (_, _) => UpdateSummary();
        _quantityEntry.TextChanged += (_, _) =>
        {
            if (decimal.TryParse(_quantityEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var value) && value > 0)
                _quantity = value;
            UpdateTotal();
        };

        var productCardContent = new VerticalStackLayout
        {
            Spacing = 9,
            Children = { Ui.Text("1  ·  ¿Qué producto vendiste?", 19, Ui.Ink, true), _picker, _priceStock }
        };
        var productCard = Ui.Card(productCardContent);

        _saleSetupContent.Add(Ui.Text("2  ·  ¿Cómo lo vendes?", 19, Ui.Ink, true));
        _saleSetupContent.Add(_saleUnit);
        _saleSetupContent.Add(_customUnit);
        _saleSetupContent.Add(Ui.Text("Precio por esta medida (Bs)", 16, Ui.Ink, true));
        _saleSetupContent.Add(_salePrice);
        var saleSetupCard = Ui.Card(_saleSetupContent);

        var minus = Ui.Button("−", Color.FromArgb("#E8DED0"), () => ChangeQuantity(-1), Ui.Ink);
        minus.WidthRequest = 74;
        var plus = Ui.Button("＋", Ui.Turquoise, () => ChangeQuantity(1));
        plus.WidthRequest = 74;
        var quantityGrid = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }, ColumnSpacing = 12 };
        quantityGrid.Add(minus, 0, 0);
        quantityGrid.Add(_quantityEntry, 1, 0);
        quantityGrid.Add(plus, 2, 0);
        var quantityCard = Ui.Card(new VerticalStackLayout { Spacing = 8, Children = { Ui.Text(_saleDetailsAtSale ? "3  ·  ¿Cuántas vas a vender?" : "2  ·  ¿Cuánto vas a vender?", 19, Ui.Ink, true), _quantityHint, quantityGrid } });
        var totalCard = Ui.Card(new VerticalStackLayout { Spacing = 6, Children = { Ui.Text("TOTAL DE LA VENTA", 13, Ui.Muted, true), _total } }, Color.FromArgb("#F4D99D"));

        var content = new VerticalStackLayout { Padding = new Thickness(18, 14), Spacing = 15 };
        content.Add(Ui.Weave());
        content.Add(Ui.Section("Registrar una venta"));
        content.Add(Ui.Text("Elige, cuenta y revisa el total antes de guardar.", 16, Ui.Muted));
        content.Add(productCard);
        if (_saleDetailsAtSale) content.Add(saleSetupCard);
        content.Add(quantityCard);
        content.Add(totalCard);
        content.Add(Ui.Button("Confirmar venta", Ui.Terracotta, async () => await ConfirmSale()));
        content.Add(Ui.Text("La venta y las existencias se guardan automáticamente en este teléfono.", 14, Ui.Muted));
        Content = new ScrollView { Content = content };
        if (_saleUnit.ItemsSource.Cast<string>().Any()) _saleUnit.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var selectedId = (_picker.SelectedItem as Product)?.Id;
            _products = await App.Database.GetProductsAsync();
            _picker.ItemsSource = _products;
            if (selectedId.HasValue) _picker.SelectedItem = _products.FirstOrDefault(x => x.Id == selectedId.Value);
            else if (_products.Count > 0) _picker.SelectedIndex = 0;
            UpdateSummary();
        }
        catch (Exception ex) { await Ui.ShowError(this, ex.Message); }
    }

    private Product? Selected => _picker.SelectedItem as Product;

    private void ChangeQuantity(int direction)
    {
        var step = _allowsFractions ? .5m : 1m;
        _quantity = Math.Max(step, _quantity + step * direction);
        _quantityEntry.Text = BusinessRules.FormatQuantity(_quantity);
        UpdateSummary();
    }

    private string SelectedUnit()
    {
        if (!_saleDetailsAtSale) return Selected?.Unit ?? string.Empty;
        if (_saleUnit.SelectedItem?.ToString() == "Personalizada") return _customUnit.Text?.Trim() ?? string.Empty;
        return _saleUnit.SelectedItem?.ToString() ?? string.Empty;
    }

    private long CurrentPriceCents()
    {
        if (!_saleDetailsAtSale) return Selected?.PriceCents ?? 0;
        if (!decimal.TryParse(_salePrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price <= 0 || price > 1_000_000m || decimal.Round(price, 2) != price)
            return 0;
        return decimal.ToInt64(decimal.Round(price * 100m, MidpointRounding.AwayFromZero));
    }

    private void UpdateSummary()
    {
        var product = Selected;
        if (product == null)
        {
            _priceStock.Text = "Primero agrega un producto en Inventario.";
            _quantityHint.Text = "Cantidad";
            UpdateTotal();
            return;
        }

        _priceStock.Text = _saleDetailsAtSale
            ? $"Hay {BusinessRules.FormatQuantity(product.Stock)} disponibles."
            : $"{Ui.Money(product.PriceCents)} por {product.Unit}  ·  quedan {BusinessRules.FormatQuantity(product.Stock)} {product.Unit}";
        var currentUnit = SelectedUnit();
        _quantityHint.Text = _saleDetailsAtSale
            ? (string.IsNullOrWhiteSpace(currentUnit) ? "Elige o escribe la medida primero" : $"Cantidad en {currentUnit.ToLowerInvariant()}")
            : $"Cantidad en {product.Unit.ToLowerInvariant()}";
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        var quantity = decimal.TryParse(_quantityEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed) && parsed > 0 ? parsed : 0m;
        _total.Text = Ui.Money(decimal.ToInt64(decimal.Round(CurrentPriceCents() * quantity, MidpointRounding.AwayFromZero)));
    }

    private async Task ConfirmSale()
    {
        var item = Selected;
        if (item == null) { await Ui.ShowError(this, "Agrega un producto antes de registrar una venta."); return; }
        if (!decimal.TryParse(_quantityEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity) || quantity <= 0 || quantity > 1_000_000m || quantity * 1000m != decimal.Truncate(quantity * 1000m))
        { await Ui.ShowError(this, "Escribe una cantidad mayor a cero con hasta tres decimales."); return; }
        if (!_allowsFractions && quantity != decimal.Truncate(quantity))
        { await Ui.ShowError(this, "Para este comercio, escribe una cantidad entera."); return; }
        var unit = SelectedUnit();
        if (string.IsNullOrWhiteSpace(unit)) { await Ui.ShowError(this, "Elige la medida de venta o escribe una medida personalizada."); return; }
        if (unit.Length > 40) { await Ui.ShowError(this, "La medida personalizada debe tener hasta 40 caracteres."); return; }
        if (_saleDetailsAtSale && (!decimal.TryParse(_salePrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var enteredPrice) || enteredPrice <= 0 || enteredPrice > 1_000_000m || decimal.Round(enteredPrice, 2) != enteredPrice))
        { await Ui.ShowError(this, "Escribe un precio válido con hasta dos decimales, por ejemplo 8,50."); return; }
        var priceCents = CurrentPriceCents();
        if (priceCents <= 0) { await Ui.ShowError(this, "Escribe un precio válido para esta venta, por ejemplo 8,50."); return; }
        var stockUsed = quantity * BusinessRules.StockFactor(_businessType, unit);
        if (stockUsed > item.Stock)
        {
            var stockUnit = _saleDetailsAtSale ? "artículos" : item.Unit;
            await Ui.ShowError(this, $"No alcanza el stock. Hay {BusinessRules.FormatQuantity(item.Stock)} {stockUnit} disponibles.");
            return;
        }

        var totalCents = decimal.ToInt64(decimal.Round(priceCents * quantity, MidpointRounding.AwayFromZero));
        var answer = await DisplayAlert("Confirmar venta", $"{BusinessRules.FormatQuantity(quantity)} {unit} de {item.Name}\n{Ui.Money(priceCents)} por {unit}\nTotal: {Ui.Money(totalCents)}", "Confirmar", "Volver");
        if (!answer) return;
        try
        {
            await App.Database.RegisterSaleAsync(item.Id, unit, quantity, priceCents, _businessType);
            await DisplayAlert("¡Venta guardada!", "La venta quedó registrada y las existencias se actualizaron.", "Listo");
            _products = await App.Database.GetProductsAsync();
            _picker.ItemsSource = _products;
            _picker.SelectedItem = _products.FirstOrDefault(x => x.Id == item.Id);
            _quantity = 1m;
            _quantityEntry.Text = "1";
            if (_saleDetailsAtSale) _salePrice.Text = string.Empty;
            UpdateSummary();
        }
        catch (Exception ex) { await Ui.ShowError(this, ex.Message); }
    }
}
