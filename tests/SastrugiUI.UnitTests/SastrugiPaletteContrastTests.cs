using Avalonia.Media;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.UnitTests;

public class SastrugiPaletteContrastTests
{
    public static IEnumerable<object[]> PaletteFiles =>
    [
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Dark.axaml"],
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Light.axaml"],
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.HighContrast.axaml"],
    ];

    [Theory]
    [MemberData(nameof(PaletteFiles))]
    public void Primary_text_meets_AA_on_background_and_surface(string palettePath)
    {
        var p = SastrugiPaletteAxamlReader.LoadPalette(palettePath);
        var text = p[SastrugiPaletteKeys.TextPrimary];
        Assert.True(SastrugiContrast.MeetsAaText(text, p[SastrugiPaletteKeys.Background]), palettePath);
        Assert.True(SastrugiContrast.MeetsAaText(text, p[SastrugiPaletteKeys.Surface]), palettePath);
    }

    [Theory]
    [MemberData(nameof(PaletteFiles))]
    public void Secondary_text_meets_AA_on_background_and_surface(string palettePath)
    {
        var p = SastrugiPaletteAxamlReader.LoadPalette(palettePath);
        var text = p[SastrugiPaletteKeys.TextSecondary];
        Assert.True(SastrugiContrast.MeetsAaText(text, p[SastrugiPaletteKeys.Background]), palettePath);
        Assert.True(SastrugiContrast.MeetsAaText(text, p[SastrugiPaletteKeys.Surface]), palettePath);
    }

    [Theory]
    [MemberData(nameof(PaletteFiles))]
    public void On_accent_meets_AA_on_accent(string palettePath)
    {
        var p = SastrugiPaletteAxamlReader.LoadPalette(palettePath);
        Assert.True(
            SastrugiContrast.MeetsAaText(p[SastrugiPaletteKeys.OnAccent], p[SastrugiPaletteKeys.Accent]),
            palettePath);
    }

    [Theory]
    [MemberData(nameof(PaletteFiles))]
    public void Border_and_focus_ring_meet_AA_UI_on_surface(string palettePath)
    {
        var p = SastrugiPaletteAxamlReader.LoadPalette(palettePath);
        var surface = p[SastrugiPaletteKeys.Surface];
        Assert.True(SastrugiContrast.MeetsAaUi(p[SastrugiPaletteKeys.Border], surface), palettePath);
        Assert.True(SastrugiContrast.MeetsAaUi(p[SastrugiPaletteKeys.FocusRing], surface), palettePath);
    }
}
