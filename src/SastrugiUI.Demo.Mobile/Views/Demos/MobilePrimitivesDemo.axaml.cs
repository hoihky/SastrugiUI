using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using SastrugiUI.Controls;
using SastrugiUI.Demo.Mobile.Views;

namespace SastrugiUI.Demo.Mobile.Views.Demos;

public partial class MobilePrimitivesDemo : UserControl
{
    public MobilePrimitivesDemo()
    {
        InitializeComponent();

        SastrugiTouchTarget.SetEnsureTouchTarget(TouchButton, true);
        ActionSheetButton.Click += OnActionSheetClick;
        SheetButton.Click += OnSheetClick;
    }

    private MobileAppView? FindShell() =>
        this.GetVisualAncestors().OfType<MobileAppView>().FirstOrDefault();

    private async void OnActionSheetClick(object? sender, RoutedEventArgs e)
    {
        var shell = FindShell();
        if (shell is null)
            return;

        var index = await SastrugiActionSheet.ShowAsync([
            new SastrugiActionSheetItem { Title = "Share" },
            new SastrugiActionSheetItem { Title = "Rename" },
            new SastrugiActionSheetItem { Title = "Delete", IsDestructive = true },
        ], title: "Item actions", sheetHost: shell.SheetHost);

        ActionSheetResult.Text = index switch
        {
            null => "Cancelled",
            0 => "Share selected",
            1 => "Rename selected",
            2 => "Delete selected",
            _ => $"Selected index {index}",
        };
    }

    private void OnSheetClick(object? sender, RoutedEventArgs e)
    {
        var shell = FindShell();
        if (shell is null)
            return;

        shell.SheetHost.Title = "Filters";
        shell.SheetHost.SheetContent = new StackPanel
        {
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = "Status", FontWeight = FontWeight.SemiBold },
                new ComboBox
                {
                    Classes = { "sastrugi" },
                    ItemsSource = new[] { "All", "Active", "Archived" },
                    SelectedIndex = 0,
                },
                new Button
                {
                    Classes = { "sastrugi", "sastrugi-primary" },
                    Content = "Apply",
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                },
            },
        };
        shell.SheetHost.Show();
    }
}
