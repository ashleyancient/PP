using LicenseVault.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace LicenseVault.Views.Pages;

public partial class InstallationsPage : Page
{
    private InstallationsViewModel _vm;

    public InstallationsPage()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<InstallationsViewModel>();
        DataContext = _vm;
        _vm.ShowToast += msg =>
        {
            if (Window.GetWindow(this) is MainWindow main)
                main.ShowToast(msg);
        };
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
    }
}
