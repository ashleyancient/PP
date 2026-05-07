using LicenseVault.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace LicenseVault.Views.Pages;

public partial class AnalyticsPage : Page
{
    private AnalyticsViewModel _vm;

    public AnalyticsPage()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<AnalyticsViewModel>();
        DataContext = _vm;
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
    }
}
