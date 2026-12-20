namespace SastrugiUI.Controls;

/// <summary>Suggestion row for <see cref="SastrugiAutocomplete"/>.</summary>
public sealed class SastrugiAutocompleteItem
{
    public SastrugiAutocompleteItem()
    {
    }

    public SastrugiAutocompleteItem(string text, object? value = null)
    {
        Text = text;
        Value = value ?? text;
    }

    public string? Text { get; set; }

    public object? Value { get; set; }

    public string? Description { get; set; }
}
