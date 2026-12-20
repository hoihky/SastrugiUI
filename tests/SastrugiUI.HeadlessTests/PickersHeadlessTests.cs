using System.Globalization;
using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class PickersHeadlessTests
{
    [Fact]
    public void SastrugiDatePicker_applies_german_culture()
    {
        var picker = new SastrugiDatePicker { Culture = new CultureInfo("de-DE") };
        Assert.Equal(DayOfWeek.Monday, picker.FirstDayOfWeek);
    }

    [Fact]
    public void SastrugiCalendar_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiCalendar().Classes);

    [Fact]
    public void SastrugiTimePicker_formats_with_culture()
    {
        var text = SastrugiPickerFormat.FormatTime(new TimeSpan(14, 30, 0), new CultureInfo("de-DE"));
        Assert.Contains("14", text);
    }
}
