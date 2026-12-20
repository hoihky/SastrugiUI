using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class ListDemo : UserControl
{
    private ListDemoViewModel? _viewModel;

    public ListDemo()
    {
        InitializeComponent();
        DataContext = _viewModel = new ListDemoViewModel();
    }

    private void OnSelectionChanged(object? sender, CheckedListBoxSelectionChangedEventArgs e) =>
        _viewModel?.OnSelectionChanged(e.Item, e.IsSelected);

    private void OnCheckedChanged(object? sender, CheckedListBoxCheckedChangedEventArgs e) =>
        _viewModel?.OnCheckedChanged(e.Item, e.NewValue);
}
