using System.Windows.Input;

namespace SastrugiUI.Controls;

internal sealed class SastrugiPaginationRelayCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool>? canExecute;

    public SastrugiPaginationRelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        this.execute = execute;
        this.canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => execute();

    public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
