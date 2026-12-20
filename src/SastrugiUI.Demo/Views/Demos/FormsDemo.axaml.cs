using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class FormsDemo : UserControl
{
    public FormsDemo()
    {
        InitializeComponent();
        DataContext = new FormsDemoViewModel();
        ValidationSummary.RegisterField("email", EmailField);
    }

    private void OnValidateFormClick(object? sender, RoutedEventArgs e)
    {
        var emailValid = EmailField.Validate();
        var errors = new List<SastrugiValidationSummaryItem>();
        if (!emailValid)
            errors.Add(new SastrugiValidationSummaryItem("email", EmailField.ErrorMessage ?? "Email is invalid."));

        ValidationSummary.SetErrors(errors);
        if (!emailValid)
            ValidationSummary.FocusFirstInvalidField();
    }
}
