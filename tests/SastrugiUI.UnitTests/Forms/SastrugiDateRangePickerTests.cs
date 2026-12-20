using System.Globalization;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiDateRangePickerTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var picker = new SastrugiDateRangePicker();
        Assert.Contains("sastrugi", picker.Classes);
        Assert.Contains("sastrugi-date-range-picker", picker.Classes);
    }

    [Fact]
    public void SelectedPreset_defaults_to_custom()
    {
        var picker = new SastrugiDateRangePicker();
        Assert.Equal(SastrugiDateRangePreset.Custom, picker.SelectedPreset);
    }

    [Fact]
    public void Today_preset_sets_start_and_end_to_today()
    {
        var picker = new SastrugiDateRangePicker();
        picker.SelectedPreset = SastrugiDateRangePreset.Today;

        var today = DateTime.Today;
        Assert.Equal(today, picker.StartDate);
        Assert.Equal(today, picker.EndDate);
    }

    [Fact]
    public void ThisWeek_preset_spans_seven_days_from_first_day_of_week()
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        var picker = new SastrugiDateRangePicker { Culture = culture };
        picker.SelectedPreset = SastrugiDateRangePreset.ThisWeek;

        Assert.NotNull(picker.StartDate);
        Assert.NotNull(picker.EndDate);
        Assert.Equal(6, (picker.EndDate!.Value - picker.StartDate!.Value).Days);

        var firstDay = culture.DateTimeFormat.FirstDayOfWeek;
        Assert.Equal(firstDay, picker.StartDate!.Value.DayOfWeek);
    }

    [Fact]
    public void Manual_date_change_sets_custom_preset()
    {
        var picker = new SastrugiDateRangePicker
        {
            SelectedPreset = SastrugiDateRangePreset.Today
        };

        picker.StartDate = DateTime.Today.AddDays(-3);
        Assert.Equal(SastrugiDateRangePreset.Custom, picker.SelectedPreset);
    }

    [Fact]
    public void SastrugiDateRangeValue_record_holds_dates()
    {
        var start = new DateTime(2026, 1, 1);
        var end = new DateTime(2026, 1, 31);
        var value = new SastrugiDateRangeValue(start, end);

        Assert.Equal(start, value.Start);
        Assert.Equal(end, value.End);
    }
}
