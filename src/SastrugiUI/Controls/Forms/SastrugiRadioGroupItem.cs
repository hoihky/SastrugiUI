namespace SastrugiUI.Controls;

/// <summary>Option in <see cref="SastrugiRadioGroup"/>.</summary>
public class SastrugiRadioGroupItem
{
    public string? Label { get; set; }

    public object? Value { get; set; }

    public bool IsEnabled { get; set; } = true;
}
