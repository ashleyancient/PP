using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using LicenseVault.Services;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class SoftwareListViewModel : BaseViewModel
{
    private readonly ISoftwareRepository _softwareRepo;
    private readonly IInstallationRepository _installRepo;
    private readonly ExportService _exportService;

    private List<Software> _allSoftwares = new();

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    public ObservableCollection<Software> FilteredSoftwares { get; } = new();

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set { SetField(ref _searchText, value); ApplyFilter(); }
    }

    private string _selectedCategory = "Все";
    public string SelectedCategory
    {
        get => _selectedCategory;
        set { SetField(ref _selectedCategory, value); ApplyFilter(); }
    }

    private string _selectedStatus = "Все";
    public string SelectedStatus
    {
        get => _selectedStatus;
        set { SetField(ref _selectedStatus, value); ApplyFilter(); }
    }

    private Software? _selectedSoftware;
    public Software? SelectedSoftware
    {
        get => _selectedSoftware;
        set
        {
            SetField(ref _selectedSoftware, value);
            OnPropertyChanged(nameof(IsDetailPanelOpen));
        }
    }

    public bool IsDetailPanelOpen => _selectedSoftware != null;

    private int _totalRecords;
    public int TotalRecords { get => _totalRecords; set => SetField(ref _totalRecords, value); }

    public List<string> Categories { get; } = new()
    {
        "Все", "ОС", "Офис", "Антивирус", "Разработка", "Графика", "Прочее"
    };

    public List<string> Statuses { get; } = new()
    {
        "Все", "Активна", "Скоро истекает", "Просрочена"
    };

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand ExportCommand { get; }
    public RelayCommand CloseDetailCommand { get; }
    public RelayCommand SelectSoftwareCommand { get; }

    public event Action<Software?>? EditRequested;
    public event Action<string>? ShowToast;
    public event Action<Software>? DeleteConfirmRequested;

    private static readonly Dictionary<string, SoftwareCategory> CategoryMap = new()
    {
        { "ОС",         SoftwareCategory.OS },
        { "Офис",       SoftwareCategory.Office },
        { "Антивирус",  SoftwareCategory.Antivirus },
        { "Разработка", SoftwareCategory.Dev },
        { "Графика",    SoftwareCategory.Graphics },
        { "Прочее",     SoftwareCategory.Other }
    };

    public SoftwareListViewModel(
        ISoftwareRepository softwareRepo,
        IInstallationRepository installRepo,
        ExportService exportService)
    {
        _softwareRepo = softwareRepo;
        _installRepo = installRepo;
        _exportService = exportService;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        ExportCommand = new AsyncRelayCommand(ExportAsync);
        CloseDetailCommand = new RelayCommand(() => SelectedSoftware = null);
        SelectSoftwareCommand = new RelayCommand(p =>
        {
            if (p is Software sw) SelectedSoftware = sw;
        });
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        _allSoftwares = await _softwareRepo.GetAllAsync();
        ApplyFilter();
        IsLoading = false;
    }

    private void ApplyFilter()
    {
        var filtered = _allSoftwares.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var q = SearchText.Trim().ToLower();
            filtered = filtered.Where(s =>
                s.Name.ToLower().Contains(q) ||
                s.Developer.ToLower().Contains(q) ||
                s.Version.ToLower().Contains(q));
        }

        if (SelectedCategory != "Все" && CategoryMap.TryGetValue(SelectedCategory, out var cat))
            filtered = filtered.Where(s => s.Category == cat);

        filtered = SelectedStatus switch
        {
            "Активна"        => filtered.Where(s => !s.IsExpired && !s.IsExpiringSoon),
            "Скоро истекает" => filtered.Where(s => s.IsExpiringSoon),
            "Просрочена"     => filtered.Where(s => s.IsExpired),
            _                => filtered
        };

        FilteredSoftwares.Clear();
        foreach (var s in filtered) FilteredSoftwares.Add(s);
        TotalRecords = FilteredSoftwares.Count;
    }

    private async Task ExportAsync()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV файл (*.csv)|*.csv",
            FileName = $"Лицензии_{DateTime.Today:yyyy-MM-dd}.csv",
            Title = "Экспорт в CSV"
        };

        if (dialog.ShowDialog() != true) return;

        var csv = _exportService.ExportSoftwaresToCsv(FilteredSoftwares);
        await _exportService.SaveToFileAsync(csv, dialog.FileName);
        ShowToast?.Invoke($"Экспортировано {FilteredSoftwares.Count} записей в CSV");
    }

    public async Task DeleteSoftwareAsync(Software sw)
    {
        await _softwareRepo.DeleteAsync(sw.Id);
        _allSoftwares.Remove(sw);
        if (SelectedSoftware?.Id == sw.Id) SelectedSoftware = null;
        ApplyFilter();
        ShowToast?.Invoke($"«{sw.Name}» удалено");
    }

    public async Task SaveSoftwareAsync(Software sw)
    {
        if (sw.Id == 0)
        {
            var added = await _softwareRepo.AddAsync(sw);
            _allSoftwares.Add(added);
            ShowToast?.Invoke($"«{sw.Name}» добавлено");
        }
        else
        {
            await _softwareRepo.UpdateAsync(sw);
            var idx = _allSoftwares.FindIndex(x => x.Id == sw.Id);
            if (idx >= 0) _allSoftwares[idx] = sw;
            ShowToast?.Invoke($"«{sw.Name}» сохранено");
        }
        ApplyFilter();
    }
}
