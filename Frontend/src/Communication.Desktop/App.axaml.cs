using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using Communication.Desktop.ViewModels;
using Communication.Desktop.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Communication.Desktop;

public partial class App : Application
{
    private ServiceProvider? services;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var environment = Environment.GetEnvironmentVariable("ASTRA_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables("ASTRA_")
                .Build();
            if (!Uri.TryCreate(configuration["Api:BaseUrl"], UriKind.Absolute, out var baseUrl)
                || (baseUrl.Scheme != Uri.UriSchemeHttp && baseUrl.Scheme != Uri.UriSchemeHttps))
                throw new InvalidOperationException("Configure Api:BaseUrl com uma URL HTTP ou HTTPS válida.");
            var collection = new ServiceCollection();
            collection.AddSingleton<NavigationService>();
            collection.AddSingleton<SessionService>();
            collection.AddTransient<AuthViewModel>();
            collection.AddSingleton(provider => new MainViewModel(
                provider.GetRequiredService<NavigationService>(),
                provider.GetRequiredService<AuthViewModel>(),
                provider.GetRequiredService<SessionService>(),
                provider.GetRequiredService<ApiClient>(),
                string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase)));
            collection.AddHttpClient<ApiClient>(client =>
            {
                client.BaseAddress = baseUrl;
                client.Timeout = TimeSpan.FromSeconds(15);
            });
            services = collection.BuildServiceProvider();
            desktop.MainWindow = new MainWindow { DataContext = services.GetRequiredService<MainViewModel>() };
            desktop.Exit += (_, _) => services.Dispose();
        }
        base.OnFrameworkInitializationCompleted();
    }
}


