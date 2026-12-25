using System.Windows.Input;

namespace BokhandelAdmin.Commands;

public class RelayCommands : ICommand
{
    private readonly Action<object?> _execute;

    public RelayCommands(Action<object?> execute)
    {
        _execute = execute;
    }

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        _execute(parameter);
    }

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }
}