using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class LayoutControlsTests
{
    [Fact]
    public void Layout_controls_instantiate()
    {
        Assert.NotNull(new SastrugiCard());
        Assert.NotNull(new SastrugiDivider());
        Assert.NotNull(new SastrugiExpander());
        Assert.NotNull(new SastrugiResponsiveGrid());
    }

    [Fact]
    public void SastrugiCard_has_sky_classes()
    {
        var card = new SastrugiCard();
        Assert.Contains("sastrugi", card.Classes);
        Assert.Contains("sastrugi-card", card.Classes);
    }

    [Fact]
    public void SastrugiDivider_defaults_to_horizontal_orientation()
    {
        var divider = new SastrugiDivider();
        Assert.Equal(Avalonia.Layout.Orientation.Horizontal, divider.Orientation);
    }

    [Fact]
    public void SastrugiDivider_vertical_orientation_updates_property()
    {
        var divider = new SastrugiDivider { Orientation = Avalonia.Layout.Orientation.Vertical };
        Assert.Equal(Avalonia.Layout.Orientation.Vertical, divider.Orientation);
    }

    [Fact]
    public void SastrugiExpander_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiExpander().Classes);

    [Fact]
    public void SastrugiResponsiveGrid_has_spacing_defaults()
    {
        var grid = new SastrugiResponsiveGrid();
        Assert.Equal(16, grid.ColumnSpacing);
        Assert.Equal(16, grid.RowSpacing);
    }

    [Fact]
    public void SastrugiGridLayout_places_children_in_grid()
    {
        var grid = new Grid { Width = 1100, Height = 200 };
        SastrugiGridLayout.SetIsResponsive(grid, true);

        for (var i = 0; i < 6; i++)
            grid.Children.Add(new Border());

        SastrugiGridLayout.ApplyLayout(grid, 1100);

        Assert.Equal(5, grid.ColumnDefinitions.Count);
        Assert.True(grid.RowDefinitions.Count >= 1);
        Assert.Equal(0, Grid.GetRow(grid.Children[0]));
        Assert.Equal(0, Grid.GetColumn(grid.Children[0]));
        Assert.Equal(1, Grid.GetColumn(grid.Children[1]));
    }
}
