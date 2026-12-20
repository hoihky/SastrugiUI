using Avalonia;
using Avalonia.iOS;
using Foundation;
using SastrugiUI.Demo.Mobile;
using SastrugiUI.Fonts;

namespace SastrugiUI.Demo.iOS;

[Register(nameof(AppDelegate))]
public class AppDelegate : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
        base.CustomizeAppBuilder(builder)
            .ConfigureSastrugiFonts();
}
