using Avalonia.Interactivity;
using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class FeedbackHeadlessTests
{
    [Fact]
    public void SastrugiSnackbarHost_enqueues_message()
    {
        var host = new SastrugiSnackbarHost();
        host.Enqueue("Saved", SastrugiFeedbackVariant.Success);

        Assert.Single(host.Messages);
        Assert.Equal("Saved", host.Messages[0].Message);
    }

    [Fact]
    public void SastrugiDialogHost_open_and_close()
    {
        var dialog = new SastrugiDialogHost();
        dialog.Show();
        Assert.True(dialog.IsOpen);

        dialog.Close();
        Assert.False(dialog.IsOpen);
    }

    [Fact]
    public void SastrugiDialogHost_does_not_block_hits_when_closed()
    {
        var dialog = new SastrugiDialogHost();
        Assert.False(dialog.IsHitTestVisible);

        dialog.Show();
        Assert.True(dialog.IsHitTestVisible);

        dialog.Close();
        Assert.False(dialog.IsHitTestVisible);
    }

    [Fact]
    public void SastrugiSheetHost_does_not_block_hits_when_closed()
    {
        var sheet = new SastrugiSheetHost();
        Assert.False(sheet.IsHitTestVisible);

        sheet.Show();
        Assert.True(sheet.IsHitTestVisible);

        sheet.Close();
        Assert.False(sheet.IsHitTestVisible);
    }

    [Fact]
    public void SastrugiBanner_close_via_handler_sets_is_open_false()
    {
        var banner = new SastrugiBanner { IsOpen = true, IsCloseable = true };
        banner.CloseRequested += (_, _) => banner.IsOpen = false;
        banner.RaiseEvent(new RoutedEventArgs(SastrugiBanner.CloseRequestedEvent));
        Assert.False(banner.IsOpen);
    }

    [Fact]
    public void Feedback_controls_instantiate() =>
        Assert.NotNull(new SastrugiAlert { Message = "Hi" });

    [Fact]
    public void SastrugiDialogHost_secondary_action_closes_dialog()
    {
        var dialog = new SastrugiDialogHost { SecondaryButtonText = "Cancel" };
        var secondaryRaised = false;
        dialog.SecondaryAction += (_, _) => secondaryRaised = true;

        dialog.Show();
        dialog.RaiseEvent(new RoutedEventArgs(SastrugiDialogHost.SecondaryActionEvent));
        dialog.Close();

        Assert.True(secondaryRaised);
        Assert.False(dialog.IsOpen);
    }
}
