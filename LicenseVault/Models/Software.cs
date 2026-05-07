using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LicenseVault.Models;

public class Software
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Developer { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Version { get; set; } = string.Empty;

    public SoftwareCategory Category { get; set; }

    public LicenseType LicenseType { get; set; }

    public int TotalSeats { get; set; }

    public DateTime PurchaseDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Cost { get; set; }

    [MaxLength(500)]
    public string LicenseKey { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Notes { get; set; } = string.Empty;

    public ICollection<Installation> Installations { get; set; } = new List<Installation>();
    public ICollection<LicenseAlert> Alerts { get; set; } = new List<LicenseAlert>();

    [NotMapped]
    public int UsedSeats => Installations?.Count(i => i.IsActive) ?? 0;

    [NotMapped]
    public string FirstLetter => string.IsNullOrEmpty(Name) ? "?" : Name[0].ToString().ToUpper();

    [NotMapped]
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;

    [NotMapped]
    public bool IsExpiringSoon => ExpiryDate.HasValue && !IsExpired &&
                                   (ExpiryDate.Value.Date - DateTime.Today).TotalDays <= 30;

    [NotMapped]
    public int? DaysUntilExpiry => ExpiryDate.HasValue
        ? (int)(ExpiryDate.Value.Date - DateTime.Today).TotalDays
        : null;

    [NotMapped]
    public double SeatsUsagePercent => TotalSeats > 0 ? (double)UsedSeats / TotalSeats * 100 : 0;
}
