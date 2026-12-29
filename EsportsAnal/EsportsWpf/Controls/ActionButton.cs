using System.Windows.Controls;
using EsportsViewModels;

namespace EsportsWpf.Controls
{
    /// <summary>Кнопка для запуска типизированной команды</summary>
    public sealed class ActionButton : Button
    {
        private IUiCommand? _actionCommand;

        /// <summary>Команда выполняемая при нажатии</summary>
        public IUiCommand? ActionCommand
        {
            get => _actionCommand;
            set
            {
                if (_actionCommand != null)
                    _actionCommand.CanExecuteChanged -= UpdateCanExecute;

                _actionCommand = value;

                if (_actionCommand != null)
                    _actionCommand.CanExecuteChanged += UpdateCanExecute;

                UpdateCanExecute();
            }
        }

        /// <summary>Выполняет доступную команду при нажатии</summary>
        protected override void OnClick()
        {
            if (_actionCommand != null && _actionCommand.CanExecute())
                _actionCommand.Execute();

            base.OnClick();
        }

        private void UpdateCanExecute()
        {
            IsEnabled = _actionCommand == null || _actionCommand.CanExecute();
        }
    }
}
