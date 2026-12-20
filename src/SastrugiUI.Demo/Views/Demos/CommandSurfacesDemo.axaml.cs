using Avalonia.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class CommandSurfacesDemo : UserControl
{
    public CommandSurfacesDemo()
    {
        InitializeComponent();
        var vm = new CommandSurfacesDemoViewModel();
        DataContext = vm;
        Loaded += (_, _) =>
        {
            vm.Palette = Palette;
            vm.NotificationCenter = NotificationHost;
        };
    }
}
