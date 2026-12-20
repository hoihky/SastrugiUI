using Avalonia.Controls;
using Avalonia.Layout;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed <see cref="TabControl"/> (pill tab strip).</summary>
public class SastrugiTabView : TabControl
{
    static SastrugiTabView()
    {
        TabStripPlacementProperty.OverrideDefaultValue<SastrugiTabView>(Dock.Top);
    }
}
