using System.Windows.Input;
using Avalonia.Controls;
using SastrugiUI.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.UnitTests;

public class SastrugiEmptyStateTests
{
    [Fact]
    public void Has_sky_classes()
    {
        var state = new SastrugiEmptyState();
        Assert.Contains("sastrugi", state.Classes);
        Assert.Contains("sastrugi-empty-state", state.Classes);
    }

    [Fact]
    public void Title_and_description_bind()
    {
        var state = new SastrugiEmptyState
        {
            Title = "No results",
            Description = "Try a different search term."
        };

        Assert.Equal("No results", state.Title);
        Assert.Equal("Try a different search term.", state.Description);
    }

    [Fact]
    public void IconKind_defaults_to_search()
    {
        var state = new SastrugiEmptyState();
        Assert.Equal(SastrugiIconKind.Search, state.IconKind);
    }

    [Fact]
    public void ActionText_and_command_bind()
    {
        var command = new TestCommand();
        var state = new SastrugiEmptyState
        {
            ActionText = "Create item",
            ActionCommand = command
        };

        Assert.Equal("Create item", state.ActionText);
        Assert.Same(command, state.ActionCommand);
    }

    [Fact]
    public void ActionContent_can_host_custom_control()
    {
        var button = new Button { Content = "Custom" };
        var state = new SastrugiEmptyState { ActionContent = button };
        Assert.Same(button, state.ActionContent);
    }

    private sealed class TestCommand : ICommand
    {
#pragma warning disable CS0067
        public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
        }
    }
}
