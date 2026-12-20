namespace SastrugiUI.Controls.Professional;

/// <summary>Formats tab header text for a document (strategy for dirty markers and localization).</summary>
public interface ISastrugiDocumentTabTitleFormatter
{
    string Format(ISastrugiDocument document, string dirtySuffix);
}
