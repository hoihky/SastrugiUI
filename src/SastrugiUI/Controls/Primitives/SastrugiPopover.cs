using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed flyout for lightweight popover content (non-menu panels).</summary>
public class SastrugiPopover : Flyout
{
    public SastrugiPopover() => FlyoutPresenterClasses.Add("sastrugi");
}
