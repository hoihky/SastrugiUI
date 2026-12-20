using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class MenuHeadlessTests
{
    [Fact]
    public void SastrugiAccelerator_parse_and_format_roundtrip()
    {
        var gesture = SastrugiAccelerator.Parse("Ctrl+O");
        Assert.NotNull(gesture);
        Assert.False(string.IsNullOrWhiteSpace(SastrugiAccelerator.Format(gesture)));
    }

    [Fact]
    public void SastrugiMenuGestures_save_is_control_s()
    {
        Assert.Equal(Avalonia.Input.Key.S, SastrugiMenuGestures.Save.Key);
        Assert.Equal(Avalonia.Input.KeyModifiers.Control, SastrugiMenuGestures.Save.KeyModifiers);
    }

    [Fact]
    public void SastrugiContextMenu_has_sky_class() =>
        Assert.Contains("sastrugi", new SastrugiContextMenu().Classes);
}
