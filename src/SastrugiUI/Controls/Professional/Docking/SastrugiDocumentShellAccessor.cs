using System.Collections;

namespace SastrugiUI.Controls.Professional;

internal static class SastrugiDocumentShellAccessor
{
    public static SastrugiDocumentShellPlacement ToShellPlacement(SastrugiDockZone zone) =>
        zone switch
        {
            SastrugiDockZone.Left => SastrugiDocumentShellPlacement.Left,
            SastrugiDockZone.Right => SastrugiDocumentShellPlacement.Right,
            SastrugiDockZone.Bottom => SastrugiDocumentShellPlacement.Bottom,
            SastrugiDockZone.Float => SastrugiDocumentShellPlacement.Float,
            _ => SastrugiDocumentShellPlacement.Central,
        };

    public static SastrugiDockZone ToDockZone(SastrugiDocumentShellPlacement placement) =>
        placement switch
        {
            SastrugiDocumentShellPlacement.Left => SastrugiDockZone.Left,
            SastrugiDocumentShellPlacement.Right => SastrugiDockZone.Right,
            SastrugiDocumentShellPlacement.Bottom => SastrugiDockZone.Bottom,
            SastrugiDocumentShellPlacement.Float => SastrugiDockZone.Float,
            _ => SastrugiDockZone.Document,
        };

    public static IReadOnlyList<ISastrugiDocument> GetByPlacement(IEnumerable? source, SastrugiDocumentShellPlacement placement)
    {
        if (source is null)
            return Array.Empty<ISastrugiDocument>();

        var list = new List<ISastrugiDocument>();
        foreach (var item in source)
        {
            if (SastrugiDocumentWellDocumentAccessor.TryAsDocument(item, out var document)
                && document.ShellPlacement == placement)
                list.Add(document);
        }

        return list;
    }

    public static int IndexOf(IEnumerable? source, ISastrugiDocument document, SastrugiDocumentShellPlacement placement)
    {
        if (source is null)
            return -1;

        var index = 0;
        foreach (var item in source)
        {
            if (!SastrugiDocumentWellDocumentAccessor.TryAsDocument(item, out var candidate))
                continue;
            if (candidate.ShellPlacement != placement)
                continue;
            if (ReferenceEquals(candidate, document))
                return index;
            index++;
        }

        return -1;
    }

    public static int MapDocumentIndexToListIndex(IList list, int documentIndex, SastrugiDocumentShellPlacement placement)
    {
        var seen = 0;
        for (var i = 0; i < list.Count; i++)
        {
            if (!SastrugiDocumentWellDocumentAccessor.TryAsDocument(list[i], out var candidate))
                continue;
            if (candidate.ShellPlacement != placement)
                continue;
            if (seen == documentIndex)
                return i;
            seen++;
        }

        return list.Count;
    }
}
