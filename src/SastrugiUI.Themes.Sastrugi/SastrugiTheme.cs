using Avalonia;
using Avalonia.Controls;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.Themes.Sastrugi;

/// <summary>Sastrugi theme preset API: include URI and optional <see cref="SastrugiThemeOptions"/> application.</summary>
public static class SastrugiTheme
{
  /// <summary>Single XAML include for the default Sastrugi theme (<see cref="SastrugiPresetIds.ContentFirstDark"/> preset).</summary>
  public const string IncludeUri = "avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiTheme.axaml";

  /// <summary>
  /// Applies <paramref name="options"/> to <paramref name="application"/> (e.g. accent override, density).
  /// Styles must still be loaded via <see cref="IncludeUri"/> in XAML or <see cref="SastrugiThemeUris.Theme"/>.
  /// Call <c>SastrugiUI.Fonts.SastrugiFonts.Configure</c> on <c>AppBuilder</c> before startup to load Inter + Noto Sans SC.
  /// </summary>
  public static void Apply(Application application, SastrugiThemeOptions? options = null)
  {
    options ??= SastrugiThemeOptions.Default;

    if (options.AccentColor is { } accent)
      SastrugiThemeProperties.SetAccentOverride(application, accent);
    else
      SastrugiThemeProperties.SetAccentOverride(application, null);

    SastrugiThemeProperties.SetDensity(application, options.Density);
  }
}
