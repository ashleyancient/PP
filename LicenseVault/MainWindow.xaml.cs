using LicenseVault.ViewModels;
using LicenseVault.Views.Pages;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;

namespace LicenseVault;

public partial class MainWindow : Window
{
    private MainViewModel _vm = null!;
    private DashboardPage? _dashboardPage;
    private SoftwarePage? _softwarePage;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override async void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        _vm = App.Services.GetRequiredService<MainViewModel>();
        DataContext = _vm;

        NavUsers.Visibility = _vm.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        await _vm.InitializeAsync();

        NavigateTo("dashboard");
    }

    private void NavigateTo(string page)
    {
        switch (page)
        {
            case "dashboard":
                _vm.CurrentPageTitle = "Панель управления";
                _dashboardPage ??= new DashboardPage();
                MainFrame.Navigate(_dashboardPage);
                break;
            case "software":
                _vm.CurrentPageTitle = "Реестр программного обеспечения";
                _softwarePage ??= new SoftwarePage();
                MainFrame.Navigate(_softwarePage);
                break;
            case "installations":
                _vm.CurrentPageTitle = "Установки";
                MainFrame.Navigate(new InstallationsPage());
                break;
            case "analytics":
                _vm.CurrentPageTitle = "Аналитика";
                MainFrame.Navigate(new AnalyticsPage());
                break;
            case "alerts":
                _vm.CurrentPageTitle = "Центр уведомлений";
                MainFrame.Navigate(new AlertsPage(MainSnackbar.MessageQueue!,
                    async () => await _vm.RefreshAlertCountAsync()));
                break;
            case "users":
                _vm.CurrentPageTitle = "Управление пользователями";
                MainFrame.Navigate(new UsersPage(MainSnackbar.MessageQueue!));
                break;
        }

        SetActiveNav(page);
    }

    private void SetActiveNav(string active)
    {
        var buttons = new[] { NavDashboard, NavSoftware, NavInstallations, NavAnalytics, NavAlerts, NavUsers };
        var pages   = new[] { "dashboard", "software", "installations", "analytics", "alerts", "users" };

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Background = pages[i] == active
                ? System.Windows.Media.Brushes.Transparent
                : System.Windows.Media.Brushes.Transparent;

            buttons[i].Opacity = pages[i] == active ? 1.0 : 0.65;
        }
    }

    public void ShowToast(string message) =>
        MainSnackbar.MessageQueue?.Enqueue(message);

    public void UpdateStatusBar(string text) =>
        RecordsText.Text = text;

    private void NavDashboard_Click(object sender, RoutedEventArgs e) => NavigateTo("dashboard");
    private void NavSoftware_Click(object sender, RoutedEventArgs e) => NavigateTo("software");
    private void NavInstallations_Click(object sender, RoutedEventArgs e) => NavigateTo("installations");
    private void NavAnalytics_Click(object sender, RoutedEventArgs e) => NavigateTo("analytics");
    private void NavAlerts_Click(object sender, RoutedEventArgs e) => NavigateTo("alerts");
    private void NavUsers_Click(object sender, RoutedEventArgs e) => NavigateTo("users");

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
        {
            NavigateTo("software");
            _softwarePage?.TriggerAddSoftware();
        }
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            NavigateTo("software");
        if (e.Key == Key.Escape)
        {
            if (_softwarePage?.DataContext is SoftwareListViewModel svm)
                svm.SelectedSoftware = null;
        }
    }
}
