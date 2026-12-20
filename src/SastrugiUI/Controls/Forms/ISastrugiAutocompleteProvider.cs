namespace SastrugiUI.Controls;

/// <summary>Async typeahead data source for <see cref="SastrugiAutocomplete"/>.</summary>
public interface ISastrugiAutocompleteProvider
{
    Task<IReadOnlyList<SastrugiAutocompleteItem>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default);
}
