using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using JamSpace.Admin.Services;
using JamSpace.Admin.ViewModels;

namespace JamSpace.Admin;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddHttpClient<JamSpaceApiClient>(client => 
                {
                    // Matches the port in JamSpace.Api/Properties/launchSettings.json
                    client.BaseAddress = new Uri("http://localhost:5280/api/");
                });

                services.AddSingleton<MaterialDesignThemes.Wpf.ISnackbarMessageQueue, MaterialDesignThemes.Wpf.SnackbarMessageQueue>();
                services.AddTransient<BookingViewModel>();
                services.AddTransient<MasterFilesViewModel>();
                services.AddTransient<CalendarViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        await AppHost!.StartAsync();

        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();
        base.OnExit(e);
    }
}
