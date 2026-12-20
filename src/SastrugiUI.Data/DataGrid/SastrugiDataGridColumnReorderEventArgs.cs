namespace SastrugiUI.DataGrid;

public sealed class SastrugiDataGridColumnReorderEventArgs : EventArgs
{
    public SastrugiDataGridColumnReorderEventArgs(SastrugiDataGridColumn column, int delta)
    {
        Column = column;
        Delta = delta;
    }

    public SastrugiDataGridColumn Column { get; }

    public int Delta { get; }
}
