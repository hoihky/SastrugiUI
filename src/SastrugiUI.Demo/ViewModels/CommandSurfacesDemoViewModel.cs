using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.Demo.ViewModels;

public sealed class CommandSurfacesDemoViewModel : INotifyPropertyChanged
{
    private string status = "Interact with command surfaces below.";

    public CommandSurfacesDemoViewModel()
    {
        PaletteItems = new ObservableCollection<SastrugiCommandPaletteItem>
        {
            new()
            {
                Title = "New document",
                Subtitle = "Create a blank file",
                IconKind = SastrugiIconKind.Add,
                Command = new RelayCommand(() => Status = "Palette: New document"),
                Keywords = "create file",
            },
            new()
            {
                Title = "Save",
                Subtitle = "Persist changes",
                IconKind = SastrugiIconKind.Check,
                Command = new RelayCommand(() => Status = "Palette: Save"),
                Keywords = "disk export",
            },
        };

        ExportMenuItems =
        [
            new SastrugiDropDownMenuItem { Label = "Export PDF", Command = new RelayCommand(() => Status = "Exported PDF") },
            new SastrugiDropDownMenuItem { Label = "Export CSV", Command = new RelayCommand(() => Status = "Exported CSV") },
        ];

        OpenPaletteCommand = new RelayCommand(() => Palette?.Open());
        PushNotificationCommand = new RelayCommand(() =>
        {
            NotificationCenter?.Push("Build succeeded", "All tests passed.");
            Status = "Notification pushed";
        });
    }

    public ObservableCollection<SastrugiCommandPaletteItem> PaletteItems { get; }

    public ObservableCollection<SastrugiDropDownMenuItem> ExportMenuItems { get; }

    public ICommand OpenPaletteCommand { get; }

    public ICommand PushNotificationCommand { get; }

    public ICommand SavePrimaryCommand { get; } = new RelayCommand(() => { });

    public SastrugiCommandPalette? Palette { get; set; }

    public SastrugiNotificationCenter? NotificationCenter { get; set; }

    public string Status
    {
        get => status;
        private set
        {
            if (status == value)
                return;
            status = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private sealed class RelayCommand : ICommand
    {
        private readonly Action execute;

        public RelayCommand(Action execute) => this.execute = execute;

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
