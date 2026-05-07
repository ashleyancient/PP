using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using LicenseVault.Services;

namespace LicenseVault.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly AuthService _authService;
    private readonly IAlertRepository _alertRepo;
    private readonly AlertService _alertService;

    private bool _isSidebarExpanded = true;
    public bool IsSidebarExpanded
    {
        get => _isSidebarExpanded;
        set => SetField(ref _isSidebarExpanded, value);
    }

    private int _unreadAlertCount;
    public int UnreadAlertCount
    {
        get => _unreadAlertCount;
        set
        {
            SetField(ref _unreadAlertCount, value);
            OnPropertyChanged(nameof(HasUnreadAlerts));
            OnPropertyChanged(nameof(AlertBadgeText));
        }
    }

    public bool HasUnreadAlerts => _unreadAlertCount > 0;
    public string AlertBadgeText => _unreadAlertCount > 99 ? "99+" : _unreadAlertCount.ToString();

    private string _currentPageTitle = "Панель управления";
    public string CurrentPageTitle
    {
        get => _currentPageTitle;
        set => SetField(ref _currentPageTitle, value);
    }

    private bool _isDarkTheme = true;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            SetField(ref _isDarkTheme, value);
            ThemeHelper.ApplyTheme(value);
        }
    }

    public User? CurrentUser => _authService.CurrentUser;
    public bool IsAdmin => _authService.IsAdmin;
    public string CurrentUserDisplay => CurrentUser != null
        ? $"{CurrentUser.FullName} ({(CurrentUser.Role == UserRole.Admin ? "Администратор" : "Просмотр")})"
        : string.Empty;

    public string LastSyncTime { get; private set; } = DateTime.Now.ToString("HH:mm");

    public RelayCommand ToggleSidebarCommand { get; }

    public event Action? AlertsUpdated;

    public MainViewModel(AuthService authService, IAlertRepository alertRepo, AlertService alertService)
    {
        _authService = authService;
        _alertRepo = alertRepo;
        _alertService = alertService;
        ToggleSidebarCommand = new RelayCommand(() => IsSidebarExpanded = !IsSidebarExpanded);
    }

    public async Task InitializeAsync()
    {
        await _alertService.RunChecksAsync();
        UnreadAlertCount = await _alertRepo.GetUnreadCountAsync();
        LastSyncTime = DateTime.Now.ToString("HH:mm");
        OnPropertyChanged(nameof(LastSyncTime));
        AlertsUpdated?.Invoke();
    }

    public async Task RefreshAlertCountAsync()
    {
        UnreadAlertCount = await _alertRepo.GetUnreadCountAsync();
        AlertsUpdated?.Invoke();
    }
}
