using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.UnitTests;

public class SastrugiFabTests
{
    [Fact]
    public void Default_icon_is_add_and_classes_applied()
    {
        var fab = new SastrugiFab();
        Assert.Equal(SastrugiIconKind.Add, fab.Icon);
        Assert.True(fab.Classes.Contains("sastrugi"));
        Assert.True(fab.Classes.Contains("sastrugi-fab"));
        Assert.True(fab.HonorSafeArea);
    }

    [Fact]
    public void IsExtended_and_label_bind_for_mvvm()
    {
        var fab = new SastrugiFab
        {
            IsExtended = true,
            Label = "Compose",
        };

        Assert.True(fab.IsExtended);
        Assert.Equal("Compose", fab.Label);
    }
}
