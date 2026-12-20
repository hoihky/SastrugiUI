using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SastrugiUI.Controls;

/// <summary>
/// Vertical stack of <see cref="SastrugiAccordionItem"/> entries. Supports XAML children, <see cref="ItemsControl.ItemsSource"/>,
/// and optional <see cref="ItemsControl.ItemTemplate"/> for non-<see cref="SastrugiAccordionItem"/> data (containers are created automatically).
/// </summary>
public class SastrugiAccordion : ItemsControl
{
    public static readonly StyledProperty<SastrugiAccordionSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<SastrugiAccordion, SastrugiAccordionSelectionMode>(
            nameof(SelectionMode),
            SastrugiAccordionSelectionMode.Multiple);

    static SastrugiAccordion()
    {
        SelectionModeProperty.Changed.AddClassHandler<SastrugiAccordion>((o, _) => o.OnSelectionModeChanged());
    }

    public SastrugiAccordion()
    {
        AddHandler(SastrugiAccordionItem.ExpandedEvent, OnChildExpanded, RoutingStrategies.Bubble);
    }

    public SastrugiAccordionSelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    private void OnSelectionModeChanged()
    {
        if (SelectionMode != SastrugiAccordionSelectionMode.Single)
            return;
        SastrugiAccordionItem? first = null;
        foreach (var ac in this.GetVisualDescendants().OfType<SastrugiAccordionItem>())
        {
            if (!ac.IsExpanded)
                continue;
            if (first is null)
            {
                first = ac;
                continue;
            }

            ac.IsExpanded = false;
        }
    }

    private void OnChildExpanded(object? sender, RoutedEventArgs e)
    {
        if (SelectionMode != SastrugiAccordionSelectionMode.Single)
            return;
        if (e.Source is not SastrugiAccordionItem opened)
            return;
        foreach (var ac in this.GetVisualDescendants().OfType<SastrugiAccordionItem>())
        {
            if (!ReferenceEquals(ac, opened))
                ac.IsExpanded = false;
        }
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not SastrugiAccordionItem;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new SastrugiAccordionItem();

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is not SastrugiAccordionItem ac || item is SastrugiAccordionItem)
            return;
        if (ac.Header is null && item is not null)
            ac.Header = item.ToString();
    }
}
