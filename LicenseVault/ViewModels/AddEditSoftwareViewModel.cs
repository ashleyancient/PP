using LicenseVault.Models;
using System.ComponentModel;

namespace LicenseVault.ViewModels;

public class AddEditSoftwareViewModel : BaseViewModel, IDataErrorInfo
{
    private Software _original;

    public bool IsNew => _original.Id == 0;

    private string _name = string.Empty;
    public string Name { get => _name; set { SetField(ref _name, value); OnPropertyChanged(nameof(CanSave)); } }

    private string _developer = string.Empty;
    public string Developer { get => _developer; set { SetField(ref _developer, value); OnPropertyChanged(nameof(CanSave)); } }

    private string _version = string.Empty;
    public string Version { get => _version; set => SetField(ref _version, value); }

    private SoftwareCategory _category;
    public SoftwareCategory Category { get => _category; set => SetField(ref _category, value); }

    private LicenseType _licenseType;
    public LicenseType LicenseType { get => _licenseType; set => SetField(ref _licenseType, value); }

    private int _totalSeats = 1;
    public int TotalSeats { get => _totalSeats; set { SetField(ref _totalSeats, value); OnPropertyChanged(nameof(CanSave)); } }

    private DateTime _purchaseDate = DateTime.Today;
    public DateTime PurchaseDate { get => _purchaseDate; set => SetField(ref _purchaseDate, value); }

    private DateTime? _expiryDate;
    public DateTime? ExpiryDate { get => _expiryDate; set => SetField(ref _expiryDate, value); }

    private string _costText = "0";
    public string CostText
    {
        get => _costText;
        set { SetField(ref _costText, value); OnPropertyChanged(nameof(CanSave)); }
    }

    private string _licenseKey = string.Empty;
    public string LicenseKey { get => _licenseKey; set => SetField(ref _licenseKey, value); }

    private string _notes = string.Empty;
    public string Notes { get => _notes; set => SetField(ref _notes, value); }

    private bool _showLicenseKey;
    public bool ShowLicenseKey { get => _showLicenseKey; set => SetField(ref _showLicenseKey, value); }

    public bool HasExpiryDate
    {
        get => _expiryDate.HasValue;
        set
        {
            ExpiryDate = value ? DateTime.Today.AddYears(1) : null;
            OnPropertyChanged(nameof(HasExpiryDate));
        }
    }

    public bool CanSave =>
        !string.IsNullOrWhiteSpace(Name) &&
        !string.IsNullOrWhiteSpace(Developer) &&
        TotalSeats > 0 &&
        decimal.TryParse(CostText.Replace(',', '.'), out _);

    public List<SoftwareCategory> Categories { get; } = Enum.GetValues<SoftwareCategory>().ToList();
    public List<LicenseType> LicenseTypes { get; } = Enum.GetValues<LicenseType>().ToList();

    public RelayCommand ToggleLicenseKeyCommand { get; }

    public string Error => string.Empty;
    public string this[string columnName] => string.Empty;

    public AddEditSoftwareViewModel(Software? software = null)
    {
        _original = software ?? new Software();

        Name = _original.Name;
        Developer = _original.Developer;
        Version = _original.Version;
        Category = _original.Category;
        LicenseType = _original.LicenseType;
        TotalSeats = _original.TotalSeats > 0 ? _original.TotalSeats : 1;
        PurchaseDate = _original.PurchaseDate == default ? DateTime.Today : _original.PurchaseDate;
        ExpiryDate = _original.ExpiryDate;
        CostText = _original.Cost.ToString("N2");
        LicenseKey = _original.LicenseKey;
        Notes = _original.Notes;

        ToggleLicenseKeyCommand = new RelayCommand(() => ShowLicenseKey = !ShowLicenseKey);
    }

    public Software ToSoftware()
    {
        decimal.TryParse(CostText.Replace(',', '.').Replace(" ", ""),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var cost);

        return new Software
        {
            Id = _original.Id,
            Name = Name.Trim(),
            Developer = Developer.Trim(),
            Version = Version.Trim(),
            Category = Category,
            LicenseType = LicenseType,
            TotalSeats = TotalSeats,
            PurchaseDate = PurchaseDate,
            ExpiryDate = ExpiryDate,
            Cost = cost,
            LicenseKey = LicenseKey.Trim(),
            Notes = Notes.Trim()
        };
    }
}
