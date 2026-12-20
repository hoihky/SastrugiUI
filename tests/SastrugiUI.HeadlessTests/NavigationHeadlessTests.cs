using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class NavigationHeadlessTests
{
    [Fact]
    public void SastrugiNavigationView_selected_item_sets_content()
    {
        var nav = new SastrugiNavigationView();
        var item = new SastrugiNavigationViewItem { Label = "Home", Content = "Home page" };

        nav.SelectedItem = item;

        Assert.Equal(item, nav.SelectedItem);
        Assert.Equal("Home page", nav.Content);
    }

    [Fact]
    public void SastrugiBreadcrumb_separator_defaults_to_slash()
    {
        var breadcrumb = new SastrugiBreadcrumb();
        Assert.Equal("/", breadcrumb.Separator);

        breadcrumb.Separator = ">";
        Assert.Equal(">", breadcrumb.Separator);
    }
}
