using System.ComponentModel.DataAnnotations;

namespace LicenseVault.Models;

public class Installation
{
    [Key]
    public int Id { get; set; }

    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;

    [Required, MaxLength(100)]
    public string ComputerName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Room { get; set; } = string.Empty;

    public DateTime InstalledDate { get; set; }

    [MaxLength(100)]
    public string InstalledBy { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
