using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SastrugiUI.Controls;
using SastrugiUI.Demo.Mobile.Views;

namespace SastrugiUI.Demo.Mobile.Views.Demos;

public partial class MobileFeedbackDemo : UserControl
{
    public MobileFeedbackDemo()
    {
        InitializeComponent();
        SnackbarButton.Click += OnSnackbarClick;
        MessageButton.Click += OnMessageClick;
    }

    private void OnSnackbarClick(object? sender, RoutedEventArgs e)
    {
        var shell = this.GetVisualAncestors().OfType<MobileAppView>().FirstOrDefault();
        shell?.SnackbarHostControl.Enqueue("Saved to device.");
    }

    private async void OnMessageClick(object? sender, RoutedEventArgs e)
    {
        await SastrugiMessageBox.ShowInfoAsync(
            "This dialog uses SastrugiDialogHost on mobile.",
            title: "SastrugiUI");
    }
}
