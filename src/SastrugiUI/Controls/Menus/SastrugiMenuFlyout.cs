using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary>Sastrugi-themed flyout menu (e.g. attached to a toolbar button).</summary>
public class SastrugiMenuFlyout : MenuFlyout
{
    public SastrugiMenuFlyout() => FlyoutPresenterClasses.Add("sastrugi");
}
