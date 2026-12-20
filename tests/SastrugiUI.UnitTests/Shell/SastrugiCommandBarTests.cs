using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.UnitTests.Shell;

public class SastrugiCommandBarTests
{
    [Fact]
    public void Title_property_roundtrips()
    {
        var bar = new SastrugiCommandBar { Title = "Documents" };
        Assert.Equal("Documents", bar.Title);
    }

    [Fact]
    public void Command_collections_are_mutable()
    {
        var bar = new SastrugiCommandBar();
        var item = new SastrugiCommandBarItem { Label = "Filter", IconKind = SastrugiIconKind.Filter };

        bar.PrimaryCommands.Add(item);

        Assert.Single(bar.PrimaryCommands);
        Assert.Same(item, bar.PrimaryCommands[0]);
    }

    [Fact]
    public void SastrugiCommandBarItem_command_property_roundtrips()
    {
        var item = new SastrugiCommandBarItem();
        Assert.Null(item.Command);
    }
}
