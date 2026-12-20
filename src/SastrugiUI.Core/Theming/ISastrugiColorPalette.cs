namespace SastrugiUI.Core.Theming;

/// <summary>
/// Contract for a swappable color palette (Strategy pattern: dark, light, high-contrast presets).
/// Implementations are XAML resource dictionaries keyed by <see cref="SastrugiPaletteKeys"/>.
/// </summary>
public interface ISastrugiColorPalette
{
    /// <summary>Resource include URI loaded before <see cref="SastrugiTokenUris.Tokens"/>.</summary>
    string ResourceUri { get; }
}
