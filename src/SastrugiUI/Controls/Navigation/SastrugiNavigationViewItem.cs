using Avalonia;
using Avalonia.Metadata;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>
/// Entry in <see cref="SastrugiNavigationView"/>. Not a <see cref="Avalonia.Controls.Control"/> so ListBox
/// ItemTemplate can bind Label/Icon without dual logical parenting (items are also shown via ContentPresenter).
/// </summary>
public class SastrugiNavigationViewItem : AvaloniaObject
{
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, string?>(nameof(Label));

    public static readonly StyledProperty<SastrugiIconKind?> IconKindProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, SastrugiIconKind?>(nameof(IconKind));

    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, object?>(nameof(Content));

    public static readonly StyledProperty<object?> TagProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, object?>(nameof(Tag));

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public SastrugiIconKind? IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    /// <summary>Page content shown in the navigation view when this item is selected.</summary>
    [Content]
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public object? Tag
    {
        get => GetValue(TagProperty);
        set => SetValue(TagProperty, value);
    }
}
