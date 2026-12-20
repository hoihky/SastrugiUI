using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests.Shell;

public class SastrugiSplitViewTests
{
    [Fact]
    public void IsPaneOpen_false_sets_closed_pseudo_class()
    {
        var splitView = new SastrugiSplitView();
        splitView.IsPaneOpen = false;

        Assert.Contains(":closed", splitView.Classes);
        Assert.DoesNotContain(":open", splitView.Classes);
    }

    [Fact]
    public void IsPaneOpen_true_sets_open_pseudo_class()
    {
        var splitView = new SastrugiSplitView { IsPaneOpen = false };
        splitView.IsPaneOpen = true;

        Assert.Contains(":open", splitView.Classes);
        Assert.DoesNotContain(":closed", splitView.Classes);
    }

    [Fact]
    public void DisplayMode_overlay_sets_overlay_pseudo_class()
    {
        var splitView = new SastrugiSplitView();
        splitView.DisplayMode = SastrugiSplitViewDisplayMode.Overlay;

        Assert.Contains(":overlay", splitView.Classes);
        Assert.DoesNotContain(":inline", splitView.Classes);
    }

    [Fact]
    public void DisplayMode_inline_sets_inline_pseudo_class()
    {
        var splitView = new SastrugiSplitView { DisplayMode = SastrugiSplitViewDisplayMode.Overlay };
        splitView.DisplayMode = SastrugiSplitViewDisplayMode.Inline;

        Assert.Contains(":inline", splitView.Classes);
    }

    [Theory]
    [InlineData(SastrugiSplitViewPanePlacement.Right, ":right")]
    [InlineData(SastrugiSplitViewPanePlacement.Left, ":left")]
    public void PanePlacement_sets_edge_pseudo_class(SastrugiSplitViewPanePlacement placement, string expectedClass)
    {
        var splitView = new SastrugiSplitView
        {
            PanePlacement = placement == SastrugiSplitViewPanePlacement.Left
                ? SastrugiSplitViewPanePlacement.Right
                : SastrugiSplitViewPanePlacement.Left,
        };

        splitView.PanePlacement = placement;
        Assert.Contains(expectedClass, splitView.Classes);
    }

    [Fact]
    public void Pane_and_detail_content_roundtrip()
    {
        var splitView = new SastrugiSplitView
        {
            PaneContent = "Pane",
            DetailContent = "Detail",
        };

        Assert.Equal("Pane", splitView.PaneContent);
        Assert.Equal("Detail", splitView.DetailContent);
    }

    [Fact]
    public void OpenPaneLength_updates_when_changed()
    {
        var splitView = new SastrugiSplitView { OpenPaneLength = 360 };
        Assert.Equal(360, splitView.OpenPaneLength);
    }

    [Fact]
    public void Resize_properties_have_expected_defaults()
    {
        var splitView = new SastrugiSplitView();

        Assert.True(splitView.IsPaneResizable);
        Assert.Equal(120, splitView.MinPaneLength);
        Assert.Equal(640, splitView.MaxPaneLength);
    }

    [Fact]
    public void IsPaneResizable_can_be_disabled()
    {
        var splitView = new SastrugiSplitView { IsPaneResizable = false };
        Assert.False(splitView.IsPaneResizable);
    }

    [Fact]
    public void Min_and_max_pane_length_roundtrip()
    {
        var splitView = new SastrugiSplitView
        {
            MinPaneLength = 160,
            MaxPaneLength = 480,
        };

        Assert.Equal(160, splitView.MinPaneLength);
        Assert.Equal(480, splitView.MaxPaneLength);
    }
}
