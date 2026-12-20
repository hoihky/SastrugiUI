using System.Collections;

namespace SastrugiUI.Controls.Professional;

/// <summary>
/// Document-well domain logic (selection, close, reorder) decoupled from the visual tree for testability.
/// </summary>
public sealed class SastrugiDocumentWellController
{
    private IEnumerable? itemsSource;
    private SastrugiDocumentShellPlacement placementFilter = SastrugiDocumentShellPlacement.Central;

    public IEnumerable? ItemsSource
    {
        get => itemsSource;
        set => itemsSource = value;
    }

    public SastrugiDocumentShellPlacement PlacementFilter
    {
        get => placementFilter;
        set => placementFilter = value;
    }

    public IReadOnlyList<ISastrugiDocument> Documents =>
        SastrugiDocumentShellAccessor.GetByPlacement(itemsSource, placementFilter);

    public ISastrugiDocument? GetDocumentAt(int index)
    {
        var docs = Documents;
        return index >= 0 && index < docs.Count ? docs[index] : null;
    }

    public int IndexOf(ISastrugiDocument document) =>
        SastrugiDocumentShellAccessor.IndexOf(itemsSource, document, placementFilter);

    public bool Contains(ISastrugiDocument document) => IndexOf(document) >= 0;

    public bool TryAdd(ISastrugiDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var list = SastrugiDocumentWellDocumentAccessor.AsMutableList(itemsSource);
        if (list is null)
            return false;
        if (SastrugiDocumentWellDocumentAccessor.ContainsDocument(itemsSource, document))
            return false;
        list.Add(document);
        return true;
    }

    public bool TryRemove(ISastrugiDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var list = SastrugiDocumentWellDocumentAccessor.AsMutableList(itemsSource);
        if (list is null)
            return false;

        for (var i = 0; i < list.Count; i++)
        {
            if (SastrugiDocumentWellDocumentAccessor.TryAsDocument(list[i], out var candidate)
                && ReferenceEquals(candidate, document))
            {
                list.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public bool TryMove(int oldIndex, int newIndex)
    {
        var list = SastrugiDocumentWellDocumentAccessor.AsMutableList(itemsSource);
        if (list is null)
            return false;

        var documents = Documents;
        if (oldIndex < 0 || oldIndex >= documents.Count || newIndex < 0 || newIndex >= documents.Count)
            return false;
        if (oldIndex == newIndex)
            return true;

        var fromListIndex = SastrugiDocumentShellAccessor.MapDocumentIndexToListIndex(list, oldIndex, placementFilter);
        var item = list[fromListIndex];
        if (!SastrugiDocumentWellDocumentAccessor.TryAsDocument(item, out _))
            return false;

        list.RemoveAt(fromListIndex);
        var toListIndex = SastrugiDocumentShellAccessor.MapDocumentIndexToListIndex(list, newIndex, placementFilter);
        list.Insert(toListIndex, item);
        return true;
    }

    public int ClampSelectionIndex(int selectedIndex, ISastrugiDocument? selectedDocument)
    {
        var count = Documents.Count;
        if (count == 0)
            return -1;

        if (selectedDocument is not null)
        {
            var index = IndexOf(selectedDocument);
            if (index >= 0)
                return index;
        }

        if (selectedIndex < 0)
            return 0;
        if (selectedIndex >= count)
            return count - 1;
        return selectedIndex;
    }

    public ISastrugiDocument? ResolveSelection(int selectedIndex, ISastrugiDocument? selectedDocument)
    {
        var index = ClampSelectionIndex(selectedIndex, selectedDocument);
        return index < 0 ? null : GetDocumentAt(index);
    }

}
