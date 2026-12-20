using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Password text field with masking and optional reveal.</summary>
public class SastrugiPasswordBox : TextBox
{
    static SastrugiPasswordBox()
    {
        PasswordCharProperty.OverrideDefaultValue<SastrugiPasswordBox>('•');
    }

    public SastrugiPasswordBox()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-password");
    }
}
