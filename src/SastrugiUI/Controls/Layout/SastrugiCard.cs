using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace SastrugiUI.Controls;

/// <summary>Elevated surface container with optional header and footer.</summary>
[TemplatePart(SastrugiCard.PartRoot, typeof(Border))]
public class SastrugiCard : ContentControl
{
    public const string PartRoot = "PART_Root";
    public const string PartHeaderPresenter = "PART_HeaderPresenter";
    public const string PartFooterPresenter = "PART_FooterPresenter";

    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<SastrugiCard, object?>(nameof(Header));

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<SastrugiCard, IDataTemplate?>(nameof(HeaderTemplate));

    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<SastrugiCard, object?>(nameof(Footer));

    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.Register<SastrugiCard, IDataTemplate?>(nameof(FooterTemplate));

    public static readonly StyledProperty<bool> IsHoverableProperty =
        AvaloniaProperty.Register<SastrugiCard, bool>(nameof(IsHoverable));

    static SastrugiCard()
    {
        IsHoverableProperty.Changed.AddClassHandler<SastrugiCard>((card, _) => card.SyncHoverClass());
    }

    public SastrugiCard()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-card");
    }

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    public IDataTemplate? FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    public bool IsHoverable
    {
        get => GetValue(IsHoverableProperty);
        set => SetValue(IsHoverableProperty, value);
    }

    private void SyncHoverClass() => Classes.Set("sastrugi-card-hoverable", IsHoverable);
}
