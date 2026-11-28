using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    // Comando para los botones
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;        // lo que hace el boton
        private readonly Predicate<object?>? _canExecute; // si el boton esta activado

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
