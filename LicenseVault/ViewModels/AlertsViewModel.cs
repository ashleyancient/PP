using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class AlertsViewModel : BaseViewModel
{
    private readonly IAlertRepository _alertRepo;

    private List<LicenseAlert> _allAlerts = new();

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    public ObservableCollection<LicenseAlert> FilteredAlerts { get; } = new();

    private string _selectedFilter = "Все";
    public string SelectedFilter
    {
        get => _selectedFilter;
        set { SetField(ref _selectedFilter, value); ApplyFilter(); }
    }

    public List<string> Filters { get; } = new() { "Все", "Непрочитанные", "Истекает", "Просрочено" };

    private int _totalRecords;
    public int TotalRecords { get => _totalRecords; set => SetField(ref _totalRecords, value); }

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand MarkAllReadCommand { get; }
    public AsyncRelayCommand<LicenseAlert> MarkReadCommand { get; }

    public event Action<string>? ShowToast;
    public event Action<int>? NavigateToSoftware;

    public AlertsViewModel(IAlertRepository alertRepo)
    {
        _alertRepo = alertRepo;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        MarkAllReadCommand = new AsyncRelayCommand(MarkAllReadAsync);
        MarkReadCommand = new AsyncRelayCommand<LicenseAlert>(MarkReadAsync);
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        _allAlerts = await _alertRepo.GetAllAsync();
        ApplyFilter();
        IsLoading = false;
    }

    private void ApplyFilter()
    {
        var filtered = _allAlerts.AsEnumerable();
        filtered = SelectedFilter switch
        {
            "Непрочитанные" => filtered.Where(a => !a.IsRead),
            "Истекает"      => filtered.Where(a => a.AlertType == AlertType.Expiring),
            "Просрочено"    => filtered.Where(a => a.AlertType == AlertType.Expired),
            _               => filtered
        };

        FilteredAlerts.Clear();
        foreach (var a in filtered) FilteredAlerts.Add(a);
        TotalRecords = FilteredAlerts.Count;
    }

    private async Task MarkAllReadAsync()
    {
        await _alertRepo.MarkAllAsReadAsync();
        foreach (var a in _allAlerts) a.IsRead = true;
        ApplyFilter();
        ShowToast?.Invoke("Все уведомления отмечены как прочитанные");
    }

    private async Task MarkReadAsync(LicenseAlert? alert)
    {
        if (alert == null) return;
        await _alertRepo.MarkAsReadAsync(alert.Id);
        alert.IsRead = true;
        ApplyFilter();
    }
}
