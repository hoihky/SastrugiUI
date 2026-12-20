using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Samples.ThemeBuilderApp.Services;

public sealed class ThemeConfigurator : IThemeConfigurator
{
    public void ApplyVariant(string variantName)
    {
        if (Application.Current is not Application app)
            return;

        app.RequestedThemeVariant = variantName switch
        {
            "Light" => ThemeVariant.Light,
            "HighContrast" => SastrugiThemeVariants.HighContrast,
            _ => ThemeVariant.Dark,
        };
    }

    public void ApplyDensity(string densityName)
    {
        if (Application.Current is not Application app)
            return;

        var density = densityName == "Compact"
            ? SastrugiDensity.Compact
            : SastrugiDensity.Comfortable;

        SastrugiThemeProperties.SetDensity(app, density);
        SastrugiTheme.Apply(app, new SastrugiThemeOptions
        {
            AccentColor = SastrugiThemeProperties.GetAccentOverride(app),
            Density = density,
        });
    }

    public void ApplyAccent(string hexColor)
    {
        if (Application.Current is not Application app)
            return;

        if (!Color.TryParse(hexColor, out var color))
            return;

        SastrugiThemeProperties.SetAccentOverride(app, color);
        SastrugiTheme.Apply(app, new SastrugiThemeOptions
        {
            AccentColor = color,
            Density = SastrugiThemeProperties.GetDensity(app),
        });
    }
}
