using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class MenuControlsTests
{
    [Fact]
    public void Menu_controls_instantiate()
    {
        Assert.NotNull(new SastrugiMenuBar());
        Assert.NotNull(new SastrugiContextMenu());
        Assert.NotNull(new SastrugiMenuFlyout());
    }

    [Fact]
    public void SastrugiMenuBar_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiMenuBar().Classes);

    [Fact]
    public void SastrugiContextMenu_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiContextMenu().Classes);

    [Fact]
    public void SastrugiMenuFlyout_adds_presenter_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiMenuFlyout().FlyoutPresenterClasses);

    [Fact]
    public void SastrugiAcceleratorFormatConverter_formats_gesture()
    {
        var text = SastrugiAcceleratorFormatConverter.Instance.Convert(
            SastrugiMenuGestures.Save,
            typeof(string),
            null,
            System.Globalization.CultureInfo.InvariantCulture);

        Assert.IsType<string>(text);
        Assert.False(string.IsNullOrWhiteSpace((string)text!));
    }
}
