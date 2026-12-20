using Avalonia.Media;

namespace SastrugiUI.Core.Theming;

/// <summary>Runtime configuration for <see cref="SastrugiTheme"/> (accent, optional extensions).</summary>
public sealed class SastrugiThemeOptions
{
  /// <summary>Default options (preset only; accent from palette).</summary>
  public static SastrugiThemeOptions Default { get; } = new();

  /// <summary>When set, overrides semantic accent brushes on the target <see cref="Avalonia.Application"/>.</summary>
  public Color? AccentColor { get; init; }

  /// <summary>Comfortable (default) or compact control metrics.</summary>
  public SastrugiDensity Density { get; init; } = SastrugiDensity.Comfortable;

  /// <summary>
  /// When true, callers should also include the data-controls theme
  /// (<c>SastrugiThemeUris.Data</c> / <c>SastrugiDataTheme.axaml</c>). Not merged automatically from the preset package.
  /// </summary>
  public bool IncludeDataControlsTheme { get; init; }
}
