namespace SastrugiUI.DataGrid;

public sealed class SastrugiDataGridSortingEventArgs : EventArgs
{
    public SastrugiDataGridSortingEventArgs(SastrugiDataGridColumn column, SastrugiDataGridSortDirection newDirection)
    {
        Column = column;
        NewDirection = newDirection;
    }

    public SastrugiDataGridColumn Column { get; }

    public SastrugiDataGridSortDirection NewDirection { get; }
}
