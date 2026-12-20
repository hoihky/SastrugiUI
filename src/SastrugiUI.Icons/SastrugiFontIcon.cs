using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace SastrugiUI.Icons;

/// <summary>Icon from <see cref="SastrugiIconFont"/> at a fixed pixel size.</summary>
public class SastrugiFontIcon : TextBlock
{
    public static readonly StyledProperty<SastrugiIconKind> KindProperty =
        AvaloniaProperty.Register<SastrugiFontIcon, SastrugiIconKind>(nameof(Kind), SastrugiIconKind.None);

    public static readonly StyledProperty<SastrugiIconSize> SizeProperty =
        AvaloniaProperty.Register<SastrugiFontIcon, SastrugiIconSize>(nameof(Size), SastrugiIconSize.Medium);

    static SastrugiFontIcon()
    {
        FontFamilyProperty.OverrideDefaultValue<SastrugiFontIcon>(SastrugiIconFont.FamilyWithFallback);
        TextAlignmentProperty.OverrideDefaultValue<SastrugiFontIcon>(TextAlignment.Center);
        VerticalAlignmentProperty.OverrideDefaultValue<SastrugiFontIcon>(VerticalAlignment.Center);
    }

    public SastrugiFontIcon()
    {
        ApplyGlyph();
    }

    public SastrugiIconKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public SastrugiIconSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == KindProperty
            || change.Property == SizeProperty
            || change.Property == ForegroundProperty)
            ApplyGlyph();
    }

    private void ApplyGlyph()
    {
        Text = SastrugiIconFont.TryGetGlyph(Kind) ?? string.Empty;
        FontSize = SastrugiIconGlyphs.ToPixels(Size);
        Width = Height = FontSize;
    }
}
