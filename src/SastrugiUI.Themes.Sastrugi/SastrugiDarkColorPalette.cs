namespace SastrugiUI.Themes.Sastrugi;

using Avalonia.Styling;
using SastrugiUI.Core.Theming;

/// <summary>Dark color palette for the default <see cref="SastrugiPresetUris.ContentFirstDark"/> preset.</summary>
public sealed class SastrugiDarkColorPalette : ISastrugiColorPalette
{
    public static SastrugiDarkColorPalette Instance { get; } = new();

    public string ResourceUri => SastrugiPaletteUris.Dark;
}

/// <summary>Light palette for <see cref="ThemeVariant.Light"/>.</summary>
public sealed class SastrugiLightColorPalette : ISastrugiColorPalette
{
    public static SastrugiLightColorPalette Instance { get; } = new();

    public string ResourceUri => SastrugiPaletteUris.Light;
}

/// <summary>High-contrast palette for <see cref="SastrugiThemeVariants.HighContrast"/>.</summary>
public sealed class SastrugiHighContrastColorPalette : ISastrugiColorPalette
{
    public static SastrugiHighContrastColorPalette Instance { get; } = new();

    public string ResourceUri => SastrugiPaletteUris.HighContrast;
}

/// <summary>Resource URIs for Sastrugi theme palettes under <c>Themes/SastrugiDark/</c>.</summary>
public static class SastrugiPaletteUris
{
    public const string Dark = "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Dark.axaml";
    public const string Light = "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Light.axaml";
    public const string HighContrast = "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.HighContrast.axaml";

    /// <summary>Obsolete path; redirects to <see cref="Dark"/>.</summary>
    public const string LegacyDark = "avares://SastrugiUI.Themes.Sastrugi/Themes/Sastrugi/SastrugiPalette.Dark.axaml";
}
