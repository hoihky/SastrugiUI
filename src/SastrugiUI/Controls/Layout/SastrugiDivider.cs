using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace SastrugiUI.Controls;

/// <summary>Themed divider with optional label.</summary>
[PseudoClasses("horizontal", "vertical")]
public class SastrugiDivider : TemplatedControl
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<SastrugiDivider, string?>(nameof(Text));

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<SastrugiDivider, Orientation>(nameof(Orientation), Orientation.Horizontal);

    static SastrugiDivider()
    {
        OrientationProperty.Changed.AddClassHandler<SastrugiDivider>((divider, e) =>
            divider.SyncOrientation((Orientation)e.NewValue!));
    }

    public SastrugiDivider()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-divider");
        SyncOrientation(Orientation.Horizontal);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    private void SyncOrientation(Orientation orientation)
    {
        PseudoClasses.Set(":horizontal", orientation == Orientation.Horizontal);
        PseudoClasses.Set(":vertical", orientation == Orientation.Vertical);
    }
}
