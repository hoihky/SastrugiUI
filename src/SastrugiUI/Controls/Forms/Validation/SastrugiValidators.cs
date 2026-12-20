using System.Globalization;
using System.Text.RegularExpressions;

namespace SastrugiUI.Controls;

/// <summary>Factory methods for common <see cref="ISastrugiValidator"/> implementations.</summary>
public static class SastrugiValidators
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Rejects null, empty, or whitespace-only values.</summary>
    public static ISastrugiValidator Required(string errorMessage = "This field is required.") =>
        new DelegateSastrugiValidator(value =>
            value switch
            {
                null => SastrugiValidationResult.Invalid(errorMessage),
                string text when string.IsNullOrWhiteSpace(text) => SastrugiValidationResult.Invalid(errorMessage),
                _ => SastrugiValidationResult.Valid
            });

    /// <summary>Requires a string at least <paramref name="minLength"/> characters.</summary>
    public static ISastrugiValidator MinLength(int minLength, string? errorMessage = null) =>
        new DelegateSastrugiValidator(value =>
        {
            var text = value?.ToString() ?? string.Empty;
            return text.Length >= minLength
                ? SastrugiValidationResult.Valid
                : SastrugiValidationResult.Invalid(
                    errorMessage ?? $"Enter at least {minLength} characters.");
        });

    /// <summary>Requires a string at most <paramref name="maxLength"/> characters.</summary>
    public static ISastrugiValidator MaxLength(int maxLength, string? errorMessage = null) =>
        new DelegateSastrugiValidator(value =>
        {
            var text = value?.ToString() ?? string.Empty;
            return text.Length <= maxLength
                ? SastrugiValidationResult.Valid
                : SastrugiValidationResult.Invalid(
                    errorMessage ?? $"Enter at most {maxLength} characters.");
        });

    /// <summary>Requires a string matching a basic email pattern.</summary>
    public static ISastrugiValidator Email(string errorMessage = "Enter a valid email address.") =>
        new DelegateSastrugiValidator(value =>
        {
            var text = value?.ToString() ?? string.Empty;
            return EmailPattern.IsMatch(text)
                ? SastrugiValidationResult.Valid
                : SastrugiValidationResult.Invalid(errorMessage);
        });

    /// <summary>Requires a numeric value within an inclusive range.</summary>
    public static ISastrugiValidator Range(double minimum, double maximum, string? errorMessage = null) =>
        new DelegateSastrugiValidator(value =>
        {
            if (!TryToDouble(value, out var number))
                return SastrugiValidationResult.Invalid(errorMessage ?? "Enter a number.");

            return number >= minimum && number <= maximum
                ? SastrugiValidationResult.Valid
                : SastrugiValidationResult.Invalid(
                    errorMessage ?? $"Enter a value between {minimum} and {maximum}.");
        });

    /// <summary>Wraps a custom validation delegate.</summary>
    public static ISastrugiValidator Create(Func<object?, SastrugiValidationResult> validate) =>
        new DelegateSastrugiValidator(validate);

    private static bool TryToDouble(object? value, out double number)
    {
        switch (value)
        {
            case double d:
                number = d;
                return true;
            case float f:
                number = f;
                return true;
            case int i:
                number = i;
                return true;
            case long l:
                number = l;
                return true;
            case decimal m:
                number = (double)m;
                return true;
            case string text when double.TryParse(
                text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var parsed):
                number = parsed;
                return true;
            default:
                number = 0;
                return false;
        }
    }

    private sealed class DelegateSastrugiValidator(Func<object?, SastrugiValidationResult> validate) : ISastrugiValidator
    {
        public SastrugiValidationResult Validate(object? value) => validate(value);
    }
}
