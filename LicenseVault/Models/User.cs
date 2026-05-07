using System.ComponentModel.DataAnnotations;

namespace LicenseVault.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string FirstLetter => string.IsNullOrEmpty(FullName) ? "?" : FullName[0].ToString().ToUpper();
}
