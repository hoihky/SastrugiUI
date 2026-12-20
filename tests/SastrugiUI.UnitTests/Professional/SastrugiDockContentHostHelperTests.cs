using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDockContentHostHelperTests
{
    [Fact]
    public void Assign_moves_control_between_presenters()
    {
        var text = new TextBlock { Text = "Selection properties" };
        var first = new ContentPresenter();
        var second = new ContentPresenter();

        SastrugiDockContentHostHelper.Assign(first, text);
        Assert.Same(text, first.Content);

        SastrugiDockContentHostHelper.Assign(second, text);
        Assert.Null(first.Content);
        Assert.Same(text, second.Content);
    }
}
