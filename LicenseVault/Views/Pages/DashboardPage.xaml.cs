using LicenseVault.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace LicenseVault.Views.Pages;

public partial class DashboardPage : Page
{
    private DashboardViewModel _vm;

    public DashboardPage()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<DashboardViewModel>();
        DataContext = _vm;
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
    }
}
