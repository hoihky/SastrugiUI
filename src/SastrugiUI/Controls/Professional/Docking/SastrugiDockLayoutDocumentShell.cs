using System.Collections;

namespace SastrugiUI.Controls.Professional;

internal static class SastrugiDockLayoutDocumentShell
{
    public static IReadOnlyList<SastrugiDocumentLayoutEntry> Capture(IEnumerable? documents)
    {
        if (documents is null)
            return Array.Empty<SastrugiDocumentLayoutEntry>();

        var list = new List<SastrugiDocumentLayoutEntry>();
        foreach (var item in documents)
        {
            if (!SastrugiDocumentWellDocumentAccessor.TryAsDocument(item, out var document))
                continue;
            list.Add(new SastrugiDocumentLayoutEntry
            {
                Id = document.Id,
                ShellPlacement = document.ShellPlacement,
                ShellDockBack = document.ShellDockBack,
                ShellFloatLeft = document.ShellFloatLeft,
                ShellFloatTop = document.ShellFloatTop,
            });
        }

        return list;
    }

    public static void Apply(IReadOnlyList<SastrugiDocumentLayoutEntry>? entries, IEnumerable? documents)
    {
        if (entries is null || entries.Count == 0 || documents is null)
            return;

        var map = entries.ToDictionary(e => e.Id);
        foreach (var item in documents)
        {
            if (!SastrugiDocumentWellDocumentAccessor.TryAsDocument(item, out var document))
                continue;
            if (!map.TryGetValue(document.Id, out var entry))
                continue;
            document.ShellPlacement = entry.ShellPlacement;
            document.ShellDockBack = entry.ShellDockBack;
            document.ShellFloatLeft = entry.ShellFloatLeft;
            document.ShellFloatTop = entry.ShellFloatTop;
        }
    }
}
