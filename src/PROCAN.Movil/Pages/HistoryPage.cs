using PROCAN.Movil.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PROCAN.Movil.Pages;

public sealed class HistoryPage : ContentPage
{
    private readonly VerticalStackLayout _list = new() { Spacing = 11 };
    private readonly SearchBar _search = new() { Placeholder = "Buscar una venta", FontSize = 17, HeightRequest = 54, BackgroundColor = Ui.Paper };
    private readonly Label _summary = Ui.Text("Cargando ventas…", 16, Ui.Ink, true);
    private readonly Switch _filterDates = new() { OnColor = Ui.Turquoise, ThumbColor = Ui.Paper };
    private readonly DatePicker _from = new() { Date = DateTime.Today.AddDays(-30), Format = "dd/MM/yyyy", FontSize = 16 };
    private readonly DatePicker _to = new() { Date = DateTime.Today, Format = "dd/MM/yyyy", FontSize = 16 };
    private readonly Grid _dateRange = new() { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Star } }, ColumnSpacing = 10 };
    private List<Sale> _all = new();

    public HistoryPage()
    {
        Title = "Historial";
        BackgroundColor = Ui.Cream;
        _search.TextChanged += (_, _) => Render();
        _filterDates.Toggled += (_, _) => { _dateRange.IsVisible = _filterDates.IsToggled; Render(); };
        _from.DateSelected += (_, _) => Render();
        _to.DateSelected += (_, _) => Render();
        _dateRange.Add(DateCell("Desde", _from), 0, 0);
        _dateRange.Add(DateCell("Hasta", _to), 1, 0);
        var content = new VerticalStackLayout { Padding = new Thickness(18, 14), Spacing = 15 };
        content.Add(Ui.Weave());
        content.Add(Ui.Section("Tus ventas"));
        content.Add(Ui.Text("Consulta qué salió y cuánto ingresó.", 16, Ui.Muted));
        content.Add(_search);
        content.Add(new HorizontalStackLayout { Spacing = 10, VerticalOptions = LayoutOptions.Center, Children = { _filterDates, Ui.Text("Filtrar por fechas", 16, Ui.Ink, true) } });
        _dateRange.IsVisible = false;
        content.Add(_dateRange);
        content.Add(Ui.Card(_summary, Color.FromArgb("#F4D99D")));
        content.Add(_list);
        Content = new ScrollView { Content = content };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _all = await App.Database.GetSalesAsync();
            Render();
        }
        catch (Exception ex)
        {
            await Ui.ShowError(this, $"No se pudo leer el historial local. Detalle: {ex.GetBaseException().Message}");
        }
    }

    private void Render()
    {
        var filter = _search.Text?.Trim() ?? string.Empty;
        var rows = _all.Where(x => x.ProductName.Contains(filter, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (_filterDates.IsToggled)
        {
            var fromDate = (_from.Date ?? DateTime.Today.AddDays(-30)).Date;
            var toDate = (_to.Date ?? DateTime.Today).Date;
            if (fromDate > toDate)
            {
                _summary.Text = "La fecha inicial debe ser anterior a la fecha final.";
                _list.Clear();
                return;
            }
            rows = rows.Where(x => x.SoldAt.Date >= fromDate && x.SoldAt.Date <= toDate).ToList();
        }
        _summary.Text = $"{rows.Count} venta(s)\n{BusinessRules.FormatQuantity(rows.Sum(x => x.Quantity))} cantidades de varias medidas  ·  {Ui.Money(rows.Sum(x => x.TotalCents))}";
        _list.Clear();
        if (rows.Count == 0)
        {
            _list.Add(Ui.Card(Ui.Text(_all.Count == 0 ? "Aquí aparecerán tus ventas." : "No encontramos coincidencias.", 16, Ui.Muted)));
            return;
        }

        foreach (var sale in rows)
        {
            var left = new VerticalStackLayout { Spacing = 5 };
            left.Add(Ui.Text(sale.ProductName, 18, Ui.Ink, true));
            left.Add(Ui.Text($"{BusinessRules.FormatQuantity(sale.Quantity)} {sale.Unit} × {Ui.Money(sale.UnitPriceCents)}", 15, Ui.Muted));
            left.Add(Ui.Text(sale.SoldAt.ToString("dd MMM yyyy · HH:mm"), 13, Ui.Muted));
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }, ColumnSpacing = 12 };
            row.Add(left, 0, 0);
            row.Add(Ui.Text(Ui.Money(sale.TotalCents), 17, Ui.Terracotta, true), 1, 0);
            _list.Add(Ui.Card(row));
        }
    }

    private static View DateCell(string title, DatePicker picker)
    {
        return new VerticalStackLayout
        {
            Spacing = 4,
            Children = { Ui.Text(title, 14, Ui.Muted, true), picker }
        };
    }
}
