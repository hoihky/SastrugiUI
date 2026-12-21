using Avalonia;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.Demo.Services;

/// <summary>Swaps ContentFirstDark / ForgeEmber style includes at runtime in the demo gallery.</summary>
public static class DemoThemePresetApplier
{
    public const string DataThemeUri = "avares://SastrugiUI.Data/Themes/SastrugiDataTheme.axaml";

    private static readonly Uri BaseUri = new("avares://SastrugiUI.Demo/");

    private static string _currentPresetId = SastrugiPresetIds.ContentFirstDark;

    public static string CurrentPresetId => _currentPresetId;

    public static void Apply(Application app, string presetId)
    {
        var uri = ResolvePresetUri(presetId);
        RemoveSastrugiStyleIncludes(app);

        app.Styles.Add(new StyleInclude(BaseUri) { Source = new Uri(uri) });
        app.Styles.Add(new StyleInclude(BaseUri) { Source = new Uri(DataThemeUri) });

        _currentPresetId = presetId == SastrugiPresetIds.ForgeEmber
            ? SastrugiPresetIds.ForgeEmber
            : SastrugiPresetIds.ContentFirstDark;

        if (_currentPresetId == SastrugiPresetIds.ForgeEmber)
        {
            app.RequestedThemeVariant = ThemeVariant.Dark;
            SastrugiThemeProperties.SetAccentOverride(app, null);
            SastrugiThemeProperties.SetDensity(app, SastrugiDensity.Compact);
            SastrugiTheme.Apply(app, new SastrugiThemeOptions
            {
                AccentColor = null,
                Density = SastrugiDensity.Compact,
            });
        }
        else
        {
            SastrugiTheme.Apply(app, new SastrugiThemeOptions
            {
                AccentColor = SastrugiThemeProperties.GetAccentOverride(app),
                Density = SastrugiThemeProperties.GetDensity(app),
            });
        }
    }

    public static string ResolvePresetUri(string presetId) =>
        presetId == SastrugiPresetIds.ForgeEmber
            ? SastrugiPresetUris.ForgeEmber
            : SastrugiPresetUris.ContentFirstDark;

    private static void RemoveSastrugiStyleIncludes(Application app)
    {
        for (var i = app.Styles.Count - 1; i >= 0; i--)
        {
            if (app.Styles[i] is not StyleInclude include)
                continue;

            var source = include.Source?.ToString() ?? string.Empty;
            if (IsSastrugiThemeSource(source))
                app.Styles.RemoveAt(i);
        }
    }

    private static bool IsSastrugiThemeSource(string source) =>
        source.Contains("SastrugiUI.Themes.Sastrugi", StringComparison.Ordinal)
        || source.Contains("SastrugiTheme.WithData", StringComparison.Ordinal)
        || source.Contains("SastrugiDataTheme", StringComparison.Ordinal)
        || source.Contains("/Presets/", StringComparison.Ordinal);
}
