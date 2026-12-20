using System.Globalization;
using Avalonia;
using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed time picker with culture-aware 12/24-hour clock selection.</summary>
public class SastrugiTimePicker : TimePicker
{
    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<SastrugiTimePicker, CultureInfo?>(nameof(Culture));

    static SastrugiTimePicker()
    {
        CultureProperty.Changed.AddClassHandler<SastrugiTimePicker>((picker, e) =>
            picker.ApplyCulture((CultureInfo?)e.NewValue));
    }

    public SastrugiTimePicker()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-time-picker");
        MinuteIncrement = 5;
        ApplyCulture(CultureInfo.CurrentCulture);
    }

    public CultureInfo? Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    private void ApplyCulture(CultureInfo? culture) =>
        SastrugiPickerFormat.ApplyCulture(this, SastrugiPickerFormat.Resolve(culture));
}
