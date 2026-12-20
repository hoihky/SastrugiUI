using System.ComponentModel;
using System.Windows.Input;
using Avalonia.Input;
using SastrugiUI.Controls;

namespace SastrugiUI.Demo.ViewModels;

/// <summary>MVVM sample for menu commands and accelerators.</summary>
public sealed class MenuDemoViewModel : INotifyPropertyChanged
{
    private string _status = "Use the menu bar, context menu, or flyout button.";

    public MenuDemoViewModel()
    {
        NewCommand = new RelayCommand(() => SetStatus("New"));
        OpenCommand = new RelayCommand(() => SetStatus("Open"));
        SaveCommand = new RelayCommand(() => SetStatus("Save"));
        CopyCommand = new RelayCommand(() => SetStatus("Copy"));
        PasteCommand = new RelayCommand(() => SetStatus("Paste"));
        DeleteCommand = new RelayCommand(() => SetStatus("Delete"));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Status
    {
        get => _status;
        private set
        {
            if (_status == value)
                return;
            _status = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }

    public ICommand NewCommand { get; }
    public ICommand OpenCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CopyCommand { get; }
    public ICommand PasteCommand { get; }
    public ICommand DeleteCommand { get; }

    public KeyGesture NewGesture => SastrugiMenuGestures.New;
    public KeyGesture OpenGesture => SastrugiMenuGestures.Open;
    public KeyGesture SaveGesture => SastrugiMenuGestures.Save;
    public KeyGesture CopyGesture => SastrugiMenuGestures.Copy;
    public KeyGesture PasteGesture => SastrugiMenuGestures.Paste;
    public KeyGesture DeleteGesture => SastrugiMenuGestures.Delete;

    private void SetStatus(string action) =>
        Status = $"{action} ({SastrugiAccelerator.Format(GetGesture(action))})";

    private KeyGesture? GetGesture(string action) => action switch
    {
        "New" => NewGesture,
        "Open" => OpenGesture,
        "Save" => SaveGesture,
        "Copy" => CopyGesture,
        "Paste" => PasteGesture,
        "Delete" => DeleteGesture,
        _ => null
    };

    private sealed class RelayCommand(Action execute) : ICommand
    {
#pragma warning disable CS0067
        public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
