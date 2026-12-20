namespace SastrugiUI.Controls;

/// <summary>One row in a <see cref="SastrugiActionSheet"/>.</summary>
public sealed class SastrugiActionSheetItem
{
    public required string Title { get; init; }

    public bool IsDestructive { get; init; }

    public bool IsCancel { get; init; }
}
