namespace SastrugiUI.Controls;

/// <summary>Single form-level validation error for <see cref="SastrugiValidationSummary"/>.</summary>
public sealed class SastrugiValidationSummaryItem
{
    public SastrugiValidationSummaryItem()
    {
    }

    public SastrugiValidationSummaryItem(string fieldKey, string message)
    {
        FieldKey = fieldKey;
        Message = message;
    }

    public string FieldKey { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
