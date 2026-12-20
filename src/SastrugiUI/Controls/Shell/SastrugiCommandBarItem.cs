using System.Windows.Input;
using Avalonia;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>Declarative command-bar action (bind from MVVM collections).</summary>
public sealed class SastrugiCommandBarItem : AvaloniaObject
{
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SastrugiCommandBarItem, string?>(nameof(Label));

    public static readonly StyledProperty<SastrugiIconKind?> IconKindProperty =
        AvaloniaProperty.Register<SastrugiCommandBarItem, SastrugiIconKind?>(nameof(IconKind));

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<SastrugiCommandBarItem, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> ToolTipProperty =
        AvaloniaProperty.Register<SastrugiCommandBarItem, object?>(nameof(ToolTip));

    public static readonly StyledProperty<bool> IsVisibleProperty =
        AvaloniaProperty.Register<SastrugiCommandBarItem, bool>(nameof(IsVisible), true);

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

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? ToolTip
    {
        get => GetValue(ToolTipProperty);
        set => SetValue(ToolTipProperty, value);
    }

    public bool IsVisible
    {
        get => GetValue(IsVisibleProperty);
        set => SetValue(IsVisibleProperty, value);
    }
}
