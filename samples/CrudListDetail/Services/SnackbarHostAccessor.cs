using SastrugiUI.Controls;

namespace SastrugiUI.Samples.CrudListDetail.Services;

public sealed class SnackbarHostAccessor : ISnackbarHostAccessor
{
    private SastrugiSnackbarHost? host;

    public SastrugiSnackbarHost Host =>
        host ?? throw new InvalidOperationException("Snackbar host has not been attached.");

    public void Attach(SastrugiSnackbarHost host) => this.host = host;
}
