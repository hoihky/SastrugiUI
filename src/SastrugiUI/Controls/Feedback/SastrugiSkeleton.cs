using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SastrugiUI.Controls;

/// <summary>Pulsing placeholder block for loading states.</summary>
public class SastrugiSkeleton : TemplatedControl
{
    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<SastrugiSkeleton, bool>(nameof(IsActive), true);

    static SastrugiSkeleton()
    {
        WidthProperty.OverrideDefaultValue<SastrugiSkeleton>(120);
        HeightProperty.OverrideDefaultValue<SastrugiSkeleton>(16);
        MinHeightProperty.OverrideDefaultValue<SastrugiSkeleton>(8);
        CornerRadiusProperty.OverrideDefaultValue<SastrugiSkeleton>(new CornerRadius(6));
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
}
