namespace LicenseVault.Models;

public enum SoftwareCategory
{
    OS,
    Office,
    Antivirus,
    Dev,
    Graphics,
    Other
}

public enum LicenseType
{
    Single,
    Volume,
    Subscription,
    OEM,
    Freeware
}

public enum AlertType
{
    Expiring,
    Expired,
    OverLimit
}

public enum UserRole
{
    Admin,
    Viewer
}
