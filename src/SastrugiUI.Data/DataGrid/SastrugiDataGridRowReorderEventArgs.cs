namespace SastrugiUI.DataGrid;

public sealed class SastrugiDataGridRowReorderEventArgs : EventArgs
{
    public SastrugiDataGridRowReorderEventArgs(long rowIndex) => RowIndex = rowIndex;

    public long RowIndex { get; }
}
