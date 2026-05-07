using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class InstallationsViewModel : BaseViewModel
{
    private readonly IInstallationRepository _installRepo;
    private readonly ISoftwareRepository _softwareRepo;

    private List<Installation> _allInstallations = new();

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    public ObservableCollection<Installation> FilteredInstallations { get; } = new();
    public ObservableCollection<Software> AvailableSoftwares { get; } = new();

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set { SetField(ref _searchText, value); ApplyFilter(); }
    }

    private string _selectedRoom = "Все";
    public string SelectedRoom
    {
        get => _selectedRoom;
        set { SetField(ref _selectedRoom, value); ApplyFilter(); }
    }

    public ObservableCollection<string> AvailableRooms { get; } = new();

    private int _totalRecords;
    public int TotalRecords { get => _totalRecords; set => SetField(ref _totalRecords, value); }

    // Form fields
    private Software? _newInstallSoftware;
    public Software? NewInstallSoftware { get => _newInstallSoftware; set => SetField(ref _newInstallSoftware, value); }

    private string _newComputerName = string.Empty;
    public string NewComputerName { get => _newComputerName; set => SetField(ref _newComputerName, value); }

    private string _newRoom = string.Empty;
    public string NewRoom { get => _newRoom; set => SetField(ref _newRoom, value); }

    private string _newInstalledBy = string.Empty;
    public string NewInstalledBy { get => _newInstalledBy; set => SetField(ref _newInstalledBy, value); }

    private DateTime _newDate = DateTime.Today;
    public DateTime NewDate { get => _newDate; set => SetField(ref _newDate, value); }

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand AddInstallationCommand { get; }
    public AsyncRelayCommand<Installation> RemoveInstallationCommand { get; }

    public event Action<string>? ShowToast;

    public InstallationsViewModel(IInstallationRepository installRepo, ISoftwareRepository softwareRepo)
    {
        _installRepo = installRepo;
        _softwareRepo = softwareRepo;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddInstallationCommand = new AsyncRelayCommand(AddInstallationAsync);
        RemoveInstallationCommand = new AsyncRelayCommand<Installation>(RemoveInstallationAsync);
    }

    public async Task LoadAsync()
    {
        IsLoading = true;

        _allInstallations = await _installRepo.GetAllAsync();

        var softwares = await _softwareRepo.GetAllAsync();
        AvailableSoftwares.Clear();
        foreach (var sw in softwares) AvailableSoftwares.Add(sw);

        var rooms = _allInstallations.Select(i => i.Room).Distinct().OrderBy(r => r).ToList();
        AvailableRooms.Clear();
        AvailableRooms.Add("Все");
        foreach (var r in rooms) AvailableRooms.Add(r);

        ApplyFilter();
        IsLoading = false;
    }

    private void ApplyFilter()
    {
        var filtered = _allInstallations.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var q = SearchText.Trim().ToLower();
            filtered = filtered.Where(i =>
                i.ComputerName.ToLower().Contains(q) ||
                i.Software.Name.ToLower().Contains(q) ||
                i.Room.ToLower().Contains(q));
        }

        if (SelectedRoom != "Все")
            filtered = filtered.Where(i => i.Room == SelectedRoom);

        FilteredInstallations.Clear();
        foreach (var inst in filtered) FilteredInstallations.Add(inst);
        TotalRecords = FilteredInstallations.Count;
    }

    private async Task AddInstallationAsync()
    {
        if (NewInstallSoftware == null || string.IsNullOrWhiteSpace(NewComputerName) ||
            string.IsNullOrWhiteSpace(NewRoom)) return;

        var inst = new Installation
        {
            SoftwareId = NewInstallSoftware.Id,
            ComputerName = NewComputerName.Trim(),
            Room = NewRoom.Trim(),
            InstalledDate = NewDate,
            InstalledBy = NewInstalledBy.Trim(),
            IsActive = true
        };

        var added = await _installRepo.AddAsync(inst);
        added.Software = NewInstallSoftware;
        _allInstallations.Add(added);

        NewComputerName = string.Empty;
        NewRoom = string.Empty;
        NewInstalledBy = string.Empty;
        NewDate = DateTime.Today;

        if (!AvailableRooms.Contains(added.Room))
            AvailableRooms.Add(added.Room);

        ApplyFilter();
        ShowToast?.Invoke($"Установка добавлена: {added.ComputerName}");
    }

    private async Task RemoveInstallationAsync(Installation? inst)
    {
        if (inst == null) return;
        await _installRepo.DeleteAsync(inst.Id);
        _allInstallations.Remove(inst);
        ApplyFilter();
        ShowToast?.Invoke($"Установка удалена: {inst.ComputerName}");
    }
}

public class AsyncRelayCommand<T> : System.Windows.Input.ICommand
{
    private readonly Func<T?, Task> _execute;
    private bool _isExecuting;

    public AsyncRelayCommand(Func<T?, Task> execute) => _execute = execute;

    public event EventHandler? CanExecuteChanged
    {
        add => System.Windows.Input.CommandManager.RequerySuggested += value;
        remove => System.Windows.Input.CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => !_isExecuting;

    public async void Execute(object? parameter)
    {
        _isExecuting = true;
        try { await _execute(parameter is T t ? t : default); }
        finally { _isExecuting = false; }
    }
}
