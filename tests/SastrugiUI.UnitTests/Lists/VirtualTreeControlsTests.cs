using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class VirtualTreeControlsTests
{
    [Fact]
    public void SastrugiVirtualTreeView_instantiates() =>
        Assert.NotNull(new SastrugiVirtualTreeView());

    [Fact]
    public void SastrugiVirtualTreeView_has_sky_classes()
    {
        var tree = new SastrugiVirtualTreeView();
        Assert.Contains("sastrugi", tree.Classes);
        Assert.Contains("sastrugi-virtual-tree", tree.Classes);
    }

    [Fact]
    public void SastrugiVirtualTreeView_defaults_hide_checkboxes()
    {
        var tree = new SastrugiVirtualTreeView();
        Assert.False(tree.ShowCheckBoxes);
        Assert.Equal(CheckedListBoxSelectionMode.Single, tree.SelectionMode);
    }

    [Fact]
    public void CheckedListBox_defaults_show_checkboxes() =>
        Assert.True(new CheckedListBox().ShowCheckBoxes);

    [Fact]
    public void ShowCheckBoxes_can_be_toggled_on_virtual_tree()
    {
        var tree = new SastrugiVirtualTreeView { ShowCheckBoxes = true };
        Assert.True(tree.ShowCheckBoxes);
    }

    [Fact]
    public void CheckedListBox_exposes_enhancement_properties()
    {
        var list = new CheckedListBox
        {
            AllowReorder = true,
            AllowInlineEdit = true,
        };

        Assert.True(list.AllowReorder);
        Assert.True(list.AllowInlineEdit);
    }
}
