using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiMaskedTextBoxTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var box = new SastrugiMaskedTextBox();
        Assert.Contains("sastrugi", box.Classes);
        Assert.Contains("sastrugi-masked-text", box.Classes);
    }

    [Fact]
    public void Phone_mask_formats_raw_text()
    {
        var box = new SastrugiMaskedTextBox
        {
            MaskKind = SastrugiInputMaskKind.Phone,
            RawText = "5551234567"
        };

        Assert.Equal("(555) 123-4567", box.Text);
        Assert.True(box.IsMaskComplete);
    }

    [Fact]
    public void Credit_card_mask_formats_raw_text()
    {
        var box = new SastrugiMaskedTextBox
        {
            MaskKind = SastrugiInputMaskKind.CreditCard,
            RawText = "4111111111111111"
        };

        Assert.Equal("4111 1111 1111 1111", box.Text);
    }

    [Fact]
    public void Custom_mask_uses_provided_pattern()
    {
        var box = new SastrugiMaskedTextBox
        {
            MaskKind = SastrugiInputMaskKind.Custom,
            Mask = "99-aa",
            RawText = "12ab"
        };

        Assert.Equal("12-ab", box.Text);
    }

    [Fact]
    public void RawText_defaults_to_empty()
    {
        var box = new SastrugiMaskedTextBox();
        Assert.Equal(string.Empty, box.RawText);
    }
}
