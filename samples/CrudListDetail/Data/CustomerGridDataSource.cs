using SastrugiUI.DataGrid;
using SastrugiUI.Samples.CrudListDetail.Models;
using SastrugiUI.Samples.CrudListDetail.Services;

namespace SastrugiUI.Samples.CrudListDetail.Data;

/// <summary>Adapter between <see cref="ICustomerRepository"/> and <see cref="SastrugiVirtualDataGrid"/>.</summary>
public sealed class CustomerGridDataSource : IVirtualGridDataSource
{
    private readonly ICustomerRepository repository;
    private IReadOnlyList<CustomerRow> rows = Array.Empty<CustomerRow>();
    private string? searchQuery;

    public CustomerGridDataSource(ICustomerRepository repository)
    {
        this.repository = repository;
    }

    public long RowCount => rows.Count;

    public event EventHandler? StructureChanged;

    public string? SearchQuery
    {
        get => searchQuery;
        set
        {
            searchQuery = value;
            RefreshAsync().GetAwaiter().GetResult();
        }
    }

    public object? GetRow(long index) =>
        index >= 0 && index < rows.Count ? rows[(int)index] : null;

    public CustomerRow? GetRowModel(long index) =>
        index >= 0 && index < rows.Count ? rows[(int)index] : null;

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        var customers = await repository.ListAsync(searchQuery, cancellationToken).ConfigureAwait(false);
        rows = customers.Select(CustomerRow.FromCustomer).ToList();
        StructureChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ApplySort(SastrugiDataGridColumn? column, SastrugiDataGridSortDirection direction)
    {
        if (direction == SastrugiDataGridSortDirection.None || string.IsNullOrEmpty(column?.BindingPath))
        {
            RefreshAsync().GetAwaiter().GetResult();
            return;
        }

        var path = column.BindingPath;
        rows = direction == SastrugiDataGridSortDirection.Ascending
            ? rows.OrderBy(row => GetSortValue(row, path), StringComparer.OrdinalIgnoreCase).ToList()
            : rows.OrderByDescending(row => GetSortValue(row, path), StringComparer.OrdinalIgnoreCase).ToList();

        StructureChanged?.Invoke(this, EventArgs.Empty);
    }

    private static string GetSortValue(CustomerRow row, string path) => path switch
    {
        nameof(CustomerRow.Company) => row.Company,
        nameof(CustomerRow.ContactName) => row.ContactName,
        nameof(CustomerRow.Email) => row.Email,
        nameof(CustomerRow.Status) => row.Status,
        _ => string.Empty,
    };
}
