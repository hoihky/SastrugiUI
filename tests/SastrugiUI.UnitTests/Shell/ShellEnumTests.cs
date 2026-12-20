using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests.Shell;

public class ShellEnumTests
{
    [Fact]
    public void SastrugiSplitViewDisplayMode_has_inline_and_overlay()
    {
        Assert.Equal(0, (int)SastrugiSplitViewDisplayMode.Inline);
        Assert.Equal(1, (int)SastrugiSplitViewDisplayMode.Overlay);
    }

    [Fact]
    public void SastrugiSplitViewPanePlacement_has_left_and_right()
    {
        Assert.Equal(0, (int)SastrugiSplitViewPanePlacement.Left);
        Assert.Equal(1, (int)SastrugiSplitViewPanePlacement.Right);
    }

    [Fact]
    public void SastrugiDrawerPlacement_has_left_and_right()
    {
        Assert.Equal(0, (int)SastrugiDrawerPlacement.Left);
        Assert.Equal(1, (int)SastrugiDrawerPlacement.Right);
    }
}
