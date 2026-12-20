using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Metadata;

namespace SastrugiUI.Controls;

/// <summary>Shared flyout menu wiring for drop-down command buttons.</summary>
public abstract class SastrugiDropDownButtonBase : TemplatedControl
{
    public static readonly DirectProperty<SastrugiDropDownButtonBase, IList> ItemsProperty =
        AvaloniaProperty.RegisterDirect<SastrugiDropDownButtonBase, IList>(
            nameof(Items),
            b => b.Items);

    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<SastrugiDropDownButtonBase, IEnumerable?>(nameof(ItemsSource));

    private readonly AvaloniaList<SastrugiDropDownMenuItem> items = new();
    private SastrugiMenuFlyout? flyout;

    protected SastrugiDropDownButtonBase()
    {
        items.CollectionChanged += OnItemsCollectionChanged;
        Classes.Add("sastrugi");
    }

    static SastrugiDropDownButtonBase()
    {
        ItemsSourceProperty.Changed.AddClassHandler<SastrugiDropDownButtonBase>((b, e) =>
            b.ApplyItemsSource(e.NewValue as IEnumerable));
    }

    [Content]
    public IList Items => items;

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    private void ApplyItemsSource(IEnumerable? source)
    {
        items.Clear();
        if (source is null)
            return;
        foreach (var entry in source.OfType<SastrugiDropDownMenuItem>())
            items.Add(entry);
    }

    protected void ShowDropDown(Control anchor)
    {
        flyout ??= CreateFlyout();
        SyncFlyoutItems();
        FlyoutBase.SetAttachedFlyout(anchor, flyout);
        FlyoutBase.ShowAttachedFlyout(anchor);
    }

    private SastrugiMenuFlyout CreateFlyout()
    {
        var menu = new SastrugiMenuFlyout();
        menu.Closed += (_, _) => OnDropDownClosed();
        return menu;
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => SyncFlyoutItems();

    private void SyncFlyoutItems()
    {
        if (flyout is null)
            return;
        flyout.Items.Clear();
        foreach (var entry in items)
        {
            flyout.Items.Add(new MenuItem
            {
                Header = entry.Label,
                Command = entry.Command,
                IsEnabled = entry.IsEnabled,
            });
        }
    }

    protected virtual void OnDropDownClosed()
    {
    }
}
