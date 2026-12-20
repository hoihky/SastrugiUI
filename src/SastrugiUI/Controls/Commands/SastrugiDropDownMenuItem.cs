using System.Windows.Input;
using Avalonia;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>Menu entry used by <see cref="SastrugiDropDownButton"/> and <see cref="SastrugiSplitButton"/>.</summary>
public sealed class SastrugiDropDownMenuItem : AvaloniaObject
{
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SastrugiDropDownMenuItem, string?>(nameof(Label));

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<SastrugiDropDownMenuItem, ICommand?>(nameof(Command));

    public static readonly StyledProperty<SastrugiIconKind?> IconKindProperty =
        AvaloniaProperty.Register<SastrugiDropDownMenuItem, SastrugiIconKind?>(nameof(IconKind));

    public static readonly StyledProperty<bool> IsEnabledProperty =
        AvaloniaProperty.Register<SastrugiDropDownMenuItem, bool>(nameof(IsEnabled), true);

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public SastrugiIconKind? IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public bool IsEnabled
    {
        get => GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }
}
