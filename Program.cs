using System;
using System.IO;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Postgresql_E1.ViewModels;

namespace Postgresql_E1;

sealed class Program
{
    public static IServiceProvider? Services { get; private set; }

    [STAThread]
    public static void Main(string[] args)
    {
        var serviceCollection = new ServiceCollection();
        WireUpServices(serviceCollection);
        using var provider = serviceCollection.BuildServiceProvider();
        Services = provider;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    private static void WireUpServices(IServiceCollection services)
    {
        var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
        var dbPort = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
        var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "net_psql";
        var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "user_net";
        var dbPass = Environment.GetEnvironmentVariable("DB_PASS") ?? "R3y89426";

        var connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass}";

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddTransient<MainWindowViewModel>();
    }
}
