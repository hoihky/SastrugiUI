using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed tooltip surface.</summary>
public class SastrugiTooltip : ToolTip
{
    public SastrugiTooltip()
    {
        Classes.Add("sastrugi");
    }
}
