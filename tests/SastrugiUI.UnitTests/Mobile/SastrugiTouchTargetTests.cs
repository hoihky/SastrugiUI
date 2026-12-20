using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiTouchTargetTests
{
    [Fact]
    public void EnsureTouchTarget_sets_minimum_size()
    {
        var button = new Button { MinWidth = 0, MinHeight = 0 };
        SastrugiTouchTarget.SetEnsureTouchTarget(button, true);

        Assert.Equal(SastrugiTouchTarget.RecommendedSize, button.MinWidth);
        Assert.Equal(SastrugiTouchTarget.RecommendedSize, button.MinHeight);
    }

    [Fact]
    public void EnsureTouchTarget_respects_custom_minimum()
    {
        var button = new Button { MinWidth = 0, MinHeight = 0 };
        SastrugiTouchTarget.SetMinTouchSize(button, 52);
        SastrugiTouchTarget.SetEnsureTouchTarget(button, true);

        Assert.Equal(52, button.MinWidth);
        Assert.Equal(52, button.MinHeight);
    }
}
