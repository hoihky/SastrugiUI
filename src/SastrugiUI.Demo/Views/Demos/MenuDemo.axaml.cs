using Avalonia.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class MenuDemo : UserControl
{
    public MenuDemo()
    {
        InitializeComponent();
        DataContext = new MenuDemoViewModel();
    }
}
