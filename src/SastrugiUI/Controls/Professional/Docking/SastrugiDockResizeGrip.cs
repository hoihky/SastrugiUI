using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace SastrugiUI.Controls.Professional;

public sealed class SastrugiDockResizeGrip : Border
{
    public static readonly StyledProperty<SastrugiDockResizeOrientation> OrientationProperty =
        AvaloniaProperty.Register<SastrugiDockResizeGrip, SastrugiDockResizeOrientation>(nameof(Orientation));

    public event EventHandler<double>? ResizeDelta;

    private bool isResizing;
    private Point startPoint;

    public SastrugiDockResizeOrientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    static SastrugiDockResizeGrip()
    {
        OrientationProperty.Changed.AddClassHandler<SastrugiDockResizeGrip>((g, _) => g.UpdateResizeCursor());
    }

    public SastrugiDockResizeGrip()
    {
        Classes.Add("sastrugi-dock-resize-grip");
        Background = Brushes.Transparent;
        UpdateResizeCursor();
    }

    private void UpdateResizeCursor() =>
        Cursor = Orientation == SastrugiDockResizeOrientation.Vertical
            ? new Cursor(StandardCursorType.SizeNorthSouth)
            : new Cursor(StandardCursorType.SizeWestEast);

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        isResizing = true;
        startPoint = e.GetPosition(this);
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!isResizing)
            return;
        var point = e.GetPosition(this);
        var delta = Orientation == SastrugiDockResizeOrientation.Horizontal
            ? point.X - startPoint.X
            : point.Y - startPoint.Y;
        ResizeDelta?.Invoke(this, delta);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        EndResize(e.Pointer);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        EndResize(e.Pointer);
    }

    private void EndResize(IPointer pointer)
    {
        if (!isResizing)
            return;
        isResizing = false;
        pointer.Capture(null);
    }
}

public enum SastrugiDockResizeOrientation
{
    Horizontal,
    Vertical,
}
