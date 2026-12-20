using Avalonia.Controls;
using SastrugiUI.Controls;

namespace SastrugiUI.Samples.SettingsApp.Views;

public partial class ShellWindow : Window
{
    public ShellWindow()
    {
        InitializeComponent();
    }

    public SastrugiSnackbarHost SnackbarHost => SnackbarHostControl;
}
