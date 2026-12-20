using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace SastrugiUI.Controls;

/// <summary>Inline alert for status messages (info, success, warning, error).</summary>
public class SastrugiAlert : TemplatedControl
{
    public const string CloseButtonPartName = "PART_CloseButton";

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<SastrugiAlert, string?>(nameof(Title));

    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<SastrugiAlert, string?>(nameof(Message));

    public static readonly StyledProperty<SastrugiFeedbackVariant> VariantProperty =
        AvaloniaProperty.Register<SastrugiAlert, SastrugiFeedbackVariant>(nameof(Variant), SastrugiFeedbackVariant.Neutral);

    public static readonly StyledProperty<bool> IsCloseableProperty =
        AvaloniaProperty.Register<SastrugiAlert, bool>(nameof(IsCloseable));

    public static readonly RoutedEvent<RoutedEventArgs> CloseRequestedEvent =
        RoutedEvent.Register<SastrugiAlert, RoutedEventArgs>(nameof(CloseRequested), RoutingStrategies.Bubble);

    private Button? _closeButton;

    static SastrugiAlert()
    {
        VariantProperty.Changed.AddClassHandler<SastrugiAlert>((a, _) => a.SyncVariantClass());
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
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

    public bool IsCloseable
    {
        get => GetValue(IsCloseableProperty);
        set => SetValue(IsCloseableProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? CloseRequested
    {
        add => AddHandler(CloseRequestedEvent, value);
        remove => RemoveHandler(CloseRequestedEvent, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        SyncVariantClass();

        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClick;

        _closeButton = e.NameScope.Find(CloseButtonPartName) as Button;
        if (_closeButton is not null)
            _closeButton.Click += OnCloseClick;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) =>
        RaiseEvent(new RoutedEventArgs(CloseRequestedEvent));

    private void SyncVariantClass()
    {
        foreach (var name in Enum.GetNames<SastrugiFeedbackVariant>())
            Classes.Remove($"sastrugi-feedback-{name.ToLowerInvariant()}");

        Classes.Add($"sastrugi-feedback-{Variant.ToString().ToLowerInvariant()}");
    }
}
