using System.Windows.Input;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests.Shell;

public class SastrugiPageHeaderTests
{
    [Fact]
    public void Back_requested_event_can_be_handled()
    {
        var header = new SastrugiPageHeader { IsBackButtonVisible = true };
        var raised = false;
        header.BackRequested += (_, _) => raised = true;

        header.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(SastrugiPageHeader.BackRequestedEvent));

        Assert.True(raised);
    }

    [Fact]
    public void Back_command_can_be_assigned()
    {
        var command = new TestCommand();
        var header = new SastrugiPageHeader
        {
            IsBackButtonVisible = true,
            BackCommand = command,
        };

        Assert.True(command.CanExecute(null));
        Assert.Equal(command, header.BackCommand);
    }

    [Fact]
    public void Action_content_accepts_arbitrary_content()
    {
        var header = new SastrugiPageHeader { ActionContent = "Actions" };
        Assert.Equal("Actions", header.ActionContent);
    }

    private sealed class TestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
        }
    }
}
