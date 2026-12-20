using Avalonia;
using SastrugiUI.Fonts;
using System;

namespace SastrugiUI.Samples.ThemeBuilderApp;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .ConfigureSastrugiFonts()
            .LogToTrace();
}
