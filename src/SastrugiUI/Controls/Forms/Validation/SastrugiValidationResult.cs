namespace SastrugiUI.Controls;

/// <summary>Outcome of <see cref="ISastrugiValidator.Validate"/>.</summary>
public readonly record struct SastrugiValidationResult
{
    public static SastrugiValidationResult Valid { get; } = new(true, null);

    public SastrugiValidationResult(bool isValid, string? errorMessage)
    {
        IsValid = isValid;
        ErrorMessage = errorMessage;
    }

    public bool IsValid { get; }

    public string? ErrorMessage { get; }

    public static SastrugiValidationResult Invalid(string errorMessage) =>
        new(false, errorMessage);
}
