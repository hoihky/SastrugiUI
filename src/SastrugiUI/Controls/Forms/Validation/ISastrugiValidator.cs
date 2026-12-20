namespace SastrugiUI.Controls;

/// <summary>
/// Strategy for validating a single form value. Compose with <see cref="CompositeSastrugiValidator"/>
/// or use <see cref="SastrugiValidators"/> factories.
/// </summary>
public interface ISastrugiValidator
{
    /// <summary>Validates <paramref name="value"/> from a form input.</summary>
    SastrugiValidationResult Validate(object? value);
}
