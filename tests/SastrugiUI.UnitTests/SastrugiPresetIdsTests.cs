using SastrugiUI.Themes.Sastrugi;

namespace SastrugiUI.UnitTests;

public class SastrugiPresetIdsTests
{
    [Fact]
    public void ContentFirstDark_id_is_stable() =>
        Assert.Equal("ContentFirstDark", SastrugiPresetIds.ContentFirstDark);

    [Fact]
    public void ContentFirstDark_uri_matches_preset_file() =>
        Assert.Contains("Presets/ContentFirstDark/ContentFirstDark.axaml", SastrugiPresetUris.ContentFirstDark);

    [Fact]
    public void ForgeEmber_id_is_stable() =>
        Assert.Equal("ForgeEmber", SastrugiPresetIds.ForgeEmber);

    [Fact]
    public void ForgeEmber_uri_matches_preset_file() =>
        Assert.Contains("Presets/ForgeEmber/ForgeEmber.axaml", SastrugiPresetUris.ForgeEmber);
}
