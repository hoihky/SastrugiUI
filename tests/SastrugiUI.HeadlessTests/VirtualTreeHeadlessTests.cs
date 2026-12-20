using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class VirtualTreeHeadlessTests
{
    [Fact]
    public void SastrugiVirtualTreeView_exposes_rows_collection()
    {
        var tree = new SastrugiVirtualTreeView();
        Assert.NotNull(tree.Rows);
        Assert.Empty(tree.Rows);
    }

    [Fact]
    public void ShowCheckBoxes_defaults_differ_between_tree_and_checked_list()
    {
        Assert.False(new SastrugiVirtualTreeView().ShowCheckBoxes);
        Assert.True(new CheckedListBox().ShowCheckBoxes);
    }
}
