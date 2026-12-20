using Avalonia;
using Avalonia.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>Entry in <see cref="SastrugiNavigationView"/>; <see cref="Content"/> is shown when selected.</summary>
public class SastrugiNavigationViewItem : ContentControl
{
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, string?>(nameof(Label));

    public static readonly StyledProperty<SastrugiIconKind?> IconKindProperty =
        AvaloniaProperty.Register<SastrugiNavigationViewItem, SastrugiIconKind?>(nameof(IconKind));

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
}
