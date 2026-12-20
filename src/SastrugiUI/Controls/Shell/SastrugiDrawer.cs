using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SastrugiUI.Controls;

/// <summary>Slide-in side panel for filters, settings, or navigation on narrow widths.</summary>
[TemplatePart(OverlayPartName, typeof(Panel))]
[TemplatePart(DrawerPanelPartName, typeof(Border))]
[TemplatePart(CloseButtonPartName, typeof(Button))]
public class SastrugiDrawer : TemplatedControl
{
    public const string CloseButtonPartName = "PART_CloseButton";
    public const string OverlayPartName = "PART_Overlay";
    public const string DrawerPanelPartName = "PART_DrawerPanel";

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<SastrugiDrawer, bool>(
            nameof(IsOpen),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<SastrugiDrawer, string?>(nameof(Title));

    public static readonly StyledProperty<object?> DrawerContentProperty =
        AvaloniaProperty.Register<SastrugiDrawer, object?>(nameof(DrawerContent));

    public static readonly StyledProperty<SastrugiDrawerPlacement> PlacementProperty =
        AvaloniaProperty.Register<SastrugiDrawer, SastrugiDrawerPlacement>(
            nameof(Placement),
            SastrugiDrawerPlacement.Left);

    public static readonly StyledProperty<double> DrawerWidthProperty =
        AvaloniaProperty.Register<SastrugiDrawer, double>(nameof(DrawerWidth), 320);

    public static readonly RoutedEvent<RoutedEventArgs> ClosedEvent =
        RoutedEvent.Register<SastrugiDrawer, RoutedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);

    private Button? closeButton;
    private Panel? overlayPanel;
    private Border? drawerPanel;
    private bool templateApplied;

    static SastrugiDrawer()
    {
        IsOpenProperty.Changed.AddClassHandler<SastrugiDrawer>((drawer, e) => drawer.OnIsOpenChanged(e));
        PlacementProperty.Changed.AddClassHandler<SastrugiDrawer>((drawer, _) => drawer.SyncPlacementClass());
    }

    public SastrugiDrawer()
    {
        IsHitTestVisible = false;
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-drawer");
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? DrawerContent
    {
        get => GetValue(DrawerContentProperty);
        set => SetValue(DrawerContentProperty, value);
    }

    public SastrugiDrawerPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public double DrawerWidth
    {
        get => GetValue(DrawerWidthProperty);
        set => SetValue(DrawerWidthProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    public void Show() => IsOpen = true;

    public void Close()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (closeButton is not null)
            closeButton.Click -= OnCloseClick;

        if (overlayPanel is not null)
            overlayPanel.PointerPressed -= OnOverlayPointerPressed;

        closeButton = e.NameScope.Find(CloseButtonPartName) as Button;
        overlayPanel = e.NameScope.Find(OverlayPartName) as Panel;
        drawerPanel = e.NameScope.Find(DrawerPanelPartName) as Border;

        if (closeButton is not null)
            closeButton.Click += OnCloseClick;

        if (overlayPanel is not null)
            overlayPanel.PointerPressed += OnOverlayPointerPressed;

        templateApplied = overlayPanel is not null && drawerPanel is not null;
        SyncPlacementClass();
        ApplyOpenState(IsOpen, raiseClosed: false);
    }

    private void SyncPlacementClass()
    {
        Classes.Set("sastrugi-drawer-left", Placement == SastrugiDrawerPlacement.Left);
        Classes.Set("sastrugi-drawer-right", Placement == SastrugiDrawerPlacement.Right);
    }

    private void OnIsOpenChanged(AvaloniaPropertyChangedEventArgs change)
    {
        var isOpen = change.GetNewValue<bool>();
        var wasOpen = change.GetOldValue<bool>();

        if (!templateApplied)
        {
            if (!isOpen && wasOpen)
                RaiseClosed();

            return;
        }

        ApplyOpenState(isOpen, raiseClosed: wasOpen && !isOpen);
    }

    private void ApplyOpenState(bool isOpen, bool raiseClosed)
    {
        if (overlayPanel is null || drawerPanel is null)
            return;

        if (isOpen)
        {
            IsHitTestVisible = true;
            overlayPanel.IsVisible = true;
            overlayPanel.IsHitTestVisible = true;
            overlayPanel.Opacity = 1d;
            drawerPanel.IsVisible = true;
            drawerPanel.IsHitTestVisible = true;
            drawerPanel.Opacity = 1d;
            drawerPanel.RenderTransform = null;
            return;
        }

        IsHitTestVisible = false;
        overlayPanel.IsVisible = false;
        overlayPanel.IsHitTestVisible = false;
        overlayPanel.Opacity = 0d;
        drawerPanel.IsVisible = false;
        drawerPanel.IsHitTestVisible = false;

        if (raiseClosed)
            RaiseClosed();
    }

    private void RaiseClosed() =>
        RaiseEvent(new RoutedEventArgs(ClosedEvent));

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();

    private void OnOverlayPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source == overlayPanel)
            Close();
    }
}
