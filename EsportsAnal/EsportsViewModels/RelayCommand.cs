namespace EsportsViewModels
{
    /// <summary>Команда с проверкой доступности</summary>
    public interface IUiCommand
    {
        /// <summary>Возникает при изменении доступности команды</summary>
        event Action? CanExecuteChanged;

        /// <summary>Проверяет доступность команды</summary>
        bool CanExecute();

        /// <summary>Выполняет команду</summary>
        void Execute();
    }

    /// <summary>Простая команда модели представления</summary>
    public sealed class RelayCommand : IUiCommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>Возникает при изменении доступности команды</summary>
        public event Action? CanExecuteChanged;

        /// <summary>Создает команду с действием и проверкой</summary>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>Проверяет доступность команды</summary>
        public bool CanExecute()
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>Выполняет команду при доступности</summary>
        public void Execute()
        {
            if (CanExecute())
                _execute();
        }

        /// <summary>Уведомляет об изменении доступности</summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke();
        }
    }
}
