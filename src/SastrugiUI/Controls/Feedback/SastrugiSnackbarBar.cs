using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SastrugiUI.Controls;

/// <summary>Single snackbar surface (used by <see cref="SastrugiSnackbarHost"/> item template).</summary>
public class SastrugiSnackbarBar : TemplatedControl
{
    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<SastrugiSnackbarBar, string?>(nameof(Message));

    public static readonly StyledProperty<SastrugiFeedbackVariant> VariantProperty =
        AvaloniaProperty.Register<SastrugiSnackbarBar, SastrugiFeedbackVariant>(nameof(Variant), SastrugiFeedbackVariant.Neutral);

    static SastrugiSnackbarBar()
    {
        VariantProperty.Changed.AddClassHandler<SastrugiSnackbarBar>((b, _) => b.SyncVariantClass());
    }

    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public SastrugiFeedbackVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        SyncVariantClass();
    }

    private void SyncVariantClass()
    {
        foreach (var name in Enum.GetNames<SastrugiFeedbackVariant>())
            Classes.Remove($"sastrugi-feedback-{name.ToLowerInvariant()}");

        Classes.Add($"sastrugi-feedback-{Variant.ToString().ToLowerInvariant()}");
    }
}
