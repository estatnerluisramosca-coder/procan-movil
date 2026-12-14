using SQLite;

namespace PROCAN.Movil.Models;

[Table("products_v2")]
public sealed class Product
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull, MaxLength(80)] public string Name { get; set; } = string.Empty;
    [MaxLength(40)] public string Unit { get; set; } = string.Empty;
    // Los precios se almacenan en centavos para evitar errores de redondeo.
    public long PriceCents { get; set; }
    // Las existencias se guardan en milésimas para permitir fracciones en fruta y verdura.
    public long StockMilli { get; set; }
    [Ignore] public decimal Stock
    {
        get => StockMilli / 1000m;
        set => StockMilli = decimal.ToInt64(decimal.Round(value * 1000m, MidpointRounding.AwayFromZero));
    }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public override string ToString() => string.IsNullOrWhiteSpace(Unit) ? Name : $"{Name} · {Unit}";
    [Ignore] public string DisplayName => ToString();
}
