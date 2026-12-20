using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class PrimitivesHeadlessTests
{
    [Fact]
    public void SastrugiButtonProperties_loading_indicator_measures()
    {
        var button = new Button { Content = "Save", Width = 120, Height = 40 };
        SastrugiButtonProperties.SetIsLoading(button, true);

        button.Measure(new Avalonia.Size(120, 40));
        button.Arrange(new Avalonia.Rect(0, 0, 120, 40));

        Assert.IsType<SastrugiProgressRing>(button.Content);
        Assert.False(button.IsEnabled);
    }

    [Fact]
    public void SastrugiTooltip_accepts_string_content()
    {
        var tooltip = new SastrugiTooltip { Content = "Details" };
        Assert.Equal("Details", tooltip.Content);
        Assert.Contains("sastrugi", tooltip.Classes);
    }
}
