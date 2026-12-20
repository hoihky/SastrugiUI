using SastrugiUI.Samples.SettingsApp.Models;

namespace SastrugiUI.Samples.SettingsApp.Services;

/// <summary>Persists the settings document (repository abstraction).</summary>
public interface ISettingsStore
{
    Task<SettingsDocument> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(SettingsDocument document, CancellationToken cancellationToken = default);
}
