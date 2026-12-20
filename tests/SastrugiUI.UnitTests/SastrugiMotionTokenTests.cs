using SastrugiUI.Core.Theming;

namespace SastrugiUI.UnitTests;

public class SastrugiMotionTokenTests
{
    [Fact]
    public void Motion_token_keys_are_non_empty()
    {
        Assert.False(string.IsNullOrWhiteSpace(SastrugiTokenKeys.Motion.DurationEnter));
        Assert.False(string.IsNullOrWhiteSpace(SastrugiTokenKeys.Motion.DurationExit));
        Assert.False(string.IsNullOrWhiteSpace(SastrugiTokenKeys.Motion.DurationFast));
        Assert.False(string.IsNullOrWhiteSpace(SastrugiTokenKeys.Brush.Scrim));
    }

    [Fact]
    public void Motion_durations_match_token_intent()
    {
        Assert.True(SastrugiMotionDurations.Enter > SastrugiMotionDurations.Exit);
        Assert.True(SastrugiMotionDurations.Fast < SastrugiMotionDurations.Medium);
    }
}
