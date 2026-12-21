using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class NavigationHeadlessTests
{
    [Fact]
    public void SastrugiNavigationView_selected_item_sets_content()
    {
        var nav = new SastrugiNavigationView();
        var home = new SastrugiNavigationViewItem { Label = "Home", Content = "Home page" };
        var library = new SastrugiNavigationViewItem { Label = "Library", Content = "Library page" };
        nav.Items.Add(home);
        nav.Items.Add(library);

        nav.SelectedItem = home;

        Assert.Equal(home, nav.SelectedItem);
        Assert.Equal("Home page", nav.Content);
        Assert.Equal(0, nav.SelectedIndex);

        nav.SelectedIndex = 1;
        Assert.Equal(library, nav.SelectedItem);
        Assert.Equal("Library page", nav.Content);
    }

    [Fact]
    public void SastrugiNavigationViewItem_is_not_a_control() =>
        Assert.False(typeof(Avalonia.Controls.Control).IsAssignableFrom(typeof(SastrugiNavigationViewItem)));

    [Fact]
    public void SastrugiBreadcrumb_separator_defaults_to_slash()
    {
        var breadcrumb = new SastrugiBreadcrumb();
        Assert.Equal("/", breadcrumb.Separator);

        breadcrumb.Separator = ">";
        Assert.Equal(">", breadcrumb.Separator);
    }
}
