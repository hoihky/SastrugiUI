using Avalonia.Interactivity;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiMessageBoxTests
{
    [Fact]
    public async Task Confirm_primary_returns_primary_result()
    {
        var host = new SastrugiDialogHost();
        var task = SastrugiMessageBox.ConfirmAsync("Delete item?", dialogHost: host);
        host.RaiseEvent(new RoutedEventArgs(SastrugiDialogHost.PrimaryActionEvent));

        var result = await task;
        Assert.Equal(SastrugiMessageBoxResult.Primary, result);
    }

    [Fact]
    public async Task Confirm_secondary_returns_secondary_result()
    {
        var host = new SastrugiDialogHost();
        var task = SastrugiMessageBox.ConfirmAsync("Delete item?", dialogHost: host);

        host.RaiseEvent(new RoutedEventArgs(SastrugiDialogHost.SecondaryActionEvent));

        var result = await task;
        Assert.Equal(SastrugiMessageBoxResult.Secondary, result);
    }

    [Fact]
    public async Task Info_configures_alert_content()
    {
        var host = new SastrugiDialogHost();
        var task = SastrugiMessageBox.ShowInfoAsync("Saved.", dialogHost: host);

        Assert.IsType<SastrugiAlert>(host.DialogContent);
        var alert = (SastrugiAlert)host.DialogContent!;
        Assert.Equal("Saved.", alert.Message);
        Assert.Equal(SastrugiFeedbackVariant.Info, alert.Variant);

        host.RaiseEvent(new RoutedEventArgs(SastrugiDialogHost.PrimaryActionEvent));
        await task;
    }

    [Fact]
    public async Task Error_maps_to_danger_variant()
    {
        var host = new SastrugiDialogHost();
        var task = SastrugiMessageBox.ShowErrorAsync("Failed.", dialogHost: host);

        var alert = (SastrugiAlert)host.DialogContent!;
        Assert.Equal(SastrugiFeedbackVariant.Danger, alert.Variant);

        host.RaiseEvent(new RoutedEventArgs(SastrugiDialogHost.PrimaryActionEvent));
        await task;
    }

    [Fact]
    public async Task ShowAsync_without_host_throws()
    {
        SastrugiMessageBox.ResetForTests();
        await Assert.ThrowsAsync<InvalidOperationException>(() => SastrugiMessageBox.ShowInfoAsync("Hi"));
    }
}
