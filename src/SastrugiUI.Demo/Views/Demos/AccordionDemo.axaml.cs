using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.Demo.Views.Demos;

public partial class AccordionDemo : UserControl
{
    public AccordionDemo()
    {
        InitializeComponent();
        ModeCombo.ItemsSource = new[]
        {
            SastrugiAccordionSelectionMode.Single,
            SastrugiAccordionSelectionMode.Multiple,
        };
        ModeCombo.SelectedItem = SastrugiAccordionSelectionMode.Multiple;
        ModeCombo.SelectionChanged += (_, _) =>
        {
            if (ModeCombo.SelectedItem is SastrugiAccordionSelectionMode m)
                Accordion.SelectionMode = m;
        };
    }
}
