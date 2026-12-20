using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using SastrugiUI.Themes.Sastrugi;

[assembly: AvaloniaTestApplication(typeof(SastrugiUI.HeadlessTests.SastrugiHeadlessTestApp))]

namespace SastrugiUI.HeadlessTests;

/// <summary>Minimal Avalonia application that loads the Sastrugi theme for headless UI tests.</summary>
public sealed class SastrugiHeadlessTestApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new StyleInclude(new Uri(SastrugiTheme.IncludeUri)));
        SastrugiTheme.Apply(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new Window();

        base.OnFrameworkInitializationCompleted();
    }
}
