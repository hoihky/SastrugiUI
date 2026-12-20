using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;
using SastrugiUI.DataGrid;
using SastrugiUI.Samples.CrudListDetail.ViewModels;

namespace SastrugiUI.Samples.CrudListDetail.Views;

public partial class ShellWindow : Window
{
    public ShellWindow()
    {
        InitializeComponent();
        AddHandler(LoadedEvent, OnLoaded);
    }

    public SastrugiSnackbarHost SnackbarHost => SnackbarHostControl;

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (CustomerGrid.Columns.Count > 0)
            return;

        CustomerGrid.Columns.Add(new SastrugiDataGridColumn
        {
            Header = "Company",
            BindingPath = nameof(Models.CustomerRow.Company),
            Width = 180,
        });
        CustomerGrid.Columns.Add(new SastrugiDataGridColumn
        {
            Header = "Contact",
            BindingPath = nameof(Models.CustomerRow.ContactName),
            Width = 140,
        });
        CustomerGrid.Columns.Add(new SastrugiDataGridColumn
        {
            Header = "Email",
            BindingPath = nameof(Models.CustomerRow.Email),
            Width = 200,
        });
        CustomerGrid.Columns.Add(new SastrugiDataGridColumn
        {
            Header = "Status",
            BindingPath = nameof(Models.CustomerRow.Status),
            Width = 100,
        });
    }
}
