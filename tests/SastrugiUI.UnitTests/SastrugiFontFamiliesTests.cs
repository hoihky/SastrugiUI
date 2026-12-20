using SastrugiUI.Fonts;

namespace SastrugiUI.UnitTests;

public class SastrugiFontFamiliesTests
{
    [Fact]
    public void Ui_stack_includes_inter_and_noto()
    {
        Assert.Contains("Inter", SastrugiFontFamilies.Ui, StringComparison.Ordinal);
        Assert.Contains("Noto Sans SC", SastrugiFontFamilies.Ui, StringComparison.Ordinal);
    }
}
