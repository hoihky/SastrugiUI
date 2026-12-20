using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Samples.ThemeBuilderApp.Composition;
using SastrugiUI.Samples.ThemeBuilderApp.ViewModels;
using SastrugiUI.Samples.ThemeBuilderApp.Views;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Samples.ThemeBuilderApp;

public partial class App : Application
{
    private ServiceProvider? serviceProvider;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        SastrugiTheme.Apply(this, new SastrugiThemeOptions
        {
            AccentColor = SastrugiThemeProperties.GetAccentOverride(this),
            Density = SastrugiThemeProperties.GetDensity(this),
        });

        var services = new ServiceCollection();
        services.AddThemeBuilderServices();
        serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
