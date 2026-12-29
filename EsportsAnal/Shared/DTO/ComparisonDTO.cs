using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared.DTO
{
    /// <summary>Хранит результат сравнения команд</summary>
    public class ComparisonDTO : INotifyPropertyChanged
    {
        private bool _success;
        private string _message = string.Empty;
        private string _teamAName = string.Empty;
        private string _teamBName = string.Empty;
        private string _winnerName = string.Empty;
        private double _winRateDiff;
        private MapStatDTO? _statA;
        private MapStatDTO? _statB;

        /// <summary>Сообщает об изменении свойств результата</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Показывает успешность сравнения</summary>
        public bool Success
        {
            get => _success;
            set => SetField(ref _success, value);
        }

        /// <summary>Текст результата или ошибки</summary>
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value ?? string.Empty);
        }

        /// <summary>Название первой команды</summary>
        public string TeamAName
        {
            get => _teamAName;
            set => SetField(ref _teamAName, value ?? string.Empty);
        }

        /// <summary>Название второй команды</summary>
        public string TeamBName
        {
            get => _teamBName;
            set => SetField(ref _teamBName, value ?? string.Empty);
        }

        /// <summary>Название победителя</summary>
        public string WinnerName
        {
            get => _winnerName;
            set => SetField(ref _winnerName, value ?? string.Empty);
        }

        /// <summary>Разница процентов побед</summary>
        public double WinRateDiff
        {
            get => _winRateDiff;
            set => SetField(ref _winRateDiff, value);
        }

        /// <summary>Статистика первой команды</summary>
        public MapStatDTO? StatA
        {
            get => _statA;
            set => SetField(ref _statA, value);
        }

        /// <summary>Статистика второй команды</summary>
        public MapStatDTO? StatB
        {
            get => _statB;
            set => SetField(ref _statB, value);
        }

        private void SetField<TValue>(
            ref TValue field,
            TValue value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<TValue>.Default.Equals(field, value))
                return;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
