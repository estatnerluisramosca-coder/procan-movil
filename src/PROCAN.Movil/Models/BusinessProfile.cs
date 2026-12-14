using SQLite;

namespace PROCAN.Movil.Models;

[Table("merchant_profile_v2")]
public sealed class BusinessProfile
{
    [PrimaryKey] public int Id { get; set; } = 1;
    [NotNull, MaxLength(40)] public string BusinessType { get; set; } = "";
}
