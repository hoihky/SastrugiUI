namespace SastrugiUI.Controls.Professional;

/// <summary>Appends <paramref name="dirtySuffix"/> when <see cref="ISastrugiDocument.IsDirty"/> is true.</summary>
public sealed class DefaultSastrugiDocumentTabTitleFormatter : ISastrugiDocumentTabTitleFormatter
{
    public string Format(ISastrugiDocument document, string dirtySuffix)
    {
        ArgumentNullException.ThrowIfNull(document);
        var title = string.IsNullOrWhiteSpace(document.Title) ? "Untitled" : document.Title.Trim();
        return document.IsDirty ? title + dirtySuffix : title;
    }
}
