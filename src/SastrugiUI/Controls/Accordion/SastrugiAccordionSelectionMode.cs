namespace SastrugiUI.Controls;

/// <summary>How many <see cref="SastrugiAccordionItem"/> panels may be open at once.</summary>
public enum SastrugiAccordionSelectionMode
{
    /// <summary>Only one item may be expanded; expanding another collapses the rest.</summary>
    Single,

    /// <summary>Any number of items may be expanded.</summary>
    Multiple,
}
