namespace SastrugiUI.Theme;

/// <summary>
/// Avalonia style include URIs. Public brand is <b>Sastrugi</b>; default visual preset is Content-first dark.
/// </summary>
public static class SastrugiThemeUris
{
    /// <summary>Default Sastrugi theme include (<see cref="SastrugiUI.Themes.Sastrugi.SastrugiPresetIds.ContentFirstDark"/>).</summary>
    public const string Theme = "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiTheme.axaml";

    /// <summary>Preset plus <c>SastrugiUI.Data</c> control themes.</summary>
    public const string ThemeWithData = "avares://SastrugiUI.Data/Themes/SastrugiTheme.WithData.axaml";

    /// <summary>Content-first dark preset styles and resources.</summary>
    public const string ContentFirstDark =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ContentFirstDark/ContentFirstDark.axaml";

    /// <summary>ForgeEmber Studio / IDE chrome preset.</summary>
    public const string ForgeEmber =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ForgeEmber/ForgeEmber.axaml";

    /// <summary>Same as <see cref="Theme"/>.</summary>
    public const string PresetDark = Theme;

    /// <summary>Same as <see cref="Theme"/>.</summary>
    public const string Sastrugi = Theme;

    /// <summary>Legacy path; redirects to <see cref="Theme"/>.</summary>
    public const string SastrugiTheme = "avares://SastrugiUI.Themes.Sastrugi/Themes/Sastrugi/SastrugiTheme.axaml";

    /// <summary>Data controls only (grid, filter).</summary>
    public const string SastrugiData = "avares://SastrugiUI.Data/Themes/SastrugiDataTheme.axaml";

    /// <summary>Semantic tokens (requires a merged palette).</summary>
    public const string SastrugiTokens = "avares://SastrugiUI.Core/Themes/SastrugiTokens.axaml";

    /// <summary>Dark palette color slots (<c>Themes/SastrugiDark/</c>).</summary>
    public const string SastrugiPaletteDark =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Dark.axaml";

    /// <summary>Obsolete path; redirects to <see cref="SastrugiPaletteDark"/>.</summary>
    public const string SastrugiPaletteDarkLegacy =
        "avares://SastrugiUI.Themes.Sastrugi/Themes/Sastrugi/SastrugiPalette.Dark.axaml";
}
