using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiRadioGroupTests
{
    [Fact]
    public void SelectedValue_defaults_to_null()
    {
        var group = new SastrugiRadioGroup();
        Assert.Null(group.SelectedValue);
    }

    [Fact]
    public void Items_collection_accepts_group_items()
    {
        var group = new SastrugiRadioGroup();
        group.Items.Add(new SastrugiRadioGroupItem { Label = "A", Value = "a" });
        group.Items.Add(new SastrugiRadioGroupItem { Label = "B", Value = "b" });

        Assert.Equal(2, group.Items.Count);
    }

    [Fact]
    public void SelectedValue_can_be_set_to_item_value()
    {
        var group = new SastrugiRadioGroup
        {
            SelectedValue = "light"
        };

        Assert.Equal("light", group.SelectedValue);
    }

    [Fact]
    public void Orientation_defaults_to_vertical()
    {
        var group = new SastrugiRadioGroup();
        Assert.Equal(Avalonia.Layout.Orientation.Vertical, group.Orientation);
    }
}
