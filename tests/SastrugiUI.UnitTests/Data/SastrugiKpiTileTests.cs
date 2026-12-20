using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiKpiTileTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var tile = new SastrugiKpiTile();
        Assert.Contains("sastrugi", tile.Classes);
        Assert.Contains("sastrugi-kpi-tile", tile.Classes);
    }

    [Fact]
    public void Label_value_and_delta_bind()
    {
        var tile = new SastrugiKpiTile
        {
            Label = "Revenue",
            Value = "$42",
            Delta = "+8%"
        };

        Assert.Equal("Revenue", tile.Label);
        Assert.Equal("$42", tile.Value);
        Assert.Equal("+8%", tile.Delta);
    }

    [Fact]
    public void DeltaTrend_sets_visual_classes()
    {
        var tile = new SastrugiKpiTile { DeltaTrend = SastrugiKpiDeltaTrend.Positive };
        Assert.Contains("sastrugi-kpi-tile-delta-positive", tile.Classes);

        tile.DeltaTrend = SastrugiKpiDeltaTrend.Negative;
        Assert.Contains("sastrugi-kpi-tile-delta-negative", tile.Classes);
        Assert.DoesNotContain("sastrugi-kpi-tile-delta-positive", tile.Classes);
    }

    [Fact]
    public void SparklineContent_accepts_custom_content()
    {
        var sparkline = new Border();
        var tile = new SastrugiKpiTile { SparklineContent = sparkline };
        Assert.Same(sparkline, tile.SparklineContent);
    }
}
