namespace SastrugiUI.Controls;

/// <summary>Transient snackbar message shown by <see cref="SastrugiSnackbarHost"/>.</summary>
public sealed class SastrugiSnackbarMessage
{
    public SastrugiSnackbarMessage(string message, SastrugiFeedbackVariant variant, int durationMs)
    {
        Message = message;
        Variant = variant;
        DurationMs = durationMs;
    }

    public string Message { get; }

    public SastrugiFeedbackVariant Variant { get; }

    public int DurationMs { get; }
}
