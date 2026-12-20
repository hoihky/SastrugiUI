using Avalonia.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class ProfessionalDemo : UserControl
{
    public ProfessionalDemo()
    {
        InitializeComponent();
        var vm = new ProfessionalDemoViewModel();
        DataContext = vm;
        Loaded += (_, _) =>
        {
            vm.RichTextTarget = RichEditor;
            vm.DockManager = DockManagerHost;
        };
    }
}
