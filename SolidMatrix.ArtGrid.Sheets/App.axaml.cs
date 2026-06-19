using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Microsoft.Extensions.DependencyInjection;
using SolidMatrix.ArtGrid.Common;

namespace SolidMatrix.ArtGrid.Sheets;

public sealed partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void OnFrameworkInitializationCompleted()
    {
        NetVips.NetVips.Init();

        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = Services.GetRequiredService<LayoutWindow>();
            window.Width = 1024;
            window.Height = 768;
            window.Title = Strings.AppTitle;

            var iconUri = new Uri("avares://SolidMatrix.ArtGrid.Sheets/Assets/ag-sheets-logo.ico");
            if (AssetLoader.Exists(iconUri))
            {
                using var stream = AssetLoader.Open(iconUri);
                window.Icon = new WindowIcon(stream);
            }

            window.NavigateTo(new SheetsView());
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => (Services as IDisposable)?.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLayout();
        services.AddSingleton<SheetsViewModel>();
    }
}
