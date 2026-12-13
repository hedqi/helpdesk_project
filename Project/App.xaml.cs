using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Project.Data;
using Project.Services;
using Project.ViewModels;
using Project.Views;
using System.Windows;

namespace Project;

public partial class App : Application
{
    public static IHost? HostInstance { get; private set; }

    private IServiceScope? _applicationScope;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            HostInstance = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddUserSecrets<App>(
                        optional: true);
                })
                .ConfigureServices((context, services) =>
                {
                    var connectionString =
                        context.Configuration.GetConnectionString("pgDefault");

                    if (string.IsNullOrWhiteSpace(connectionString))
                    {
                        throw new InvalidOperationException(
                            "Строка подключения PostgreSQL не найдена. " +
                            "Проверьте настройки User Secrets.");
                    }

                    // Доступ к данным: DbContext и реализации репозиториев.
                    services.AddDataAccess(connectionString);

                    // Бизнес-логика.
                    services.AddSingleton<SlaCalculator>();
                    services.AddSingleton<StatusTransitionValidator>();
                    services.AddSingleton<IClock, SystemClock>();

                    services.AddScoped<TicketService>();

                    // UI и ViewModel.
                    services.AddScoped<MainViewModel>();
                    services.AddScoped<MainWindow>();
                    services.AddScoped<TicketEditorViewModel>();
                    services.AddScoped<StatusChangeViewModel>();
                    services.AddScoped<TicketCommentsViewModel>();
                })
                .Build();

            await HostInstance.StartAsync();

            _applicationScope = HostInstance.Services.CreateScope();

            var mainViewModel =
                _applicationScope.ServiceProvider
                    .GetRequiredService<MainViewModel>();

            await mainViewModel.InitializeAsync();

            var mainWindow =
                _applicationScope.ServiceProvider
                    .GetRequiredService<MainWindow>();

            MainWindow = mainWindow;
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка запуска приложения:\n{ex.Message}",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        _applicationScope?.Dispose();

        if (HostInstance is not null)
        {
            await HostInstance.StopAsync();
            HostInstance.Dispose();
        }

        base.OnExit(e);
    }
}
