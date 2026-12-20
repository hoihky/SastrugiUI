using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls;
using SastrugiUI.Demo.ViewModels;

namespace SastrugiUI.Demo.Views.Demos;

public partial class PickersDemo : UserControl
{
    public PickersDemo()
    {
        InitializeComponent();
        DataContext = new PickersDemoViewModel();
    }

    private async void OnOpenFileClick(object? sender, RoutedEventArgs e)
    {
        var file = await SastrugiFilePicker.OpenFileAsync(this, SastrugiFilePickerOptions.AllFiles("Select a file"));
        FilePickerResultText.Text = file is null ? "Open file cancelled." : $"Selected: {file.Path}";
    }

    private async void OnSaveFileClick(object? sender, RoutedEventArgs e)
    {
        var file = await SastrugiFilePicker.SaveFileAsync(
            this,
            new SastrugiFilePickerOptions
            {
                Title = "Save export",
                SuggestedFileName = "export.csv",
                FileTypes = SastrugiFilePickerOptions.CsvFiles().FileTypes,
            });

        FilePickerResultText.Text = file is null ? "Save file cancelled." : $"Save to: {file.Path}";
    }

    private async void OnOpenFolderClick(object? sender, RoutedEventArgs e)
    {
        var folder = await SastrugiFilePicker.OpenFolderAsync(this, new SastrugiFilePickerOptions { Title = "Select folder" });
        FilePickerResultText.Text = folder is null ? "Open folder cancelled." : $"Folder: {folder.Path}";
    }
}
