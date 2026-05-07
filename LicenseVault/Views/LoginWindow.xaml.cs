using LicenseVault.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace LicenseVault.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        if (DataContext is LoginViewModel vm)
        {
            vm.LoginSucceeded += OnLoginSucceeded;
            vm.ShakeRequested += OnShakeRequested;
        }

        UsernameBox.Focus();
    }

    private void OnLoginSucceeded()
    {
        var mainWindow = new MainWindow();
        Application.Current.MainWindow = mainWindow;
        mainWindow.Show();
        Close();
    }

    private void OnShakeRequested()
    {
        var sb = (Storyboard)Resources["ShakeStoryboard"];
        sb.Begin(this, true);
    }

    private async void OnLoginClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            await vm.LoginAsync(PasswordBox.Password);
    }

    private async void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is LoginViewModel vm)
            await vm.LoginAsync(PasswordBox.Password);
    }
}
