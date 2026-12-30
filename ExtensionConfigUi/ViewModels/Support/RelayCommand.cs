using System;
using System.Windows.Input;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.ViewModels.Support;

/// <summary>A command that runs an action. It can always run.</summary>
internal sealed class RelayCommand : ICommand
{
    private readonly Action _execute;

    public RelayCommand(Action execute)
    {
        _execute = Guard.NotNull(execute, nameof(execute));
    }

    // ICommand needs the event. It never comes, because the answer of CanExecute does not change.
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) => _execute();
}
