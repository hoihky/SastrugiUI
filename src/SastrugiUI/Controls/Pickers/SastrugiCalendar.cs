using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed inline calendar month view.</summary>
public class SastrugiCalendar : Avalonia.Controls.Calendar
{
    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<SastrugiCalendar, CultureInfo?>(nameof(Culture));

    static SastrugiCalendar()
    {
        CultureProperty.Changed.AddClassHandler<SastrugiCalendar>((calendar, e) =>
            calendar.ApplyCulture((CultureInfo?)e.NewValue));
    }

    public SastrugiCalendar()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-calendar");
        DisplayMode = CalendarMode.Month;
        IsTodayHighlighted = true;
        ApplyCulture(CultureInfo.CurrentCulture);
    }

    public CultureInfo? Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) =>
        e.Handled = true;

    private void ApplyCulture(CultureInfo? culture) =>
        SastrugiPickerFormat.ApplyCulture(this, SastrugiPickerFormat.Resolve(culture));
}
