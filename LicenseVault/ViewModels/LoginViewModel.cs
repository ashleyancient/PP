using LicenseVault.Services;

namespace LicenseVault.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _authService;

    private string _username = string.Empty;
    public string Username
    {
        get => _username;
        set => SetField(ref _username, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            SetField(ref _errorMessage, value);
            OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(_errorMessage);

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetField(ref _isLoading, value);
    }

    public AsyncRelayCommand LoginCommand { get; }

    public event Action? LoginSucceeded;
    public event Action? ShakeRequested;

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;
        LoginCommand = new AsyncRelayCommand(LoginAsync);
    }

    public async Task LoginAsync(string password)
    {
        ErrorMessage = string.Empty;
        IsLoading = true;

        await Task.Delay(600);

        bool ok = await _authService.LoginAsync(Username, password);

        IsLoading = false;

        if (ok)
            LoginSucceeded?.Invoke();
        else
        {
            ErrorMessage = "Неверный логин или пароль";
            ShakeRequested?.Invoke();
        }
    }

    private async Task LoginAsync(object? _)
    {
        ErrorMessage = "Введите пароль через форму";
    }
}
