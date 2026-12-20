using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiActionSheetTests
{
    [Fact]
    public async Task ShowAsync_returns_selected_index()
    {
        var host = new SastrugiSheetHost();
        var task = SastrugiActionSheet.ShowAsync([
            new SastrugiActionSheetItem { Title = "Share" },
            new SastrugiActionSheetItem { Title = "Delete", IsDestructive = true },
        ], title: "Actions", sheetHost: host);

        Assert.True(host.IsOpen);
        var root = Assert.IsType<StackPanel>(host.SheetContent);
        var share = root.Children.OfType<Button>().First(b => b.Content?.ToString() == "Share");
        share.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        var index = await task;
        Assert.Equal(0, index);
    }

    [Fact]
    public async Task ShowAsync_dismiss_via_host_close_returns_null()
    {
        var host = new SastrugiSheetHost();
        var task = SastrugiActionSheet.ShowAsync([
            new SastrugiActionSheetItem { Title = "Share" },
        ], sheetHost: host);

        Assert.True(host.IsOpen);
        host.Close();

        var index = await task;
        Assert.Null(index);
    }

    [Fact]
    public async Task ShowAsync_cancel_returns_null()
    {
        var host = new SastrugiSheetHost();
        var task = SastrugiActionSheet.ShowAsync([
            new SastrugiActionSheetItem { Title = "Share" },
        ], sheetHost: host);

        var root = Assert.IsType<StackPanel>(host.SheetContent);
        var cancel = root.Children.OfType<Button>().First(b => b.Content?.ToString() == "Cancel");
        cancel.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        var index = await task;
        Assert.Null(index);
    }
}
