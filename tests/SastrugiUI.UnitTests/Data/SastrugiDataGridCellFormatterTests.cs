using SastrugiUI.DataGrid;

namespace SastrugiUI.UnitTests;

public class SastrugiDataGridCellFormatterTests
{
    [Fact]
    public void FormatCell_resolves_binding_path()
    {
        var row = new DemoRow { Index = 42, Label = "Test" };
        var column = new SastrugiDataGridColumn { Header = "Index", BindingPath = "Index" };

        Assert.Equal("42", SastrugiDataGridCellFormatter.FormatCell(row, column));
    }

    [Fact]
    public void ResolveValue_supports_nested_paths()
    {
        var row = new ParentRow { Child = new DemoRow { Label = "Nested" } };
        Assert.Equal("Nested", SastrugiDataGridCellFormatter.ResolveValue(row, "Child.Label"));
    }

    private sealed class DemoRow
    {
        public long Index { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    private sealed class ParentRow
    {
        public DemoRow Child { get; set; } = new();
    }
}
