using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SastrugiUI.Controls.Professional;

/// <summary>MVVM-friendly tool or auxiliary pane hosted by <see cref="SastrugiDockManager"/>.</summary>
public sealed class SastrugiDockPane : INotifyPropertyChanged
{
    private string title = "Tool";
    private SastrugiDockZone zone = SastrugiDockZone.Left;
    private SastrugiDockPaneKind kind = SastrugiDockPaneKind.Tool;
    private object? content;
    private bool isVisible = true;
    private bool isSelected;
    private double preferredLength = 260;
    private int order;
    private SastrugiDockZone dockBackZone = SastrugiDockZone.Left;
    private double floatLeft = double.NaN;
    private double floatTop = double.NaN;
    private double floatWidth = 320;
    private double floatHeight = 220;

    public SastrugiDockPane() => Id = Guid.NewGuid();

    public SastrugiDockPane(Guid id) => Id = id;

    public SastrugiDockPane(string title, object? content, SastrugiDockZone zone)
        : this()
    {
        this.title = title;
        this.content = content;
        this.zone = zone;
        kind = zone == SastrugiDockZone.Float ? SastrugiDockPaneKind.Float : SastrugiDockPaneKind.Tool;
    }

    public SastrugiDockPane(Guid id, string title, object? content, SastrugiDockZone zone)
        : this(id)
    {
        this.title = title;
        this.content = content;
        this.zone = zone;
        kind = zone == SastrugiDockZone.Float ? SastrugiDockPaneKind.Float : SastrugiDockPaneKind.Tool;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public Guid Id { get; }

    public string Title
    {
        get => title;
        set => SetField(ref title, value);
    }

    public SastrugiDockZone Zone
    {
        get => zone;
        set => SetField(ref zone, value);
    }

    public SastrugiDockPaneKind Kind
    {
        get => kind;
        set => SetField(ref kind, value);
    }

    public object? Content
    {
        get => content;
        set => SetField(ref content, value);
    }

    public bool IsVisible
    {
        get => isVisible;
        set => SetField(ref isVisible, value);
    }

    /// <summary>Active tab within the pane's <see cref="Zone"/> group.</summary>
    public bool IsSelected
    {
        get => isSelected;
        set => SetField(ref isSelected, value);
    }

    /// <summary>Default width (left/right) or height (bottom) for the zone chrome.</summary>
    public double PreferredLength
    {
        get => preferredLength;
        set => SetField(ref preferredLength, value);
    }

    public int Order
    {
        get => order;
        set => SetField(ref order, value);
    }

    /// <summary>Target zone for <see cref="SastrugiDockFloatWindow"/> dock-back affordance.</summary>
    public SastrugiDockZone DockBackZone
    {
        get => dockBackZone;
        set => SetField(ref dockBackZone, value);
    }

    public double FloatLeft
    {
        get => floatLeft;
        set => SetField(ref floatLeft, value);
    }

    public double FloatTop
    {
        get => floatTop;
        set => SetField(ref floatTop, value);
    }

    public double FloatWidth
    {
        get => floatWidth;
        set => SetField(ref floatWidth, value);
    }

    public double FloatHeight
    {
        get => floatHeight;
        set => SetField(ref floatHeight, value);
    }

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
