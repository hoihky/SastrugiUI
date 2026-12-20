using SastrugiUI.Controls;

namespace SastrugiUI.Samples.CrudListDetail.Services;

public interface ISnackbarHostAccessor
{
    SastrugiSnackbarHost Host { get; }

    void Attach(SastrugiSnackbarHost host);
}
