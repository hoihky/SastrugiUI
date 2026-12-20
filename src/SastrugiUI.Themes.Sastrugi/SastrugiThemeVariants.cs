using Avalonia.Styling;

namespace SastrugiUI.Themes.Sastrugi;

/// <summary>Custom <see cref="ThemeVariant"/> keys used by Sastrugi theme dictionaries.</summary>
public static class SastrugiThemeVariants
{
    /// <summary>WCAG-oriented high-contrast palette (<c>x:Key="HighContrast"</c> in <c>SastrugiResources.Themed.axaml</c>).</summary>
    public static readonly ThemeVariant HighContrast = new("HighContrast", ThemeVariant.Dark);
}
