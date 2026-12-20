using SastrugiUI.Controls;

namespace SastrugiUI.Samples.SettingsApp.Services;

/// <summary>Facade over <see cref="SastrugiSnackbarHost"/> for view models.</summary>
public interface ISnackbarNotifier
{
    void Show(string message, SastrugiFeedbackVariant variant = SastrugiFeedbackVariant.Neutral);
}
