using LicenseVault.Models;
using LicenseVault.ViewModels;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace LicenseVault.Views.Pages;

public partial class UsersPage : Page
{
    private UsersViewModel _vm;
    private readonly ISnackbarMessageQueue _queue;

    public UsersPage(ISnackbarMessageQueue queue)
    {
        InitializeComponent();
        _queue = queue;
        _vm = App.Services.GetRequiredService<UsersViewModel>();
        DataContext = _vm;
        _vm.ShowToast += msg => _queue.Enqueue(msg);
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
    }

    private async void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is User user)
        {
            var dialog = new ChangePasswordDialog();
            var result = await DialogHost.Show(dialog, "RootDialog");
            if (result is string newPass && !string.IsNullOrWhiteSpace(newPass))
                await _vm.ChangePasswordAsync(user, newPass);
        }
    }
}
