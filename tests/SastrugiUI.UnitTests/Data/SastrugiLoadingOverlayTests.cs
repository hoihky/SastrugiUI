using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiLoadingOverlayTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var overlay = new SastrugiLoadingOverlay();
        Assert.Contains("sastrugi", overlay.Classes);
        Assert.Contains("sastrugi-loading-overlay", overlay.Classes);
    }

    [Fact]
    public void IsLoading_sets_active_class()
    {
        var overlay = new SastrugiLoadingOverlay { IsLoading = true };
        Assert.Contains("sastrugi-loading-overlay-active", overlay.Classes);

        overlay.IsLoading = false;
        Assert.DoesNotContain("sastrugi-loading-overlay-active", overlay.Classes);
    }

    [Fact]
    public void Content_and_loading_text_bind()
    {
        var overlay = new SastrugiLoadingOverlay
        {
            Content = new TextBlock { Text = "Body" },
            LoadingText = "Loading…"
        };

        Assert.IsType<TextBlock>(overlay.Content);
        Assert.Equal("Loading…", overlay.LoadingText);
    }

    [Fact]
    public void BlocksInput_defaults_to_true()
    {
        var overlay = new SastrugiLoadingOverlay();
        Assert.True(overlay.BlocksInput);
    }
}
