using System.Windows.Input;
using Avalonia;
using SastrugiUI.Icons;

namespace SastrugiUI.Controls;

/// <summary>Executable entry displayed inside <see cref="SastrugiCommandPalette"/>.</summary>
public sealed class SastrugiCommandPaletteItem : AvaloniaObject
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, string>(nameof(Title), string.Empty);

    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, string?>(nameof(Subtitle));

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, ICommand?>(nameof(Command));

    public static readonly StyledProperty<SastrugiIconKind?> IconKindProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, SastrugiIconKind?>(nameof(IconKind));

    public static readonly StyledProperty<bool> IsEnabledProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, bool>(nameof(IsEnabled), true);

    public static readonly StyledProperty<bool> IsVisibleProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, bool>(nameof(IsVisible), true);

    public static readonly StyledProperty<string?> KeywordsProperty =
        AvaloniaProperty.Register<SastrugiCommandPaletteItem, string?>(nameof(Keywords));

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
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

    public bool IsVisible
    {
        get => GetValue(IsVisibleProperty);
        set => SetValue(IsVisibleProperty, value);
    }

    /// <summary>Space-separated search hints (e.g. "save disk file").</summary>
    public string? Keywords
    {
        get => GetValue(KeywordsProperty);
        set => SetValue(KeywordsProperty, value);
    }
}
