using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace SastrugiUI.Icons;

/// <summary>Attach icons to buttons and list items (composes icon + label content).</summary>
public static class SastrugiIconProperties
{
    public static readonly AttachedProperty<SastrugiIconKind?> IconProperty =
        AvaloniaProperty.RegisterAttached<Control, SastrugiIconKind?>("Icon", typeof(SastrugiIconProperties));

    public static readonly AttachedProperty<SastrugiIconSize?> IconSizeProperty =
        AvaloniaProperty.RegisterAttached<Control, SastrugiIconSize?>("IconSize", typeof(SastrugiIconProperties));

    public static readonly AttachedProperty<SastrugiIconChrome> IconChromeProperty =
        AvaloniaProperty.RegisterAttached<Control, SastrugiIconChrome>(
            "IconChrome",
            typeof(SastrugiIconProperties),
            defaultValue: SastrugiIconChrome.Button);

    private static readonly AttachedProperty<object?> IconLabelProperty =
        AvaloniaProperty.RegisterAttached<Control, object?>("IconLabel", typeof(SastrugiIconProperties));

    static SastrugiIconProperties()
    {
        IconProperty.Changed.AddClassHandler<Control>(OnIconChanged);
        IconSizeProperty.Changed.AddClassHandler<Control>(OnIconLayoutChanged);
        IconChromeProperty.Changed.AddClassHandler<Control>(OnIconLayoutChanged);
    }

    public static SastrugiIconKind? GetIcon(Control element) => element.GetValue(IconProperty);

    public static void SetIcon(Control element, SastrugiIconKind? value) => element.SetValue(IconProperty, value);

    public static SastrugiIconSize? GetIconSize(Control element) => element.GetValue(IconSizeProperty);

    public static void SetIconSize(Control element, SastrugiIconSize? value) => element.SetValue(IconSizeProperty, value);

    public static SastrugiIconChrome GetIconChrome(Control element) => element.GetValue(IconChromeProperty);

    public static void SetIconChrome(Control element, SastrugiIconChrome value) => element.SetValue(IconChromeProperty, value);

    private static void OnIconChanged(Control control, AvaloniaPropertyChangedEventArgs e) =>
        RebuildContent(control);

    private static void OnIconLayoutChanged(Control control, AvaloniaPropertyChangedEventArgs e)
    {
        if (GetIcon(control) is not null)
            RebuildContent(control);
    }

    private static void RebuildContent(Control control)
    {
        var icon = GetIcon(control);
        if (icon is null or SastrugiIconKind.None)
        {
            if (control.GetValue(IconLabelProperty) is { } saved)
            {
                control.SetValue(IconLabelProperty, null);
                if (control is ContentControl cc)
                    cc.Content = saved;
            }

            control.Classes.Remove("sastrugi-has-icon");
            return;
        }

        control.Classes.Add("sastrugi-has-icon");

        if (control is ContentControl contentControl)
        {
            if (contentControl.GetValue(IconLabelProperty) is null
                && contentControl.Content is not StackPanel)
                contentControl.SetValue(IconLabelProperty, contentControl.Content);

            var label = contentControl.GetValue(IconLabelProperty);
            var size = GetIconSize(contentControl) ?? GetIconChrome(contentControl).ToIconSize();

            contentControl.Content = CreateRow(icon.Value, size, label, contentControl.Foreground);
        }
    }

    internal static StackPanel CreateRow(SastrugiIconKind kind, SastrugiIconSize size, object? label, IBrush? foreground)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
        };

        row.Children.Add(new SastrugiIcon
        {
            Kind = kind,
            Size = size,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = foreground,
        });

        if (label is string text)
        {
            row.Children.Add(new TextBlock
            {
                Text = text,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = foreground,
            });
        }
        else if (label is TextBlock textBlock)
        {
            row.Children.Add(textBlock);
            if (foreground is not null && textBlock.Foreground is null)
                textBlock.Foreground = foreground;
        }
        else if (label is Control child)
            row.Children.Add(child);
        else if (label is not null)
            row.Children.Add(new ContentControl { Content = label, VerticalAlignment = VerticalAlignment.Center });

        return row;
    }
}
