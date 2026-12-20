using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.UnitTests.Shell;

public class AppChromeControlsTests
{
    [Fact]
    public void App_chrome_controls_instantiate()
    {
        Assert.NotNull(new SastrugiCommandBar());
        Assert.NotNull(new SastrugiCommandBarItem());
        Assert.NotNull(new SastrugiStatusBar());
        Assert.NotNull(new SastrugiSplitView());
        Assert.NotNull(new SastrugiDrawer());
        Assert.NotNull(new SastrugiPageHeader());
    }

    [Fact]
    public void SastrugiCommandBar_has_sky_classes()
    {
        var bar = new SastrugiCommandBar();
        Assert.Contains("sastrugi", bar.Classes);
        Assert.Contains("sastrugi-command-bar", bar.Classes);
    }

    [Fact]
    public void SastrugiStatusBar_has_sky_classes()
    {
        var statusBar = new SastrugiStatusBar();
        Assert.Contains("sastrugi", statusBar.Classes);
        Assert.Contains("sastrugi-status-bar", statusBar.Classes);
    }

    [Fact]
    public void SastrugiSplitView_has_sky_classes()
    {
        var splitView = new SastrugiSplitView();
        Assert.Contains("sastrugi", splitView.Classes);
        Assert.Contains("sastrugi-split-view", splitView.Classes);
    }

    [Fact]
    public void SastrugiDrawer_has_sky_classes()
    {
        var drawer = new SastrugiDrawer();
        Assert.Contains("sastrugi", drawer.Classes);
        Assert.Contains("sastrugi-drawer", drawer.Classes);
    }

    [Fact]
    public void SastrugiPageHeader_has_sky_classes()
    {
        var header = new SastrugiPageHeader();
        Assert.Contains("sastrugi", header.Classes);
        Assert.Contains("sastrugi-page-header", header.Classes);
    }

    [Fact]
    public void SastrugiCommandBarItem_exposes_bindable_properties()
    {
        var item = new SastrugiCommandBarItem
        {
            Label = "Save",
            IconKind = SastrugiIconKind.Check,
            ToolTip = "Save changes",
            IsVisible = true,
        };

        Assert.Equal("Save", item.Label);
        Assert.Equal(SastrugiIconKind.Check, item.IconKind);
        Assert.Equal("Save changes", item.ToolTip);
        Assert.True(item.IsVisible);
    }

    [Fact]
    public void SastrugiStatusBar_text_and_progress_properties_roundtrip()
    {
        var statusBar = new SastrugiStatusBar
        {
            Text = "3 items selected",
            Progress = 42,
        };

        Assert.Equal("3 items selected", statusBar.Text);
        Assert.Equal(42, statusBar.Progress);
    }

    [Fact]
    public void SastrugiSplitView_defaults_to_inline_open_left_pane()
    {
        var splitView = new SastrugiSplitView();

        Assert.True(splitView.IsPaneOpen);
        Assert.Equal(SastrugiSplitViewDisplayMode.Inline, splitView.DisplayMode);
        Assert.Equal(SastrugiSplitViewPanePlacement.Left, splitView.PanePlacement);
        Assert.Equal(280, splitView.OpenPaneLength);
    }

    [Fact]
    public void SastrugiDrawer_defaults_to_closed_left_placement()
    {
        var drawer = new SastrugiDrawer();

        Assert.False(drawer.IsOpen);
        Assert.False(drawer.IsHitTestVisible);
        Assert.Equal(SastrugiDrawerPlacement.Left, drawer.Placement);
        Assert.Equal(320, drawer.DrawerWidth);
    }

    [Fact]
    public void SastrugiPageHeader_title_and_subtitle_roundtrip()
    {
        var header = new SastrugiPageHeader
        {
            Title = "Customers",
            Subtitle = "Manage customer records",
            IsBackButtonVisible = true,
        };

        Assert.Equal("Customers", header.Title);
        Assert.Equal("Manage customer records", header.Subtitle);
        Assert.True(header.IsBackButtonVisible);
    }

    [Fact]
    public void SastrugiCommandBar_accepts_primary_commands()
    {
        var bar = new SastrugiCommandBar();
        bar.PrimaryCommands.Add(new SastrugiCommandBarItem { Label = "New" });
        bar.SecondaryCommands.Add(new SastrugiCommandBarItem { Label = "Refresh" });
        bar.OverflowCommands.Add(new SastrugiCommandBarItem { Label = "Export" });

        Assert.Single(bar.PrimaryCommands);
        Assert.Single(bar.SecondaryCommands);
        Assert.Single(bar.OverflowCommands);
    }
}
