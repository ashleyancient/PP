using LicenseVault.Data;
using LicenseVault.Data.Repositories;
using LicenseVault.Services;
using LicenseVault.ViewModels;
using LicenseVault.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace LicenseVault;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ThemeHelper.ApplyInitialTheme();

        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        await InitializeDatabaseAsync();

        var loginWindow = new LoginWindow
        {
            DataContext = Services.GetRequiredService<LoginViewModel>()
        };
        loginWindow.Show();
    }

    private static void ConfigureServices(ServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=LicenseVaultDB;Trusted_Connection=True;MultipleActiveResultSets=True;",
                b => b.EnableRetryOnFailure(3)
            ), ServiceLifetime.Transient);

        services.AddTransient<ISoftwareRepository, SoftwareRepository>();
        services.AddTransient<IInstallationRepository, InstallationRepository>();
        services.AddTransient<IAlertRepository, AlertRepository>();
        services.AddTransient<IUserRepository, UserRepository>();

        services.AddSingleton<AuthService>();
        services.AddTransient<AlertService>();
        services.AddTransient<ExportService>();
        services.AddSingleton<NavigationService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<SoftwareListViewModel>();
        services.AddTransient<InstallationsViewModel>();
        services.AddTransient<AnalyticsViewModel>();
        services.AddTransient<AlertsViewModel>();
        services.AddTransient<UsersViewModel>();
    }

    private static async Task InitializeDatabaseAsync()
    {
        try
        {
            using var scope = Services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await DatabaseSeeder.SeedAsync(ctx);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка инициализации базы данных:\n{ex.Message}\n\nУбедитесь, что SQL Server LocalDB установлен.",
                "Ошибка базы данных",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Current.Shutdown();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Services?.Dispose();
        base.OnExit(e);
    }
}
