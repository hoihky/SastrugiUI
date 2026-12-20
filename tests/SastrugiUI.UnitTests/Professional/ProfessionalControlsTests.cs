using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class ProfessionalControlsTests
{
    [Fact]
    public void PropertyGridItem_notifies_value_changes()
    {
        var item = new PropertyGridItem { Name = "Width", Value = 10, ValueType = typeof(int) };
        var changes = 0;
        item.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(PropertyGridItem.Value))
                changes++;
        };
        item.Value = 20;
        Assert.Equal(1, changes);
    }

    [Fact]
    public void SastrugiColorPicker_parses_hex_colors()
    {
        Assert.True(SastrugiColorPicker.TryParseHex("#FF8040", out var color));
        Assert.Equal(255, color.R);
    }

    [Fact]
    public void SastrugiColorPicker_hsv_conversion_is_stable()
    {
        var color = SastrugiColorPicker.ColorFromHsv(120, 1, 1);
        Assert.True(color.G > color.R);
    }

    [Fact]
    public void SastrugiDualRangeSlider_exposes_range_endpoints()
    {
        var slider = new SastrugiDualRangeSlider { RangeStart = 30, RangeEnd = 70 };
        Assert.Equal(30, slider.RangeStart);
        Assert.Equal(70, slider.RangeEnd);
    }

    [Fact]
    public void SastrugiTreeNodeItem_expansion_flag_toggles()
    {
        var node = new SastrugiTreeNodeItem { Header = "Root" };
        node.IsExpanded = true;
        Assert.True(node.IsExpanded);
    }

    [Fact]
    public void SastrugiWizardPage_can_block_progress()
    {
        var page = new SastrugiWizardPage { CanProceed = false };
        Assert.False(page.CanProceed);
    }

    [Fact]
    public void SastrugiImageViewer_zoom_is_clamped()
    {
        var viewer = new SastrugiImageViewer();
        viewer.Zoom = 100;
        Assert.True(viewer.Zoom <= 8);
    }

    [Fact]
    public void SastrugiTagEditor_tags_collection_accepts_strings()
    {
        var tags = new ObservableCollection<string> { "alpha" };
        var editor = new SastrugiTagEditor { Tags = tags };
        Assert.Equal("alpha", Assert.Single(tags));
        Assert.NotNull(editor.Tags);
    }

    [Fact]
    public void SastrugiStepper_selected_index_defaults_to_zero()
    {
        var stepper = new SastrugiStepper();
        Assert.Equal(0, stepper.SelectedIndex);
    }

    [Fact]
    public void SastrugiRichTextBox_text_property_round_trips()
    {
        var box = new SastrugiRichTextBox { Text = "Hello" };
        Assert.Equal("Hello", box.Text);
    }

    [Fact]
    public void DefaultPropertyGridEditorFactory_creates_checkbox_for_bool()
    {
        var factory = new DefaultPropertyGridEditorFactory();
        var editor = factory.CreateEditor(new PropertyGridItem { ValueType = typeof(bool), Value = true });
        Assert.IsType<Avalonia.Controls.CheckBox>(editor);
    }

    [Fact]
    public void SastrugiPropertyGrid_accepts_item_collection()
    {
        var grid = new SastrugiPropertyGrid
        {
            Items = new ObservableCollection<PropertyGridItem>
            {
                new() { Name = "Title", Value = "Demo", Category = "General", ValueType = typeof(string) },
            },
        };
        Assert.Single(grid.Items!.Cast<PropertyGridItem>());
    }

    [Fact]
    public void SastrugiPropertyGrid_show_grid_lines_defaults_true()
    {
        var grid = new SastrugiPropertyGrid();
        Assert.True(grid.ShowGridLines);
        grid.ShowGridLines = false;
        Assert.False(grid.ShowGridLines);
    }

    [Fact]
    public void SastrugiPropertyGrid_category_expansion_api()
    {
        var grid = new SastrugiPropertyGrid { CategoriesExpandedByDefault = true };
        Assert.True(grid.IsCategoryExpanded("General"));
        grid.SetCategoryExpanded("General", false);
        Assert.False(grid.IsCategoryExpanded("General"));
    }

    [Fact]
    public void SastrugiStepper_chrome_connector_length_defaults()
    {
        var chrome = new SastrugiStepperChrome();
        Assert.Equal(72, chrome.ConnectorLength);
        Assert.Equal(28, chrome.NodeDiameter);
    }

    [Fact]
    public void SastrugiRichTextMarkdown_renders_bold_and_italic_runs()
    {
        var preview = new TextBlock();
        SastrugiRichTextMarkdown.ApplyPreview(preview, "Say *hi* to **you**");

        Assert.Equal(4, preview.Inlines.Count);
        var italic = Assert.IsType<Run>(preview.Inlines[1]);
        Assert.Equal("hi", italic.Text);
        Assert.Equal(FontStyle.Italic, italic.FontStyle);
        var bold = Assert.IsType<Run>(preview.Inlines[3]);
        Assert.Equal("you", bold.Text);
        Assert.Equal(FontWeight.SemiBold, bold.FontWeight);
    }

    [Fact]
    public void SastrugiRichTextBox_show_live_preview_defaults_true()
    {
        var box = new SastrugiRichTextBox();
        Assert.True(box.ShowLivePreview);
    }
}
