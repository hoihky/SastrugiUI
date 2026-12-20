using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.VisualTree;
using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class CommandsThemedHeadlessTests
{
    private static readonly HeadlessUnitTestSession Session =
        HeadlessUnitTestSession.GetOrStartForAssembly(typeof(CommandsThemedHeadlessTests).Assembly);

    [Fact]
    public void SastrugiCommandPalette_template_exposes_search_and_results()
    {
        Session.Dispatch(() =>
        {
            var (palette, window) = CreatePalette();
            palette.Open();
            Assert.True(palette.IsOpen);

            var search = palette.GetVisualDescendants().OfType<TextBox>()
                .FirstOrDefault(t => t.Name == SastrugiCommandPalette.SearchPartName);
            var results = palette.GetVisualDescendants().OfType<ListBox>()
                .FirstOrDefault(t => t.Name == SastrugiCommandPalette.ResultsPartName);
            Assert.NotNull(search);
            Assert.NotNull(results);
            window.Close();
        }, CancellationToken.None);
    }

    [Fact]
    public void SastrugiCommandPalette_filters_results_in_template()
    {
        Session.Dispatch(() =>
        {
            var (palette, window) = CreatePalette();
            palette.Open();
            palette.SearchText = "save";
            Assert.Single(palette.FilteredItems);
            window.Close();
        }, CancellationToken.None);
    }

    [Fact]
    public void SastrugiDropDownButton_applies_theme_anchor()
    {
        Session.Dispatch(() =>
        {
            var button = new SastrugiDropDownButton
            {
                Width = 160,
                Content = "Actions",
            };
            button.Items.Add(new SastrugiDropDownMenuItem { Label = "Export" });
            var window = Show(button);
            var anchor = button.GetVisualDescendants().OfType<Button>()
                .FirstOrDefault(b => b.Name == SastrugiDropDownButton.AnchorPartName);
            Assert.NotNull(anchor);
            window.Close();
        }, CancellationToken.None);
    }

    [Fact]
    public void SastrugiSplitButton_applies_theme_primary_and_drop_down_parts()
    {
        Session.Dispatch(() =>
        {
            var split = new SastrugiSplitButton
            {
                Width = 200,
                PrimaryContent = "Save",
            };
            split.Items.Add(new SastrugiDropDownMenuItem { Label = "Save as…" });
            var window = Show(split);
            Assert.NotNull(split.GetVisualDescendants()
                .OfType<Button>()
                .FirstOrDefault(b => b.Name == SastrugiSplitButton.PrimaryPartName));
            Assert.NotNull(split.GetVisualDescendants()
                .OfType<Button>()
                .FirstOrDefault(b => b.Name == SastrugiSplitButton.DropDownPartName));
            window.Close();
        }, CancellationToken.None);
    }

    [Fact]
    public void SastrugiNotificationCenter_template_shows_unread_badge_after_push()
    {
        Session.Dispatch(() =>
        {
            var center = new SastrugiNotificationCenter { Width = 360, Height = 400 };
            var window = Show(center);
            center.Push("Build finished");
            Assert.Equal(1, center.UnreadCount);
            var badge = center.GetVisualDescendants().OfType<Border>()
                .FirstOrDefault(t => t.Name == SastrugiNotificationCenter.UnreadBadgePartName);
            Assert.NotNull(badge);
            Assert.True(badge!.IsVisible);
            window.Close();
        }, CancellationToken.None);
    }

    [Fact]
    public void SastrugiNotificationCenter_panel_toggles_with_is_panel_open()
    {
        Session.Dispatch(() =>
        {
            var center = new SastrugiNotificationCenter { Width = 360, Height = 400 };
            var window = Show(center);
            center.IsPanelOpen = true;
            Assert.True(center.IsPanelOpen);
            window.Close();
        }, CancellationToken.None);
    }

    private static (SastrugiCommandPalette Palette, Window Window) CreatePalette()
    {
        var palette = new SastrugiCommandPalette { Width = 640, Height = 480 };
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Open file", Keywords = "browse" });
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Save file", Keywords = "disk" });
        var window = Show(palette);
        return (palette, window);
    }

    private static Window Show(Control content)
    {
        var window = new Window
        {
            Width = 800,
            Height = 600,
            Content = content,
        };
        window.Show();
        content.Measure(new Size(content.Width, content.Height));
        content.Arrange(new Rect(0, 0, content.Width, content.Height));
        return window;
    }
}
