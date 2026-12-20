using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Metadata;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>Empty placeholder for lists, grids, and search results.</summary>
public class SastrugiEmptyState : TemplatedControl
{
    public const string IconPartName = "PART_Icon";
    public const string ActionPartName = "PART_Action";

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, string?>(nameof(Title));

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, string?>(nameof(Description));

    public static readonly StyledProperty<SastrugiIconKind> IconKindProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, SastrugiIconKind>(nameof(IconKind), SastrugiIconKind.Search);

    public static readonly StyledProperty<object?> ActionContentProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, object?>(nameof(ActionContent));

    public static readonly StyledProperty<ICommand?> ActionCommandProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, ICommand?>(nameof(ActionCommand));

    public static readonly StyledProperty<string?> ActionTextProperty =
        AvaloniaProperty.Register<SastrugiEmptyState, string?>(nameof(ActionText));

    public SastrugiEmptyState()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-empty-state");
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public SastrugiIconKind IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public object? ActionContent
    {
        get => GetValue(ActionContentProperty);
        set => SetValue(ActionContentProperty, value);
    }

    public ICommand? ActionCommand
    {
        get => GetValue(ActionCommandProperty);
        set => SetValue(ActionCommandProperty, value);
    }

    public string? ActionText
    {
        get => GetValue(ActionTextProperty);
        set => SetValue(ActionTextProperty, value);
    }
}
