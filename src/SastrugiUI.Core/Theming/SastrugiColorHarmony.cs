using Avalonia.Media;

namespace SastrugiUI.Core.Theming;

internal static class SastrugiColorHarmony
{
  /// <summary>Darken RGB channels toward black (matches legacy accent-pressed tuning).</summary>
  public static Color Darken(Color color, double amount)
  {
    amount = Math.Clamp(amount, 0, 1);
    var factor = 1 - amount;
    return Color.FromArgb(
        color.A,
        (byte)Math.Clamp(color.R * factor, 0, 255),
        (byte)Math.Clamp(color.G * factor, 0, 255),
        (byte)Math.Clamp(color.B * factor, 0, 255));
  }

  /// <summary>Accent selection tint (see SastrugiPaletteSelectedTint).</summary>
  public static Color AccentSelectionTint(Color accent) =>
        Color.FromArgb(0x3A, accent.R, accent.G, accent.B);

  /// <summary>Accent selection border (see SastrugiPaletteSelectedBorder).</summary>
  public static Color AccentSelectionBorder(Color accent) =>
        Color.FromArgb(0x66, accent.R, accent.G, accent.B);
}
