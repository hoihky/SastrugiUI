using Avalonia;
using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Horizontal breadcrumb trail.</summary>
public class SastrugiBreadcrumb : ItemsControl
{
    public static readonly StyledProperty<string> SeparatorProperty =
        AvaloniaProperty.Register<SastrugiBreadcrumb, string>(nameof(Separator), "/");

    public string Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }
}
