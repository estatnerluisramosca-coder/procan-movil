using SQLite;

namespace PROCAN.Movil.Models;

[Table("sales_v2")]
public sealed class Sale
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int ProductId { get; set; }
    [NotNull, MaxLength(80)] public string ProductName { get; set; } = string.Empty;
    [NotNull, MaxLength(40)] public string Unit { get; set; } = string.Empty;
    public long UnitPriceCents { get; set; }
    public long QuantityMilli { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.Now;
    [Ignore] public decimal Quantity
    {
        get => QuantityMilli / 1000m;
        set => QuantityMilli = decimal.ToInt64(decimal.Round(value * 1000m, MidpointRounding.AwayFromZero));
    }
    [Ignore] public long TotalCents => decimal.ToInt64(decimal.Round(UnitPriceCents * Quantity, MidpointRounding.AwayFromZero));
}
