using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Demo.Mobile.Views;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Demo.Mobile;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        SastrugiTheme.Apply(this, new SastrugiThemeOptions
        {
            AccentColor = SastrugiThemeProperties.GetAccentOverride(this),
            Density = SastrugiThemeProperties.GetDensity(this),
        });

        if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
            singleView.MainView = new MobileAppView();

        base.OnFrameworkInitializationCompleted();
    }
}
