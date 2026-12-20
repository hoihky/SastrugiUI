using System.Collections.ObjectModel;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDocumentWellControllerTests
{
    [Fact]
    public void Try_add_returns_false_when_items_source_not_mutable()
    {
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new[] { new SastrugiDocument("A") },
        };

        Assert.False(controller.TryAdd(new SastrugiDocument("B")));
    }

    [Fact]
    public void Try_move_returns_false_for_out_of_range_indices()
    {
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { new SastrugiDocument("Only") },
        };

        Assert.False(controller.TryMove(-1, 0));
        Assert.False(controller.TryMove(0, 5));
    }

    [Fact]
    public void Snapshot_ignores_non_document_items()
    {
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new ObservableCollection<object>
            {
                new SastrugiDocument("Doc"),
                "noise",
                42,
            },
        };

        Assert.Single(controller.Documents);
        Assert.Equal("Doc", controller.Documents[0].Title);
    }

    [Fact]
    public void Index_of_returns_negative_one_when_missing()
    {
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { new SastrugiDocument("A") },
        };

        Assert.Equal(-1, controller.IndexOf(new SastrugiDocument("B")));
    }

    [Fact]
    public void Contains_reflects_index_lookup()
    {
        var doc = new SastrugiDocument("A");
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { doc },
        };

        Assert.True(controller.Contains(doc));
        Assert.False(controller.Contains(new SastrugiDocument("Other")));
    }
}
