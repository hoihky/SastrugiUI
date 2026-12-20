using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class PrimitivesControlsTests
{
    [Fact]
    public void Primitive_controls_instantiate()
    {
        Assert.NotNull(new SastrugiTooltip());
        Assert.NotNull(new SastrugiPopover());
    }

    [Fact]
    public void SastrugiTooltip_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiTooltip().Classes);

    [Fact]
    public void SastrugiPopover_adds_presenter_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiPopover().FlyoutPresenterClasses);

    [Fact]
    public void SastrugiTooltipProperties_sets_sky_tooltip()
    {
        var button = new Button();
        SastrugiTooltipProperties.SetTip(button, "Help text");

        var tip = ToolTip.GetTip(button);
        Assert.IsType<SastrugiTooltip>(tip);
        Assert.Equal("Help text", ((SastrugiTooltip)tip).Content);
    }

    [Fact]
    public void SastrugiButtonProperties_loading_replaces_content_and_disables_button()
    {
        var button = new Button { Content = "Save", IsEnabled = true };
        SastrugiButtonProperties.SetIsLoading(button, true);

        Assert.Contains("sastrugi-loading", button.Classes);
        Assert.False(button.IsEnabled);
        Assert.IsType<SastrugiProgressRing>(button.Content);

        SastrugiButtonProperties.SetIsLoading(button, false);

        Assert.DoesNotContain("sastrugi-loading", button.Classes);
        Assert.Equal("Save", button.Content);
        Assert.True(button.IsEnabled);
    }

    [Fact]
    public void SastrugiButtonProperties_loading_preserves_disabled_state_when_cleared()
    {
        var button = new Button { Content = "Save", IsEnabled = false };
        SastrugiButtonProperties.SetIsLoading(button, true);
        SastrugiButtonProperties.SetIsLoading(button, false);

        Assert.False(button.IsEnabled);
    }
}
