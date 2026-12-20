using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class NavigationTests
{
    [Theory]
    [InlineData(1280, SastrugiNavigationDisplayMode.Expanded)]
    [InlineData(1024, SastrugiNavigationDisplayMode.Expanded)]
    [InlineData(900, SastrugiNavigationDisplayMode.Compact)]
    [InlineData(768, SastrugiNavigationDisplayMode.Compact)]
    [InlineData(600, SastrugiNavigationDisplayMode.Bottom)]
    [InlineData(360, SastrugiNavigationDisplayMode.Bottom)]
    public void ResolveNavigationDisplayMode_matches_breakpoints(double width, SastrugiNavigationDisplayMode expected) =>
        Assert.Equal(expected, SastrugiBreakpoint.ResolveNavigationDisplayMode(width));

    [Fact]
    public void Navigation_controls_instantiate()
    {
        Assert.NotNull(new SastrugiNavigationView());
        Assert.NotNull(new SastrugiTabView());
        Assert.NotNull(new SastrugiBreadcrumb());
        Assert.NotNull(new SastrugiNavigationViewItem { Label = "Test" });
    }

    [Fact]
    public void App_chrome_controls_instantiate()
    {
        Assert.NotNull(new SastrugiCommandBar());
        Assert.NotNull(new SastrugiStatusBar());
        Assert.NotNull(new SastrugiSplitView());
        Assert.NotNull(new SastrugiDrawer());
        Assert.NotNull(new SastrugiPageHeader());
    }

    [Fact]
    public void App_template_pages_instantiate()
    {
        Assert.NotNull(new SastrugiSettingsPage());
        Assert.NotNull(new SastrugiListDetailPage());
        Assert.NotNull(new SastrugiFormPage());
    }
}
