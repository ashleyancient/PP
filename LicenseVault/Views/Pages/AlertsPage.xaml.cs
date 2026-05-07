using LicenseVault.ViewModels;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace LicenseVault.Views.Pages;

public partial class AlertsPage : Page
{
    private AlertsViewModel _vm;
    private readonly ISnackbarMessageQueue _queue;
    private readonly Func<Task>? _onRefresh;

    public AlertsPage(ISnackbarMessageQueue queue, Func<Task>? onRefresh = null)
    {
        InitializeComponent();
        _queue = queue;
        _onRefresh = onRefresh;
        _vm = App.Services.GetRequiredService<AlertsViewModel>();
        DataContext = _vm;

        _vm.ShowToast += msg =>
        {
            _queue.Enqueue(msg);
            _onRefresh?.Invoke();
        };
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
        _onRefresh?.Invoke();
    }

    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string filter)
            _vm.SelectedFilter = filter;
    }
}
