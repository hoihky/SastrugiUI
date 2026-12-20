using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests.Shell;

public class AppTemplateTests
{
    [Fact]
    public void App_template_pages_instantiate()
    {
        Assert.NotNull(new SastrugiSettingsPage());
        Assert.NotNull(new SastrugiListDetailPage());
        Assert.NotNull(new SastrugiFormPage());
    }

    [Fact]
    public void SastrugiSettingsPage_has_sky_classes()
    {
        var page = new SastrugiSettingsPage();
        Assert.Contains("sastrugi", page.Classes);
        Assert.Contains("sastrugi-settings-page", page.Classes);
    }

    [Fact]
    public void SastrugiListDetailPage_has_sky_classes()
    {
        var page = new SastrugiListDetailPage();
        Assert.Contains("sastrugi", page.Classes);
        Assert.Contains("sastrugi-list-detail-page", page.Classes);
    }

    [Fact]
    public void SastrugiFormPage_has_sky_classes()
    {
        var page = new SastrugiFormPage();
        Assert.Contains("sastrugi", page.Classes);
        Assert.Contains("sastrugi-form-page", page.Classes);
    }

    [Fact]
    public void SastrugiSettingsPage_footer_and_commands_roundtrip()
    {
        var page = new SastrugiSettingsPage
        {
            SaveButtonText = "Apply",
            ResetButtonText = "Discard",
            IsFooterVisible = true,
            NavigationContent = "Nav",
            FooterContent = "Footer",
        };

        Assert.Equal("Apply", page.SaveButtonText);
        Assert.Equal("Discard", page.ResetButtonText);
        Assert.True(page.IsFooterVisible);
        Assert.Equal("Nav", page.NavigationContent);
        Assert.Equal("Footer", page.FooterContent);
    }

    [Fact]
    public void SastrugiFormPage_form_content_uses_content_attribute()
    {
        var page = new SastrugiFormPage
        {
            Title = "Create item",
            Subtitle = "Required fields marked",
            FormContent = "Fields",
        };

        Assert.Equal("Create item", page.Title);
        Assert.Equal("Required fields marked", page.Subtitle);
        Assert.Equal("Fields", page.FormContent);
    }

    [Fact]
    public void SastrugiListDetailPage_exposes_split_view_and_drawer_properties()
    {
        var page = new SastrugiListDetailPage
        {
            Title = "Orders",
            Subtitle = "Fulfillment queue",
            CommandBarTitle = "Operations",
            PaneContent = "List",
            DetailContent = "Detail",
            IsPaneOpen = true,
            OpenPaneLength = 240,
            DisplayMode = SastrugiSplitViewDisplayMode.Inline,
            StatusText = "Ready",
            IsDrawerOpen = false,
            DrawerTitle = "Filters",
            DrawerPlacement = SastrugiDrawerPlacement.Right,
            DrawerWidth = 300,
        };

        Assert.Equal("Orders", page.Title);
        Assert.Equal("Operations", page.CommandBarTitle);
        Assert.Equal("List", page.PaneContent);
        Assert.Equal(240, page.OpenPaneLength);
        Assert.Equal("Filters", page.DrawerTitle);
        Assert.Equal(300, page.DrawerWidth);
    }

    [Fact]
    public void SastrugiListDetailPage_accepts_primary_commands()
    {
        var page = new SastrugiListDetailPage();
        page.PrimaryCommands.Add(new SastrugiCommandBarItem { Label = "New" });

        Assert.Single(page.PrimaryCommands);
    }

    [Fact]
    public void SastrugiListDetailPage_drawer_closed_syncs_is_drawer_open()
    {
        var page = new SastrugiListDetailPage { IsDrawerOpen = true };
        page.IsDrawerOpen = false;

        Assert.False(page.IsDrawerOpen);
    }

    [Fact]
    public void SastrugiListDetailPage_is_drawer_open_defaults_false()
    {
        var page = new SastrugiListDetailPage();
        Assert.False(page.IsDrawerOpen);
    }

    [Fact]
    public void SastrugiListDetailPage_is_drawer_open_can_be_toggled()
    {
        var page = new SastrugiListDetailPage();
        page.IsDrawerOpen = true;
        Assert.True(page.IsDrawerOpen);
        page.IsDrawerOpen = false;
        Assert.False(page.IsDrawerOpen);
    }
}
