using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared.DTO
{
    /// <summary>Хранит статистику команды на карте</summary>
    public class MapStatDTO : INotifyPropertyChanged
    {
        private string _mapName = string.Empty;
        private double _winRate;
        private int _matchesPlayed;
        private int _roundsWon;
        private int _roundsLost;

        /// <summary>Сообщает об изменении свойств статистики</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Название карты</summary>
        public string MapName
        {
            get => _mapName;
            set => SetField(ref _mapName, value ?? string.Empty);
        }

        /// <summary>Процент побед на карте</summary>
        public double WinRate
        {
            get => _winRate;
            set => SetField(ref _winRate, value);
        }

        /// <summary>Количество сыгранных матчей</summary>
        public int MatchesPlayed
        {
            get => _matchesPlayed;
            set => SetField(ref _matchesPlayed, value);
        }

        /// <summary>Количество выигранных раундов</summary>
        public int RoundsWon
        {
            get => _roundsWon;
            set => SetField(ref _roundsWon, value);
        }

        /// <summary>Количество проигранных раундов</summary>
        public int RoundsLost
        {
            get => _roundsLost;
            set => SetField(ref _roundsLost, value);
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
