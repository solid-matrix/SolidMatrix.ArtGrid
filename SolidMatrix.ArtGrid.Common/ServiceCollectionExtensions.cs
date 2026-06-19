using Microsoft.Extensions.DependencyInjection;

namespace SolidMatrix.ArtGrid.Common;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLayout(this IServiceCollection services)
    {
        services.AddSingleton<LayoutViewModel>();
        services.AddSingleton<LayoutWindow>();
        services.AddSingleton<IFilePickerService, AvaloniaFilePickerService>();
        return services;
    }
}