using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.HeadlessTests;

public class AppChromeHeadlessTests
{
    [Fact]
    public void SastrugiSplitView_assigns_pane_and_detail_content()
    {
        var splitView = new SastrugiSplitView
        {
            PaneContent = "List",
            DetailContent = "Editor",
        };

        Assert.Equal("List", splitView.PaneContent);
        Assert.Equal("Editor", splitView.DetailContent);
    }

    [Fact]
    public void SastrugiCommandBar_title_property_roundtrips()
    {
        var bar = new SastrugiCommandBar { Title = "Inventory" };
        Assert.Equal("Inventory", bar.Title);
    }

    [Fact]
    public void SastrugiStatusBar_left_and_right_content_roundtrip()
    {
        var statusBar = new SastrugiStatusBar
        {
            LeftContent = "Connected",
            RightContent = "Ready",
        };

        Assert.Equal("Connected", statusBar.LeftContent);
        Assert.Equal("Ready", statusBar.RightContent);
    }

    [Fact]
    public void SastrugiPageHeader_back_visibility_defaults_false()
    {
        var header = new SastrugiPageHeader();
        Assert.False(header.IsBackButtonVisible);
    }

    [Fact]
    public void SastrugiDrawer_closed_event_can_be_raised()
    {
        var drawer = new SastrugiDrawer();
        var closed = false;
        drawer.Closed += (_, _) => closed = true;

        drawer.Show();
        drawer.Close();

        Assert.True(closed);
    }

    [Fact]
    public void SastrugiCommandBarItem_icon_kind_roundtrips()
    {
        var item = new SastrugiCommandBarItem { IconKind = SastrugiIconKind.Filter };
        Assert.Equal(SastrugiIconKind.Filter, item.IconKind);
    }
}
