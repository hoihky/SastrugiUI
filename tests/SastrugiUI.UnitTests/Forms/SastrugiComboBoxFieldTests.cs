using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiComboBoxFieldTests
{
    [Fact]
    public void Extends_sky_form_field()
    {
        var field = new SastrugiComboBoxField();
        Assert.IsAssignableFrom<SastrugiFormField>(field);
    }

    [Fact]
    public void Hosts_styled_combo_box()
    {
        var field = new SastrugiComboBoxField();
        Assert.IsType<ComboBox>(field.Content);
        Assert.Contains("sastrugi", field.ComboBox.Classes);
    }

    [Fact]
    public void SelectedItem_syncs_with_combo_box()
    {
        var items = new[] { "One", "Two", "Three" };
        var field = new SastrugiComboBoxField
        {
            ItemsSource = items,
            SelectedItem = "Two"
        };

        Assert.Equal("Two", field.ComboBox.SelectedItem);
        Assert.Equal("Two", field.SelectedItem);
    }

    [Fact]
    public void GetInputValue_returns_selected_item()
    {
        var field = new SastrugiComboBoxField
        {
            ItemsSource = new[] { "A", "B" },
            SelectedItem = "B"
        };

        Assert.Equal("B", field.GetInputValue());
    }

    [Fact]
    public void PlaceholderText_forwards_to_combo_box()
    {
        var field = new SastrugiComboBoxField { PlaceholderText = "Choose one" };
        Assert.Equal("Choose one", field.ComboBox.PlaceholderText);
    }
}
