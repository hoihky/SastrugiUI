using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.Controls;

/// <summary>
/// App shell with adaptive navigation: expanded sidebar, compact sidebar, or bottom bar.
/// </summary>
[PseudoClasses("compact", "bottom")]
public class SastrugiNavigationView : TemplatedControl
{
    public const string RootPartName = "PART_Root";
    public const string SideNavListPartName = "PART_SideNavList";
    public const string BottomNavListPartName = "PART_BottomNavList";
    public const string SideNavHostPartName = "PART_SideNavHost";
    public const string BottomNavHostPartName = "PART_BottomNavHost";
    public const string ContentPartName = "PART_Content";

    public static readonly StyledProperty<SastrugiNavigationDisplayMode> DisplayModeProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, SastrugiNavigationDisplayMode>(
            nameof(DisplayMode),
            SastrugiNavigationDisplayMode.Auto);

    public static readonly StyledProperty<double> ExpandedSideNavWidthProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, double>(nameof(ExpandedSideNavWidth), 240);

    public static readonly StyledProperty<double> CompactSideNavWidthProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, double>(nameof(CompactSideNavWidth), 72);

    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, object?>(nameof(Header));

    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, object?>(nameof(Content));

    public static readonly DirectProperty<SastrugiNavigationView, IList> ItemsProperty =
        AvaloniaProperty.RegisterDirect<SastrugiNavigationView, IList>(
            nameof(Items),
            o => o.Items);

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, int>(nameof(SelectedIndex), -1);

    public static readonly StyledProperty<SastrugiNavigationViewItem?> SelectedItemProperty =
        AvaloniaProperty.Register<SastrugiNavigationView, SastrugiNavigationViewItem?>(nameof(SelectedItem));

    public static readonly RoutedEvent<RoutedEventArgs> SelectionChangedEvent =
        RoutedEvent.Register<SastrugiNavigationView, RoutedEventArgs>(nameof(SelectionChanged), RoutingStrategies.Bubble);

    private readonly AvaloniaList<SastrugiNavigationViewItem> items = new();
    private Control? root;
    private ListBox? sideNavList;
    private ListBox? bottomNavList;
    private Control? sideNavHost;
    private Control? bottomNavHost;
    private ContentPresenter? contentPresenter;
    private bool syncingSelection;
    private CancellationTokenSource? contentAnimationCancellation;

    static SastrugiNavigationView()
    {
        DisplayModeProperty.Changed.AddClassHandler<SastrugiNavigationView>((v, _) => v.ApplyDisplayMode());
        SelectedIndexProperty.Changed.AddClassHandler<SastrugiNavigationView>((v, e) => v.OnSelectedIndexChanged(e));
        SelectedItemProperty.Changed.AddClassHandler<SastrugiNavigationView>((v, e) => v.OnSelectedItemChanged(e));
    }

    public SastrugiNavigationView()
    {
        items.CollectionChanged += OnItemsCollectionChanged;
    }

    [Content]
    public IList Items => items;

    public SastrugiNavigationDisplayMode DisplayMode
    {
        get => GetValue(DisplayModeProperty);
        set => SetValue(DisplayModeProperty, value);
    }

    public double ExpandedSideNavWidth
    {
        get => GetValue(ExpandedSideNavWidthProperty);
        set => SetValue(ExpandedSideNavWidthProperty, value);
    }

    public double CompactSideNavWidth
    {
        get => GetValue(CompactSideNavWidthProperty);
        set => SetValue(CompactSideNavWidthProperty, value);
    }

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public SastrugiNavigationViewItem? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? SelectionChanged
    {
        add => AddHandler(SelectionChangedEvent, value);
        remove => RemoveHandler(SelectionChangedEvent, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        DetachNavHandlers(sideNavList);
        DetachNavHandlers(bottomNavList);

        root = e.NameScope.Find(RootPartName) as Control;
        sideNavList = e.NameScope.Find(SideNavListPartName) as ListBox;
        bottomNavList = e.NameScope.Find(BottomNavListPartName) as ListBox;
        sideNavHost = e.NameScope.Find(SideNavHostPartName) as Control;
        bottomNavHost = e.NameScope.Find(BottomNavHostPartName) as Control;
        contentPresenter = e.NameScope.Find(ContentPartName) as ContentPresenter;

        AttachNavHandlers(sideNavList);
        AttachNavHandlers(bottomNavList);

        SyncNavItemsSource();
        ApplyDisplayMode();
        SyncSelectionToNavLists();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SyncNavItemsSource();
        ApplyDisplayMode();
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (DisplayMode == SastrugiNavigationDisplayMode.Auto)
            ApplyDisplayMode();
        return size;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BoundsProperty && DisplayMode == SastrugiNavigationDisplayMode.Auto)
            ApplyDisplayMode();
    }

    private void AttachNavHandlers(ListBox? listBox)
    {
        if (listBox is null)
            return;

        listBox.SelectionChanged += OnNavSelectionChanged;
    }

    private void DetachNavHandlers(ListBox? listBox)
    {
        if (listBox is null)
            return;

        listBox.SelectionChanged -= OnNavSelectionChanged;
    }

    internal void RefreshItems() => SyncNavItemsSource();

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        SyncNavItemsSource();

    private void SyncNavItemsSource()
    {
        var navItems = items.ToList();
        if (sideNavList is not null)
            sideNavList.ItemsSource = navItems;
        if (bottomNavList is not null)
            bottomNavList.ItemsSource = navItems;

        if (SelectedIndex < 0 && navItems.Count > 0)
            SelectedIndex = 0;
    }

    private void OnNavSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (syncingSelection || sender is not ListBox listBox)
            return;

        if (listBox.SelectedItem is SastrugiNavigationViewItem item)
            SelectedItem = item;
    }

    private void OnSelectedIndexChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var index = e.GetNewValue<int>();
        var navItems = items.ToList();
        if (index >= 0 && index < navItems.Count)
            SelectedItem = navItems[index];
        else if (index < 0)
            SelectedItem = null;
    }

    private void OnSelectedItemChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var item = e.NewValue as SastrugiNavigationViewItem;
        var navItems = items.ToList();
        var index = item is null ? -1 : navItems.IndexOf(item);
        if (index != SelectedIndex)
            SetCurrentValue(SelectedIndexProperty, index);

        SetCurrentValue(ContentProperty, item?.Content);
        SyncSelectionToNavLists();
        _ = AnimateContentChangeAsync();
        RaiseEvent(new RoutedEventArgs(SelectionChangedEvent));
    }

    private void SyncSelectionToNavLists()
    {
        syncingSelection = true;
        try
        {
            if (sideNavList is not null)
                sideNavList.SelectedItem = SelectedItem;
            if (bottomNavList is not null)
                bottomNavList.SelectedItem = SelectedItem;
        }
        finally
        {
            syncingSelection = false;
        }
    }

    private async Task AnimateContentChangeAsync()
    {
        if (contentPresenter is null)
            return;

        contentAnimationCancellation?.Cancel();
        contentAnimationCancellation = new CancellationTokenSource();
        var token = contentAnimationCancellation.Token;

        try
        {
            await SastrugiMotionAnimator.Default.FadeAsync(
                contentPresenter,
                contentPresenter.Opacity,
                0,
                SastrugiMotionDurations.Fast,
                token);
            await SastrugiMotionAnimator.Default.FadeAsync(
                contentPresenter,
                0,
                1,
                SastrugiMotionDurations.Fast,
                token);
        }
        catch (OperationCanceledException)
        {
            contentPresenter.Opacity = 1;
        }
    }

    private void ApplyDisplayMode()
    {
        var mode = DisplayMode == SastrugiNavigationDisplayMode.Auto
            ? SastrugiBreakpoint.ResolveNavigationDisplayMode(Bounds.Width)
            : DisplayMode;

        var useBottom = mode == SastrugiNavigationDisplayMode.Bottom;

        if (sideNavHost is not null)
        {
            sideNavHost.IsVisible = !useBottom;
            sideNavHost.Width = mode == SastrugiNavigationDisplayMode.Compact
                ? CompactSideNavWidth
                : ExpandedSideNavWidth;
        }

        if (bottomNavHost is not null)
            bottomNavHost.IsVisible = useBottom;

        if (root is Grid grid)
        {
            if (useBottom)
            {
                grid.ColumnDefinitions[0].Width = new GridLength(0);
                grid.ColumnDefinitions[1].Width = new GridLength(1, GridUnitType.Star);
            }
            else
            {
                grid.ColumnDefinitions[0].Width = GridLength.Auto;
                grid.ColumnDefinitions[1].Width = new GridLength(1, GridUnitType.Star);
            }
        }

        PseudoClasses.Set(":compact", mode == SastrugiNavigationDisplayMode.Compact);
        PseudoClasses.Set(":bottom", useBottom);
    }
}
