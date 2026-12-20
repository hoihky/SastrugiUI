using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using PathShape = Avalonia.Controls.Shapes.Path;

namespace SastrugiUI.Icons;

/// <summary>Renders a <see cref="SastrugiIconKind"/> at 16, 20, or 24 px.</summary>
public class SastrugiIcon : Viewbox
{
    public static readonly StyledProperty<SastrugiIconKind> KindProperty =
        AvaloniaProperty.Register<SastrugiIcon, SastrugiIconKind>(nameof(Kind), SastrugiIconKind.None);

    public static readonly StyledProperty<SastrugiIconSize> SizeProperty =
        AvaloniaProperty.Register<SastrugiIcon, SastrugiIconSize>(nameof(Size), SastrugiIconSize.Medium);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<SastrugiIcon>();

    private readonly PathShape _path = new()
    {
        Stretch = Stretch.Fill,
    };

    static SastrugiIcon()
    {
        StretchProperty.OverrideDefaultValue<SastrugiIcon>(Stretch.Uniform);
    }

    public SastrugiIcon()
    {
        Child = _path;
        ApplyIcon();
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

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == KindProperty
            || change.Property == SizeProperty
            || change.Property == ForegroundProperty)
            ApplyIcon();
    }

    private void ApplyIcon()
    {
        _path.Data = SastrugiIconGlyphs.TryGetGeometry(Kind);
        _path.Fill = Foreground;
        _path.Width = _path.Height = 24;
        _path.IsVisible = _path.Data is not null;

        var px = SastrugiIconGlyphs.ToPixels(Size);
        Width = Height = px;
    }
}
