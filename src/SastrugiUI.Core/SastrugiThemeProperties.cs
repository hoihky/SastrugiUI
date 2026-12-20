using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.Core;

/// <summary>Attached properties for runtime theme overrides. Set <see cref="AccentOverride"/> on <see cref="Application"/>.</summary>
public static class SastrugiThemeProperties
{
  public static readonly AttachedProperty<Color?> AccentOverrideProperty =
      AvaloniaProperty.RegisterAttached<AvaloniaObject, Color?>("AccentOverride", typeof(SastrugiThemeProperties));

  public static readonly AttachedProperty<SastrugiDensity> DensityProperty =
      AvaloniaProperty.RegisterAttached<AvaloniaObject, SastrugiDensity>(
          "Density",
          typeof(SastrugiThemeProperties),
          defaultValue: SastrugiDensity.Comfortable);

  static SastrugiThemeProperties()
  {
      AccentOverrideProperty.Changed.AddClassHandler<AvaloniaObject>(OnAccentOverrideChanged);
      DensityProperty.Changed.AddClassHandler<AvaloniaObject>(OnDensityChanged);
  }

  public static Color? GetAccentOverride(AvaloniaObject element) =>
      element.GetValue(AccentOverrideProperty);

  public static void SetAccentOverride(AvaloniaObject element, Color? value) =>
      element.SetValue(AccentOverrideProperty, value);

  public static SastrugiDensity GetDensity(AvaloniaObject element) =>
      element.GetValue(DensityProperty);

  public static void SetDensity(AvaloniaObject element, SastrugiDensity value) =>
      element.SetValue(DensityProperty, value);

  private static void OnAccentOverrideChanged(AvaloniaObject sender, AvaloniaPropertyChangedEventArgs e)
  {
    if (sender is not IResourceHost host)
      return;

    SastrugiAccentOverrideApplicator.Apply(host, e.NewValue as Color?);
  }

  private static void OnDensityChanged(AvaloniaObject sender, AvaloniaPropertyChangedEventArgs e)
  {
    if (sender is not IResourceHost host)
      return;

    SastrugiDensityApplicator.Apply(host, e.NewValue is SastrugiDensity d ? d : SastrugiDensity.Comfortable);
  }
}
