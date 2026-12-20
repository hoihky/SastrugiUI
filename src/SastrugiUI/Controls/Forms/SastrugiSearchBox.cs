using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Search text field with leading icon styling.</summary>
public class SastrugiSearchBox : TextBox
{
    public SastrugiSearchBox()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-search");
    }
}
