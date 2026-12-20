using Microsoft.Extensions.DependencyInjection;
using SastrugiUI.Samples.ThemeBuilderApp.Services;
using SastrugiUI.Samples.ThemeBuilderApp.ViewModels;

namespace SastrugiUI.Samples.ThemeBuilderApp.Composition;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddThemeBuilderServices(this IServiceCollection services)
    {
        services.AddSingleton<IThemeConfigurator, ThemeConfigurator>();
        services.AddTransient<MainViewModel>();
        return services;
    }
}
