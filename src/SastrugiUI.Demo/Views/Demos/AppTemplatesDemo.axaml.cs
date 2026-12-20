using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class AppTemplatesDemo : UserControl
{
    public AppTemplatesDemo()
    {
        InitializeComponent();
        DataContext = new AppTemplatesDemoViewModel();

        ListDetailPage.Loaded += OnListDetailPageLoaded;
    }

    private void OnListDetailPageLoaded(object? sender, RoutedEventArgs e)
    {
        if (sender is not SastrugiListDetailPage page)
            return;

        page.Loaded -= OnListDetailPageLoaded;
        page.AddHandler(SastrugiDrawer.ClosedEvent, OnDrawerClosed, RoutingStrategies.Bubble);
    }

    private void OnDrawerClosed(object? sender, RoutedEventArgs e)
    {
        if (DataContext is AppTemplatesDemoViewModel viewModel)
            viewModel.IsDrawerOpen = false;
    }
}
