using SastrugiUI.Controls;

namespace SastrugiUI.HeadlessTests;

public class FormsHeadlessTests
{
    [Fact]
    public void SastrugiFormField_validate_with_composite_validator()
    {
        var field = new SastrugiFormField
        {
            Content = new SastrugiSearchBox { Text = "bad" },
            Validator = new CompositeSastrugiValidator(
                SastrugiValidators.Required(),
                SastrugiValidators.MinLength(5, "Too short"))
        };

        Assert.False(field.Validate());
        Assert.Equal("Too short", field.ErrorMessage);

        ((SastrugiSearchBox)field.Content!).Text = "valid-query";
        Assert.True(field.Validate());
        Assert.Null(field.ErrorMessage);
    }

    [Fact]
    public void SastrugiRadioGroup_selected_value_roundtrip()
    {
        var group = new SastrugiRadioGroup();
        group.Items.Add(new SastrugiRadioGroupItem { Label = "Dark", Value = "dark" });
        group.Items.Add(new SastrugiRadioGroupItem { Label = "Light", Value = "light" });

        group.SelectedValue = "light";
        Assert.Equal("light", group.SelectedValue);
    }

    [Fact]
    public void SastrugiSlider_value_binding_roundtrip()
    {
        var slider = new SastrugiSlider { Minimum = 0, Maximum = 100, Value = 25 };
        slider.Value = 75;
        Assert.Equal(75, slider.Value);
    }

    [Fact]
    public void SastrugiPasswordBox_masks_text()
    {
        var password = new SastrugiPasswordBox { Text = "secret" };
        Assert.Equal('•', password.PasswordChar);
        Assert.Equal("secret", password.Text);
    }

    [Fact]
    public void SastrugiMaskedTextBox_phone_mask_roundtrip()
    {
        var masked = new SastrugiMaskedTextBox
        {
            MaskKind = SastrugiInputMaskKind.Phone,
            RawText = "5551234567"
        };

        Assert.Equal("(555) 123-4567", masked.Text);
        Assert.True(masked.IsMaskComplete);
    }

    [Fact]
    public void SastrugiNumericUpDown_clamps_value()
    {
        var numeric = new SastrugiNumericUpDown { Minimum = 0, Maximum = 10, Value = 15 };
        Assert.Equal(10, numeric.Value);
    }

    [Fact]
    public void SastrugiDateRangePicker_today_preset()
    {
        var picker = new SastrugiDateRangePicker();
        picker.SelectedPreset = SastrugiDateRangePreset.Today;
        Assert.Equal(DateTime.Today, picker.StartDate);
        Assert.Equal(DateTime.Today, picker.EndDate);
    }

    [Fact]
    public void SastrugiValidationSummary_collects_errors()
    {
        var summary = new SastrugiValidationSummary();
        summary.SetErrors([new SastrugiValidationSummaryItem("field", "Error message")]);
        Assert.True(summary.HasErrors);
        Assert.Single(summary.Items);
    }

    [Fact]
    public void SastrugiComboBoxField_selected_item_roundtrip()
    {
        var field = new SastrugiComboBoxField
        {
            ItemsSource = new[] { "A", "B" },
            SelectedItem = "A"
        };

        field.SelectedItem = "B";
        Assert.Equal("B", field.GetInputValue());
    }
}
