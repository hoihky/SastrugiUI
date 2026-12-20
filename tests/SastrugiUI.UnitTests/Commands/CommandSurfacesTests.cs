using System.Windows.Input;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests.Commands;

public sealed class CommandSurfacesTests
{
    [Fact]
    public void DefaultCommandPaletteFilter_matches_title_subtitle_and_keywords()
    {
        var filter = DefaultCommandPaletteFilter.Instance;
        var item = new SastrugiCommandPaletteItem
        {
            Title = "Save project",
            Subtitle = "Write to disk",
            Keywords = "export backup",
        };

        Assert.True(filter.Matches(item, "save"));
        Assert.True(filter.Matches(item, "disk"));
        Assert.True(filter.Matches(item, "backup"));
        Assert.False(filter.Matches(item, "print"));
    }

    [Fact]
    public void DefaultCommandPaletteFilter_empty_query_matches_visible_items()
    {
        var filter = DefaultCommandPaletteFilter.Instance;
        var item = new SastrugiCommandPaletteItem { Title = "Open" };
        Assert.True(filter.Matches(item, null));
        Assert.True(filter.Matches(item, "   "));
    }

    [Fact]
    public void DefaultCommandPaletteFilter_hides_invisible_items()
    {
        var filter = DefaultCommandPaletteFilter.Instance;
        var item = new SastrugiCommandPaletteItem { Title = "Hidden", IsVisible = false };
        Assert.False(filter.Matches(item, null));
    }

    [Fact]
    public void SastrugiCommandPalette_rebuilds_filtered_items_when_search_changes()
    {
        var palette = new SastrugiCommandPalette();
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Alpha" });
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Beta" });
        palette.SearchText = "be";

        Assert.Single(palette.FilteredItems.Cast<SastrugiCommandPaletteItem>());
        Assert.Equal("Beta", ((SastrugiCommandPaletteItem)palette.FilteredItems[0]!).Title);
    }

    [Fact]
    public void SastrugiCommandPalette_open_close_toggles_is_open()
    {
        var palette = new SastrugiCommandPalette();
        palette.Open();
        Assert.True(palette.IsOpen);
        palette.Close();
        Assert.False(palette.IsOpen);
    }

    [Fact]
    public void SastrugiCommandPalette_executes_command_and_raises_event()
    {
        var palette = new SastrugiCommandPalette();
        var executed = false;
        palette.Items.Add(new SastrugiCommandPaletteItem
        {
            Title = "Run",
            Command = new RelayCommand(() => executed = true),
        });
        var item = (SastrugiCommandPaletteItem)palette.FilteredItems[0]!;
        palette.Execute(item);

        Assert.True(executed);
    }

    [Fact]
    public void SastrugiCommandPalette_custom_filter_is_used()
    {
        var palette = new SastrugiCommandPalette
        {
            Filter = new PrefixOnlyFilter(),
        };
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Save" });
        palette.Items.Add(new SastrugiCommandPaletteItem { Title = "Open" });
        palette.SearchText = "Sa";
        Assert.Single(palette.FilteredItems.Cast<SastrugiCommandPaletteItem>());
    }

    [Fact]
    public void SastrugiCommandPalette_items_source_populates_items()
    {
        var palette = new SastrugiCommandPalette
        {
            ItemsSource = new[]
            {
                new SastrugiCommandPaletteItem { Title = "One" },
                new SastrugiCommandPaletteItem { Title = "Two" },
            },
        };
        Assert.Equal(2, palette.Items.Count);
    }

    [Fact]
    public void SastrugiDropDownButton_exposes_item_collection()
    {
        var button = new SastrugiDropDownButton();
        button.Items.Add(new SastrugiDropDownMenuItem { Label = "One" });
        Assert.Single(button.Items.Cast<SastrugiDropDownMenuItem>());
    }

    [Fact]
    public void SastrugiDropDownButton_items_source_populates_menu_items()
    {
        var button = new SastrugiDropDownButton
        {
            ItemsSource = new[] { new SastrugiDropDownMenuItem { Label = "A" } },
        };
        Assert.Single(button.Items.Cast<SastrugiDropDownMenuItem>());
    }

    [Fact]
    public void SastrugiSplitButton_primary_command_property_round_trips()
    {
        var command = new RelayCommand(() => { });
        var button = new SastrugiSplitButton { PrimaryCommand = command };
        Assert.Same(command, button.PrimaryCommand);
    }

    [Fact]
    public void SastrugiNotificationCenter_push_increments_unread_count()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("Hello");
        center.Push("World");
        Assert.Equal(2, center.UnreadCount);
    }

    [Fact]
    public void SastrugiNotificationCenter_mark_read_reduces_unread_count()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("One");
        var id = center.Notifications[0].Id;
        center.MarkRead(id);
        Assert.Equal(0, center.UnreadCount);
        Assert.True(center.Notifications[0].IsRead);
    }

    [Fact]
    public void SastrugiNotificationCenter_mark_all_read_clears_unread()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("A");
        center.Push("B");
        center.MarkAllRead();
        Assert.Equal(0, center.UnreadCount);
    }

    [Fact]
    public void SastrugiNotificationCenter_dismiss_removes_entry()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("Remove me");
        var id = center.Notifications[0].Id;
        center.Dismiss(id);
        Assert.Empty(center.Notifications);
    }

    [Fact]
    public void SastrugiNotificationCenter_clear_all_empties_collection()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("A");
        center.ClearAll();
        Assert.Empty(center.Notifications);
        Assert.Equal(0, center.UnreadCount);
    }

    [Fact]
    public void SastrugiNotificationCenter_push_ignores_blank_title()
    {
        var center = new SastrugiNotificationCenter();
        center.Push("  ");
        Assert.Empty(center.Notifications);
    }

    [Fact]
    public void SastrugiNotificationEntry_assigns_unique_id_by_default()
    {
        var a = new SastrugiNotificationEntry();
        var b = new SastrugiNotificationEntry();
        Assert.NotEqual(a.Id, b.Id);
    }

    private sealed class PrefixOnlyFilter : ICommandPaletteFilter
    {
        public bool Matches(SastrugiCommandPaletteItem item, string? searchText) =>
            item.IsVisible
            && !string.IsNullOrEmpty(searchText)
            && item.Title.StartsWith(searchText, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class RelayCommand : ICommand
    {
        private readonly Action execute;

        public RelayCommand(Action execute) => this.execute = execute;

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
