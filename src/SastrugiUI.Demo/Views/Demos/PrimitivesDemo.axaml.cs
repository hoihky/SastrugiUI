using Avalonia.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class PrimitivesDemo : UserControl
{
    public PrimitivesDemo()
    {
        InitializeComponent();
        DataContext = new PrimitivesDemoViewModel();
    }
}
