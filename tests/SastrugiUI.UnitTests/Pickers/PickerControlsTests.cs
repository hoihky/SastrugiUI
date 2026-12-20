using System.Globalization;
using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class PickerControlsTests
{
    [Fact]
    public void Picker_controls_instantiate()
    {
        Assert.NotNull(new SastrugiDatePicker());
        Assert.NotNull(new SastrugiCalendar());
        Assert.NotNull(new SastrugiTimePicker());
    }

    [Fact]
    public void SastrugiDatePicker_has_sky_classes()
    {
        var picker = new SastrugiDatePicker();
        Assert.Contains("sastrugi", picker.Classes);
        Assert.Contains("sastrugi-date-picker", picker.Classes);
    }

    [Fact]
    public void SastrugiCalendar_defaults_to_month_view()
    {
        var calendar = new SastrugiCalendar();
        Assert.Equal(CalendarMode.Month, calendar.DisplayMode);
        Assert.True(calendar.IsTodayHighlighted);
    }

    [Fact]
    public void SastrugiTimePicker_has_five_minute_increment() =>
        Assert.Equal(5, new SastrugiTimePicker().MinuteIncrement);

    [Fact]
    public void Culture_change_updates_date_picker_format()
    {
        var picker = new SastrugiDatePicker { Culture = new CultureInfo("de-DE") };
        Assert.Equal(CalendarDatePickerFormat.Custom, picker.SelectedDateFormat);
        Assert.Equal(new CultureInfo("de-DE").DateTimeFormat.ShortDatePattern, picker.CustomDateFormatString);
    }

    [Fact]
    public void Culture_change_updates_time_picker_clock()
    {
        var picker = new SastrugiTimePicker { Culture = new CultureInfo("en-US") };
        Assert.Equal("12HourClock", picker.ClockIdentifier);

        picker.Culture = new CultureInfo("de-DE");
        Assert.Equal("24HourClock", picker.ClockIdentifier);
    }

    [Fact]
    public void SastrugiCalendar_pointer_wheel_handler_is_overridden()
    {
        var method = typeof(SastrugiCalendar).GetMethod(
            "OnPointerWheelChanged",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly);

        Assert.NotNull(method);
        Assert.Equal(typeof(SastrugiCalendar), method!.DeclaringType);
    }

    [Fact]
    public void SastrugiPickerFormatConverter_formats_date()
    {
        var text = SastrugiPickerFormatConverter.DateInstance.Convert(
            new DateTime(2026, 8, 12),
            typeof(string),
            new CultureInfo("en-US"),
            CultureInfo.InvariantCulture);

        Assert.IsType<string>(text);
        Assert.False(string.IsNullOrWhiteSpace((string)text!));
    }
}
