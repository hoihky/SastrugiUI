using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class FormsControlsTests
{
    [Fact]
    public void Form_controls_instantiate()
    {
        Assert.NotNull(new SastrugiFormField());
        Assert.NotNull(new SastrugiRadioGroup());
        Assert.NotNull(new SastrugiRadioGroupItem());
        Assert.NotNull(new SastrugiSlider());
        Assert.NotNull(new SastrugiSearchBox());
        Assert.NotNull(new SastrugiPasswordBox());
        Assert.NotNull(new SastrugiMaskedTextBox());
        Assert.NotNull(new SastrugiNumericUpDown());
        Assert.NotNull(new SastrugiAutocomplete());
        Assert.NotNull(new SastrugiComboBoxField());
        Assert.NotNull(new SastrugiDateRangePicker());
        Assert.NotNull(new SastrugiValidationSummary());
        Assert.NotNull(new SastrugiEmptyState());
    }

    [Fact]
    public void SastrugiSearchBox_has_sky_classes()
    {
        var search = new SastrugiSearchBox();
        Assert.Contains("sastrugi", search.Classes);
        Assert.Contains("sastrugi-search", search.Classes);
    }

    [Fact]
    public void SastrugiPasswordBox_has_sky_classes_and_password_char()
    {
        var password = new SastrugiPasswordBox();
        Assert.Contains("sastrugi", password.Classes);
        Assert.Contains("sastrugi-password", password.Classes);
        Assert.Equal('•', password.PasswordChar);
    }
}
