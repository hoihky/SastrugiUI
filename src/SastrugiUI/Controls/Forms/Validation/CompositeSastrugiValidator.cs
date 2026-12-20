namespace SastrugiUI.Controls;

/// <summary>Runs validators in order and returns the first failure.</summary>
public sealed class CompositeSastrugiValidator : ISastrugiValidator
{
    private readonly IReadOnlyList<ISastrugiValidator> _validators;

    public CompositeSastrugiValidator(params ISastrugiValidator[] validators) =>
        _validators = validators;

    public CompositeSastrugiValidator(IEnumerable<ISastrugiValidator> validators) =>
        _validators = validators.ToList();

    public SastrugiValidationResult Validate(object? value)
    {
        foreach (var validator in _validators)
        {
            var result = validator.Validate(value);
            if (!result.IsValid)
                return result;
        }

        return SastrugiValidationResult.Valid;
    }
}
