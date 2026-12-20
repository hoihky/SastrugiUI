using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Demo;

public partial class App : Application
{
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

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}