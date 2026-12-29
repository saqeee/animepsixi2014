using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace Shared.DTO
{
    /// <summary>Хранит данные матча турнирной сетки</summary>
    public class TournamentMatchDTO : INotifyPropertyChanged
    {
        private string? _teamAName = string.Empty;
        private string? _teamBName = string.Empty;
        private List<string> _teamAOptions = new List<string>();
        private List<string> _teamBOptions = new List<string>();
        private double _probabilityA;
        private double _probabilityB;
        private bool _hasPrediction;
        private bool _teamAIsWinner;
        private string? _winnerName = string.Empty;

        /// <summary>Сообщает об изменении свойств матча</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Название первой команды</summary>
        public string? TeamAName
        {
            get => _teamAName;
            set => SetField(ref _teamAName, value ?? string.Empty);
        }

        /// <summary>Название второй команды</summary>
        public string? TeamBName
        {
            get => _teamBName;
            set => SetField(ref _teamBName, value ?? string.Empty);
        }

        /// <summary>Допустимые варианты первой команды</summary>
        public List<string> TeamAOptions
        {
            get => _teamAOptions;
            set => SetField(ref _teamAOptions, value ?? new List<string>());
        }

        /// <summary>Допустимые варианты второй команды</summary>
        public List<string> TeamBOptions
        {
            get => _teamBOptions;
            set => SetField(ref _teamBOptions, value ?? new List<string>());
        }

        /// <summary>Вероятность победы первой команды</summary>
        public double ProbabilityA
        {
            get => _probabilityA;
            set => SetField(ref _probabilityA, value);
        }

        /// <summary>Вероятность победы второй команды</summary>
        public double ProbabilityB
        {
            get => _probabilityB;
            set => SetField(ref _probabilityB, value);
        }

        /// <summary>Показывает наличие прогноза матча</summary>
        public bool HasPrediction
        {
            get => _hasPrediction;
            set => SetField(ref _hasPrediction, value);
        }

        /// <summary>Показывает победу первой команды</summary>
        public bool TeamAIsWinner
        {
            get => _teamAIsWinner;
            set => SetField(ref _teamAIsWinner, value);
        }

        /// <summary>Название победителя матча</summary>
        public string? WinnerName
        {
            get => _winnerName;
            set => SetField(ref _winnerName, value ?? string.Empty);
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
