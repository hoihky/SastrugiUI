using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using SastrugiUI.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class MobileDemo : UserControl
{
    public MobileDemo()
    {
        DataContext = new MobileDemoViewModel();
        InitializeComponent();

        SastrugiActionSheet.Attach(SheetHost);
        SastrugiTouchTarget.SetEnsureTouchTarget(TouchButton, true);

        ActionSheetButton.Click += OnActionSheetClick;
        SheetButton.Click += OnSheetClick;
    }

    private async void OnActionSheetClick(object? sender, RoutedEventArgs e)
    {
        var index = await SastrugiActionSheet.ShowAsync([
            new SastrugiActionSheetItem { Title = "Share" },
            new SastrugiActionSheetItem { Title = "Rename" },
            new SastrugiActionSheetItem { Title = "Delete", IsDestructive = true },
        ], title: "Item actions", sheetHost: SheetHost);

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
        SheetHost.Title = "Filters";
        SheetHost.SheetContent = new StackPanel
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
        SheetHost.Show();
    }
}
