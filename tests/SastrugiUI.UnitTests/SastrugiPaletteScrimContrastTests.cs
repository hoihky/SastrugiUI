using SastrugiUI.Core.Theming;

namespace SastrugiUI.UnitTests;

public class SastrugiPaletteScrimContrastTests
{
    public static IEnumerable<object[]> PaletteFiles =>
    [
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Dark.axaml"],
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.Light.axaml"],
        ["src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiPalette.HighContrast.axaml"],
    ];

    [Theory]
    [MemberData(nameof(PaletteFiles))]
    public void Scrim_is_defined_for_overlay_use(string palettePath)
    {
        var palette = SastrugiPaletteAxamlReader.LoadPalette(palettePath);
        Assert.True(palette.ContainsKey(SastrugiPaletteKeys.Scrim), palettePath);
    }
}
