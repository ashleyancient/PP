using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class UsersViewModel : BaseViewModel
{
    private readonly IUserRepository _userRepo;

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    public ObservableCollection<User> Users { get; } = new();

    // Add user fields
    private string _newUsername = string.Empty;
    public string NewUsername { get => _newUsername; set { SetField(ref _newUsername, value); OnPropertyChanged(nameof(CanAdd)); } }

    private string _newFullName = string.Empty;
    public string NewFullName { get => _newFullName; set { SetField(ref _newFullName, value); OnPropertyChanged(nameof(CanAdd)); } }

    private UserRole _newRole = UserRole.Viewer;
    public UserRole NewRole { get => _newRole; set => SetField(ref _newRole, value); }

    public bool CanAdd => !string.IsNullOrWhiteSpace(NewUsername) && !string.IsNullOrWhiteSpace(NewFullName);

    public List<UserRole> Roles { get; } = Enum.GetValues<UserRole>().ToList();

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand AddUserCommand { get; }
    public AsyncRelayCommand<User> DeleteUserCommand { get; }

    public event Action? PasswordChangeRequested;
    public event Action<string>? ShowToast;
    public event Func<string>? RequestNewPassword;

    public UsersViewModel(IUserRepository userRepo)
    {
        _userRepo = userRepo;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddUserCommand = new AsyncRelayCommand(AddUserAsync);
        DeleteUserCommand = new AsyncRelayCommand<User>(DeleteUserAsync);
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        var users = await _userRepo.GetAllAsync();
        Users.Clear();
        foreach (var u in users) Users.Add(u);
        IsLoading = false;
    }

    private async Task AddUserAsync()
    {
        if (!CanAdd) return;

        var tempPassword = "Pass" + new Random().Next(1000, 9999);
        var user = new User
        {
            Username = NewUsername.Trim(),
            FullName = NewFullName.Trim(),
            Role = NewRole,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword)
        };

        var added = await _userRepo.AddAsync(user);
        Users.Add(added);

        NewUsername = string.Empty;
        NewFullName = string.Empty;

        ShowToast?.Invoke($"Пользователь создан. Временный пароль: {tempPassword}");
    }

    private async Task DeleteUserAsync(User? user)
    {
        if (user == null) return;
        await _userRepo.DeleteAsync(user.Id);
        Users.Remove(user);
        ShowToast?.Invoke($"Пользователь «{user.FullName}» удалён");
    }

    public async Task ChangePasswordAsync(User user, string newPassword)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _userRepo.UpdateAsync(user);
        ShowToast?.Invoke("Пароль успешно изменён");
    }
}
