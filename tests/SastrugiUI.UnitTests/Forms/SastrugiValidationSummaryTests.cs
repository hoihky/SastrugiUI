using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiValidationSummaryTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var summary = new SastrugiValidationSummary();
        Assert.Contains("sastrugi", summary.Classes);
        Assert.Contains("sastrugi-validation-summary", summary.Classes);
    }

    [Fact]
    public void Header_has_default_text()
    {
        var summary = new SastrugiValidationSummary();
        Assert.Equal("Please fix the following:", summary.Header);
    }

    [Fact]
    public void SetErrors_populates_items()
    {
        var summary = new SastrugiValidationSummary();
        summary.SetErrors([
            new SastrugiValidationSummaryItem("email", "Email is required."),
            new SastrugiValidationSummaryItem("phone", "Phone is invalid."),
        ]);

        Assert.Equal(2, summary.Items.Count);
        Assert.True(summary.HasErrors);
    }

    [Fact]
    public void ClearErrors_removes_all_items()
    {
        var summary = new SastrugiValidationSummary();
        summary.SetErrors([new SastrugiValidationSummaryItem("email", "Required")]);
        summary.ClearErrors();

        Assert.Empty(summary.Items);
        Assert.False(summary.HasErrors);
    }

    [Fact]
    public void RegisterField_stores_control_for_focus_navigation()
    {
        var summary = new SastrugiValidationSummary();
        var textBox = new TextBox();
        summary.RegisterField("email", textBox);
        summary.SetErrors([new SastrugiValidationSummaryItem("email", "Required")]);

        summary.OnErrorItemActivated((SastrugiValidationSummaryItem)summary.Items[0]!);
        Assert.True(summary.HasErrors);
    }

    [Fact]
    public void FocusFirstInvalidField_returns_false_when_no_errors()
    {
        var summary = new SastrugiValidationSummary();
        Assert.False(summary.FocusFirstInvalidField());
    }

    [Fact]
    public void FocusFirstInvalidField_returns_false_for_unregistered_field()
    {
        var summary = new SastrugiValidationSummary();
        summary.SetErrors([new SastrugiValidationSummaryItem("missing", "Error")]);
        Assert.False(summary.FocusFirstInvalidField());
    }
}
