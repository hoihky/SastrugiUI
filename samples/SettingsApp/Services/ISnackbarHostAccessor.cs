using SastrugiUI.Controls;

namespace SastrugiUI.Samples.SettingsApp.Services;

/// <summary>Provides the snackbar host after the shell window is created.</summary>
public interface ISnackbarHostAccessor
{
    SastrugiSnackbarHost Host { get; }

    void Attach(SastrugiSnackbarHost host);
}
