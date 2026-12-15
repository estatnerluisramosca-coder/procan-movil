namespace PROCAN.Movil.Models;

public static class BusinessRules
{
    public static bool SetsSaleDetailsAtSale(string type) => type is "Ropa" or "Electrodomésticos";
    public static bool AllowsFractionalQuantity(string type) => type is "Verduras" or "Frutas";

    public static string[] SaleUnits(string type) => type switch
    {
        "Verduras" => new[] { "Kilo", "Libra", "Arroba", "Cuartilla", "Quintal", "Saco", "Unidad", "Personalizada" },
        "Frutas" => new[] { "Kilo", "Libra", "Arroba", "Caja", "Canastilla", "Unidad", "Personalizada" },
        "Ropa" => new[] { "Unidad", "Par", "Cuarta", "Media docena", "Docena", "Personalizada" },
        "Electrodomésticos" => new[] { "Unidad", "Par", "Juego", "Caja", "Personalizada" },
        _ => new[] { "Unidad", "Par", "Paquete", "Docena", "Personalizada" }
    };

    public static decimal StockFactor(string type, string unit)
    {
        if (!SetsSaleDetailsAtSale(type)) return 1m;
        return unit switch
        {
            "Par" => 2m,
            "Cuarta" => 3m,
            "Media docena" => 6m,
            "Docena" => 12m,
            _ => 1m
        };
    }

    public static string FormatQuantity(decimal amount) => amount.ToString("0.###", System.Globalization.CultureInfo.CurrentCulture);
}
