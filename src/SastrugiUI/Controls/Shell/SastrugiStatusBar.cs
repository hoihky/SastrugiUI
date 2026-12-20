using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SastrugiUI.Controls;

/// <summary>Bottom status strip for connection state, selection counts, or progress.</summary>
public class SastrugiStatusBar : TemplatedControl
{
    public const string LeftContentPartName = "PART_LeftContent";
    public const string RightContentPartName = "PART_RightContent";
    public const string ProgressPartName = "PART_Progress";

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<SastrugiStatusBar, string?>(nameof(Text));

    public static readonly StyledProperty<object?> LeftContentProperty =
        AvaloniaProperty.Register<SastrugiStatusBar, object?>(nameof(LeftContent));

    public static readonly StyledProperty<object?> RightContentProperty =
        AvaloniaProperty.Register<SastrugiStatusBar, object?>(nameof(RightContent));

    public static readonly StyledProperty<double?> ProgressProperty =
        AvaloniaProperty.Register<SastrugiStatusBar, double?>(nameof(Progress));

    public SastrugiStatusBar()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-status-bar");
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public object? LeftContent
    {
        get => GetValue(LeftContentProperty);
        set => SetValue(LeftContentProperty, value);
    }

    public object? RightContent
    {
        get => GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    /// <summary>Optional progress value from 0 to 100.</summary>
    public double? Progress
    {
        get => GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }
}
