using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed horizontal menu bar. Apply to top-level <see cref="Menu"/>.</summary>
public class SastrugiMenuBar : Menu
{
    public SastrugiMenuBar() => Classes.Add("sastrugi");
}
