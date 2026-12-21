namespace SastrugiUI.Themes.Sastrugi;

using SastrugiUI.Core.Theming;

/// <summary>Resource URIs for built-in Sastrugi theme presets.</summary>
public static class SastrugiPresetUris
{
    /// <summary>
    /// Default public theme include. Loads <see cref="ContentFirstDark"/> preset.
    /// Set <see cref="Avalonia.Application.RequestedThemeVariant"/> to
    /// <c>Dark</c>, <c>Light</c>, or <c>HighContrast</c> for palette + brush sets.
    /// </summary>
    public const string Theme = SastrugiTheme.IncludeUri;

    /// <summary>Content-first dark control primitives and resources (<see cref="SastrugiPresetIds.ContentFirstDark"/>).</summary>
    public const string ContentFirstDark =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ContentFirstDark/ContentFirstDark.axaml";

    /// <summary>Studio / IDE chrome preset (<see cref="SastrugiPresetIds.ForgeEmber"/>).</summary>
    public const string ForgeEmber =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ForgeEmber/ForgeEmber.axaml";

    /// <summary>Obsolete; use <see cref="Theme"/> or <see cref="ContentFirstDark"/>.</summary>
    public const string Dark = Theme;
}
