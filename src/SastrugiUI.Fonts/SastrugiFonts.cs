using Avalonia;
using Avalonia.Media.Fonts;

namespace SastrugiUI.Fonts;

/// <summary>Registers Inter and embedded Noto Sans SC for Sastrugi UI.</summary>
public static class SastrugiFonts
{
    /// <summary>
    /// Call from <c>AppBuilder</c> (e.g. <c>Program.BuildAvaloniaApp()</c>) before the app starts.
    /// </summary>
    public static AppBuilder ConfigureSastrugiFonts(this AppBuilder builder) =>
        builder
            .WithInterFont()
            .ConfigureFonts(fontManager => fontManager.AddFontCollection(new SastrugiNotoFontCollection()));
}
