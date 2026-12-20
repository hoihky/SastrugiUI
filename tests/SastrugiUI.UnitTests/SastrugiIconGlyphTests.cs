using SastrugiUI.Icons;

namespace SastrugiUI.UnitTests;

public class SastrugiIconGlyphTests
{
    public static IEnumerable<object[]> AllKinds()
    {
        foreach (SastrugiIconKind kind in Enum.GetValues<SastrugiIconKind>())
        {
            if (kind == SastrugiIconKind.None)
                continue;
            yield return new object[] { kind };
        }
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void Each_catalog_icon_has_path_data(SastrugiIconKind kind)
    {
        Assert.False(string.IsNullOrWhiteSpace(SastrugiIconGlyphs.TryGetPathData(kind)));
    }

    [Fact]
    public void Icon_sizes_match_design_tokens()
    {
        Assert.Equal(16, SastrugiIconGlyphs.ToPixels(SastrugiIconSize.Small));
        Assert.Equal(20, SastrugiIconGlyphs.ToPixels(SastrugiIconSize.Medium));
        Assert.Equal(24, SastrugiIconGlyphs.ToPixels(SastrugiIconSize.Large));
    }
}
