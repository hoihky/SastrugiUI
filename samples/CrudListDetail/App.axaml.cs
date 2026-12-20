using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Samples.CrudListDetail.Composition;
using SastrugiUI.Samples.CrudListDetail.Services;
using SastrugiUI.Samples.CrudListDetail.ViewModels;
using SastrugiUI.Samples.CrudListDetail.Views;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Samples.CrudListDetail;

public partial class App : Application
{
    private ServiceProvider? serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        SastrugiTheme.Apply(this, new SastrugiThemeOptions
        {
            AccentColor = SastrugiThemeProperties.GetAccentOverride(this),
            Density = SastrugiThemeProperties.GetDensity(this),
        });

        var services = new ServiceCollection();
        services.AddCrudListDetailServices();
        serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var shellViewModel = serviceProvider.GetRequiredService<ShellViewModel>();
            var snackbarHost = serviceProvider.GetRequiredService<ISnackbarHostAccessor>();

            var window = new ShellWindow
            {
                DataContext = shellViewModel,
            };

            snackbarHost.Attach(window.SnackbarHost);
            shellViewModel.Initialize();
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
