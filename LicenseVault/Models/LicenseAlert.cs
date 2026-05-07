using System.ComponentModel.DataAnnotations;

namespace LicenseVault.Models;

public class LicenseAlert
{
    [Key]
    public int Id { get; set; }

    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;

    public AlertType AlertType { get; set; }

    [Required, MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsRead { get; set; } = false;
}
