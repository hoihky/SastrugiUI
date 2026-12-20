using SastrugiUI.Controls;

namespace SastrugiUI.Samples.CrudListDetail.Services;

public sealed class SnackbarNotifier : ISnackbarNotifier
{
    private readonly ISnackbarHostAccessor hostAccessor;

    public SnackbarNotifier(ISnackbarHostAccessor hostAccessor)
    {
        this.hostAccessor = hostAccessor;
    }

    public void Show(string message, SastrugiFeedbackVariant variant = SastrugiFeedbackVariant.Neutral) =>
        hostAccessor.Host.Enqueue(message, variant);
}
