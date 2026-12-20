namespace SastrugiUI.Controls.Professional;

public sealed class SastrugiWizardPage
{
    public string Title { get; init; } = "";

    public object? Content { get; init; }

    public bool CanProceed { get; set; } = true;
}
