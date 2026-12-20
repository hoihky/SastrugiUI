using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SastrugiUI.Controls;

/// <summary>
/// Uniform grid that updates <see cref="UniformGrid.Columns"/> from control width and
/// <see cref="SastrugiGridBreakpoint"/>.
/// </summary>
public class SastrugiResponsiveGrid : UniformGrid
{
    public static readonly StyledProperty<SastrugiResponsiveColumnProfile?> ColumnProfileProperty =
        AvaloniaProperty.Register<SastrugiResponsiveGrid, SastrugiResponsiveColumnProfile?>(nameof(ColumnProfile));

    public SastrugiResponsiveGrid()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-responsive-grid");
        ColumnSpacing = 16;
        RowSpacing = 16;
    }

    public SastrugiResponsiveColumnProfile? ColumnProfile
    {
        get => GetValue(ColumnProfileProperty);
        set => SetValue(ColumnProfileProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateColumns(Bounds.Width);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == BoundsProperty)
            UpdateColumns(Bounds.Width);
        else if (change.Property == ColumnProfileProperty)
            UpdateColumns(Bounds.Width);
    }

    private void UpdateColumns(double width)
    {
        if (width <= 0)
            return;

        var columns = SastrugiGridBreakpoint.ResolveColumns(width, ColumnProfile);
        if (Columns != columns)
            Columns = columns;
    }
}
