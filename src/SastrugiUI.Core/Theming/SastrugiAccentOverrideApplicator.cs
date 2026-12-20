using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace SastrugiUI.Core.Theming;

internal static class SastrugiAccentOverrideApplicator
{
  private static readonly string[] PaletteKeys =
  [
      SastrugiPaletteKeys.Accent,
      SastrugiPaletteKeys.AccentPressed,
      SastrugiPaletteKeys.SelectedTint,
      SastrugiPaletteKeys.SelectedBorder,
  ];

  private static readonly string[] BrushKeys =
  [
      SastrugiTokenKeys.Brush.Accent,
      SastrugiTokenKeys.Brush.AccentPressed,
      SastrugiTokenKeys.Brush.SelectedTint,
      SastrugiTokenKeys.Brush.SelectedBorder,
      SastrugiResourceKeys.SpotifyAccentGreen,
      "SpotifyAccentGreenDarkBrush",
  ];

  public static void Apply(IResourceHost host, Color? accent)
  {
    var dictionary = ResolveDictionary(host);
    if (dictionary is null)
      return;

    if (accent is null)
    {
      ClearOverrides(dictionary);
      return;
    }

    var pressed = SastrugiColorHarmony.Darken(accent.Value, 0.06);
    var selection = SastrugiColorHarmony.AccentSelectionTint(accent.Value);
    var selectionBorder = SastrugiColorHarmony.AccentSelectionBorder(accent.Value);

    dictionary[SastrugiPaletteKeys.Accent] = accent.Value;
    dictionary[SastrugiPaletteKeys.AccentPressed] = pressed;
    dictionary[SastrugiPaletteKeys.SelectedTint] = selection;
    dictionary[SastrugiPaletteKeys.SelectedBorder] = selectionBorder;

    dictionary[SastrugiTokenKeys.Brush.Accent] = new SolidColorBrush(accent.Value);
    dictionary[SastrugiTokenKeys.Brush.AccentPressed] = new SolidColorBrush(pressed);
    dictionary[SastrugiTokenKeys.Brush.SelectedTint] = new SolidColorBrush(selection);
    dictionary[SastrugiTokenKeys.Brush.SelectedBorder] = new SolidColorBrush(selectionBorder);

    dictionary[SastrugiResourceKeys.SpotifyAccentGreen] = new SolidColorBrush(accent.Value);
    dictionary["SpotifyAccentGreenDarkBrush"] = new SolidColorBrush(pressed);
    dictionary["SpotifySelectedTintBrush"] = new SolidColorBrush(selection);
  }

  private static IResourceDictionary? ResolveDictionary(IResourceHost host) =>
      host is Application app ? app.Resources : null;

  private static void ClearOverrides(IResourceDictionary dictionary)
  {
    foreach (var key in PaletteKeys)
      dictionary.Remove(key);

    foreach (var key in BrushKeys)
      dictionary.Remove(key);

    dictionary.Remove("SpotifySelectedTintBrush");
  }
}
