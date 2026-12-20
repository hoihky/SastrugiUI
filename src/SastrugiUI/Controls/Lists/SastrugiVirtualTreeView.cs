namespace SastrugiUI.Controls;

/// <summary>
/// Virtualized hierarchical list with optional checkboxes. Reuses <see cref="CheckedListBox"/> flattening,
/// adapters, and <see cref="VirtualizingStackPanel"/> row recycling.
/// </summary>
public class SastrugiVirtualTreeView : CheckedListBox
{
    public SastrugiVirtualTreeView()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-virtual-tree");
        ShowCheckBoxes = false;
        SelectionMode = CheckedListBoxSelectionMode.Single;
        Indent = 20;
    }
}
