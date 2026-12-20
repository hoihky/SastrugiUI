using System.Globalization;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiPickerFormatTests
{
    [Theory]
    [InlineData("en-US", "8/12/2026")]
    [InlineData("de-DE", "12.08.2026")]
    public void FormatDate_uses_culture_short_pattern(string cultureName, string expected)
    {
        var culture = new CultureInfo(cultureName);
        var text = SastrugiPickerFormat.FormatDate(new DateTime(2026, 8, 12), culture);
        Assert.Equal(expected, text);
    }

    [Fact]
    public void FormatTime_returns_empty_for_null() =>
        Assert.Equal(string.Empty, SastrugiPickerFormat.FormatTime(null));

    [Fact]
    public void FormatDate_returns_empty_for_null() =>
        Assert.Equal(string.Empty, SastrugiPickerFormat.FormatDate(null));

    [Theory]
    [InlineData("en-US", true)]
    [InlineData("de-DE", false)]
    [InlineData("ja-JP", false)]
    public void Uses12HourClock_matches_culture(string cultureName, bool expected) =>
        Assert.Equal(expected, SastrugiPickerFormat.Uses12HourClock(new CultureInfo(cultureName)));

    [Fact]
    public void TryParseDate_parses_culture_specific_text()
    {
        var culture = new CultureInfo("en-US");
        Assert.True(SastrugiPickerFormat.TryParseDate("8/12/2026", out var date, culture));
        Assert.Equal(new DateTime(2026, 8, 12), date);
    }

    [Fact]
    public void Resolve_falls_back_to_current_culture_when_null() =>
        Assert.Equal(CultureInfo.CurrentCulture, SastrugiPickerFormat.Resolve(null));
}
