using SastrugiUI.Controls;

namespace SastrugiUI.Samples.CrudListDetail.Services;

public interface ISnackbarNotifier
{
    void Show(string message, SastrugiFeedbackVariant variant = SastrugiFeedbackVariant.Neutral);
}
