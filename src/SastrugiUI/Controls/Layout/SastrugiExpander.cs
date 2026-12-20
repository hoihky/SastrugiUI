using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed single expand/collapse panel.</summary>
public class SastrugiExpander : Expander
{
    public SastrugiExpander()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-expander");
    }
}
