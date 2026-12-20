using Avalonia;
using Avalonia.Controls;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.UnitTests;

public class SastrugiDensityApplicatorTests
{
    [Fact]
    public void Compact_sets_button_min_height_override()
    {
        var app = new Application();
        SastrugiDensityApplicator.Apply(app, SastrugiDensity.Compact);

        Assert.Equal(32.0, app.Resources[SastrugiDensityKeys.ButtonMinHeight]);
    }

    [Fact]
    public void Comfortable_clears_compact_overrides()
    {
        var app = new Application();
        SastrugiDensityApplicator.Apply(app, SastrugiDensity.Compact);
        SastrugiDensityApplicator.Apply(app, SastrugiDensity.Comfortable);

        Assert.False(app.Resources.ContainsKey(SastrugiDensityKeys.ButtonMinHeight));
    }
}
