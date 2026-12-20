namespace SastrugiUI.DataGrid;

public sealed class SastrugiDataGridCellEditEventArgs : EventArgs
{
    public SastrugiDataGridCellEditEventArgs(long rowIndex, SastrugiDataGridColumn column, string newText)
    {
        RowIndex = rowIndex;
        Column = column;
        NewText = newText;
    }

    public long RowIndex { get; }

    public SastrugiDataGridColumn Column { get; }

    public string NewText { get; }
}
