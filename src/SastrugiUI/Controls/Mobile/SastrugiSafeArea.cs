using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.VisualTree;

namespace SastrugiUI.Controls;

/// <summary>Applies device safe-area insets as padding around content.</summary>
public class SastrugiSafeArea : ContentControl
{
    public static readonly StyledProperty<bool> ApplyTopProperty =
        AvaloniaProperty.Register<SastrugiSafeArea, bool>(nameof(ApplyTop), true);

    public static readonly StyledProperty<bool> ApplyBottomProperty =
        AvaloniaProperty.Register<SastrugiSafeArea, bool>(nameof(ApplyBottom), true);

    public static readonly StyledProperty<bool> ApplyLeftProperty =
        AvaloniaProperty.Register<SastrugiSafeArea, bool>(nameof(ApplyLeft), true);

    public static readonly StyledProperty<bool> ApplyRightProperty =
        AvaloniaProperty.Register<SastrugiSafeArea, bool>(nameof(ApplyRight), true);

    private IInsetsManager? insetsManager;

    static SastrugiSafeArea()
    {
        ApplyTopProperty.Changed.AddClassHandler<SastrugiSafeArea>((control, _) => control.RefreshInsets());
        ApplyBottomProperty.Changed.AddClassHandler<SastrugiSafeArea>((control, _) => control.RefreshInsets());
        ApplyLeftProperty.Changed.AddClassHandler<SastrugiSafeArea>((control, _) => control.RefreshInsets());
        ApplyRightProperty.Changed.AddClassHandler<SastrugiSafeArea>((control, _) => control.RefreshInsets());
    }

    public SastrugiSafeArea()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-safe-area");
    }

    public bool ApplyTop
    {
        get => GetValue(ApplyTopProperty);
        set => SetValue(ApplyTopProperty, value);
    }

    public bool ApplyBottom
    {
        get => GetValue(ApplyBottomProperty);
        set => SetValue(ApplyBottomProperty, value);
    }

    public bool ApplyLeft
    {
        get => GetValue(ApplyLeftProperty);
        set => SetValue(ApplyLeftProperty, value);
    }

    public bool ApplyRight
    {
        get => GetValue(ApplyRightProperty);
        set => SetValue(ApplyRightProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        DetachInsets();
        insetsManager = TopLevel.GetTopLevel(this)?.InsetsManager;
        if (insetsManager is null)
            return;

        insetsManager.SafeAreaChanged += OnSafeAreaChanged;
        ApplyInsets(insetsManager.SafeAreaPadding);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DetachInsets();
        Padding = default;
        base.OnDetachedFromVisualTree(e);
    }

    private void DetachInsets()
    {
        if (insetsManager is null)
            return;

        insetsManager.SafeAreaChanged -= OnSafeAreaChanged;
        insetsManager = null;
    }

    private void OnSafeAreaChanged(object? sender, EventArgs e) => RefreshInsets();

    private void RefreshInsets()
    {
        if (insetsManager is null)
            return;

        ApplyInsets(insetsManager.SafeAreaPadding);
    }

    private void ApplyInsets(Thickness safeArea)
    {
        Padding = new Thickness(
            ApplyLeft ? safeArea.Left : 0,
            ApplyTop ? safeArea.Top : 0,
            ApplyRight ? safeArea.Right : 0,
            ApplyBottom ? safeArea.Bottom : 0);
    }
}
