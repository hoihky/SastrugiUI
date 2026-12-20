using System.Globalization;
using Avalonia;
using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed date picker with calendar dropdown and culture-aware formatting.</summary>
public class SastrugiDatePicker : CalendarDatePicker
{
    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<SastrugiDatePicker, CultureInfo?>(nameof(Culture));

    static SastrugiDatePicker()
    {
        CultureProperty.Changed.AddClassHandler<SastrugiDatePicker>((picker, e) =>
            picker.ApplyCulture((CultureInfo?)e.NewValue));
    }

    public SastrugiDatePicker()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-date-picker");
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
