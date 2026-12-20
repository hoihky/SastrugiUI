using System.Collections;

namespace SastrugiUI.Controls.Professional;

/// <summary>Resolves <see cref="ISastrugiDocument"/> instances from an <see cref="IEnumerable"/> items source.</summary>
internal static class SastrugiDocumentWellDocumentAccessor
{
    public static IReadOnlyList<ISastrugiDocument> Snapshot(IEnumerable? source)
    {
        if (source is null)
            return Array.Empty<ISastrugiDocument>();

        var list = new List<ISastrugiDocument>();
        foreach (var item in source)
        {
            if (TryAsDocument(item, out var document))
                list.Add(document);
        }

        return list;
    }

    public static bool TryAsDocument(object? item, out ISastrugiDocument document)
    {
        if (item is ISastrugiDocument skyDocument)
        {
            document = skyDocument;
            return true;
        }

        document = null!;
        return false;
    }

    public static IList? AsMutableList(IEnumerable? source)
    {
        if (source is not IList list || list.IsReadOnly || list.IsFixedSize)
            return null;
        return list;
    }

    public static bool ContainsDocument(IEnumerable? source, ISastrugiDocument document)
    {
        if (source is null)
            return false;
        foreach (var item in source)
        {
            if (TryAsDocument(item, out var candidate) && ReferenceEquals(candidate, document))
                return true;
        }

        return false;
    }

    public static int IndexOf(IEnumerable? source, ISastrugiDocument document)
    {
        if (source is null)
            return -1;

        var index = 0;
        foreach (var item in source)
        {
            if (!TryAsDocument(item, out var candidate))
                continue;
            if (ReferenceEquals(candidate, document))
                return index;
            index++;
        }

        return -1;
    }
}
