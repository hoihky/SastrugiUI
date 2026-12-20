using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiInputMaskTests
{
    [Theory]
    [InlineData(SastrugiInputMaskKind.Phone, "(999) 999-9999")]
    [InlineData(SastrugiInputMaskKind.CreditCard, "9999 9999 9999 9999")]
    public void ResolveMask_returns_builtin_patterns(SastrugiInputMaskKind kind, string expected)
    {
        Assert.Equal(expected, SastrugiInputMask.ResolveMask(kind, null));
    }

    [Fact]
    public void ResolveMask_uses_custom_mask_for_custom_kind()
    {
        Assert.Equal("aa-99", SastrugiInputMask.ResolveMask(SastrugiInputMaskKind.Custom, "aa-99"));
    }

    [Fact]
    public void Format_applies_phone_mask()
    {
        var formatted = SastrugiInputMask.Format("(999) 999-9999", "5551234567");
        Assert.Equal("(555) 123-4567", formatted);
    }

    [Fact]
    public void Format_applies_credit_card_mask()
    {
        var formatted = SastrugiInputMask.Format("9999 9999 9999 9999", "4111111111111111");
        Assert.Equal("4111 1111 1111 1111", formatted);
    }

    [Fact]
    public void ExtractRaw_strips_literals()
    {
        var raw = SastrugiInputMask.ExtractRaw("(999) 999-9999", "(555) 123-4567");
        Assert.Equal("5551234567", raw);
    }

    [Theory]
    [InlineData("(999) 999-9999", "5551234567", true)]
    [InlineData("(999) 999-9999", "55512", false)]
    [InlineData("", "anything", true)]
    public void IsComplete_checks_placeholder_count(string mask, string raw, bool expected)
    {
        Assert.Equal(expected, SastrugiInputMask.IsComplete(mask, raw));
    }

    [Theory]
    [InlineData(SastrugiInputMask.DigitPlaceholder, '5', true)]
    [InlineData(SastrugiInputMask.DigitPlaceholder, 'a', false)]
    [InlineData(SastrugiInputMask.LetterPlaceholder, 'A', true)]
    [InlineData(SastrugiInputMask.AnyPlaceholder, 'x', true)]
    public void MatchesPlaceholder_respects_kind(char placeholder, char input, bool expected)
    {
        Assert.Equal(expected, SastrugiInputMask.MatchesPlaceholder(placeholder, input));
    }
}
