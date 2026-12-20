using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SastrugiUI.Controls;

/// <summary>Semi-transparent blocker shown over content during async work.</summary>
public class SastrugiLoadingOverlay : ContentControl
{
    public const string OverlayPartName = "PART_Overlay";

    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<SastrugiLoadingOverlay, bool>(nameof(IsLoading));

    public static readonly StyledProperty<string?> LoadingTextProperty =
        AvaloniaProperty.Register<SastrugiLoadingOverlay, string?>(nameof(LoadingText));

    public static readonly StyledProperty<bool> BlocksInputProperty =
        AvaloniaProperty.Register<SastrugiLoadingOverlay, bool>(nameof(BlocksInput), true);

    private Panel? overlay;

    static SastrugiLoadingOverlay()
    {
        IsLoadingProperty.Changed.AddClassHandler<SastrugiLoadingOverlay>((control, _) => control.SyncLoadingState());
        BlocksInputProperty.Changed.AddClassHandler<SastrugiLoadingOverlay>((control, _) => control.SyncLoadingState());
    }

    public SastrugiLoadingOverlay()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-loading-overlay");
    }

    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public string? LoadingText
    {
        get => GetValue(LoadingTextProperty);
        set => SetValue(LoadingTextProperty, value);
    }

    public bool BlocksInput
    {
        get => GetValue(BlocksInputProperty);
        set => SetValue(BlocksInputProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        overlay = e.NameScope.Find(OverlayPartName) as Panel;
        SyncLoadingState();
    }

    private void SyncLoadingState()
    {
        Classes.Set("sastrugi-loading-overlay-active", IsLoading);

        if (overlay is null)
            return;

        overlay.IsVisible = IsLoading;
        overlay.IsHitTestVisible = IsLoading && BlocksInput;
    }
}
