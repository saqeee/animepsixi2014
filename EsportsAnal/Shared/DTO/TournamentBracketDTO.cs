using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace Shared.DTO
{
    /// <summary>Хранит турнирную сетку на восемь команд</summary>
    public class TournamentBracketDTO : INotifyPropertyChanged
    {
        private List<TournamentMatchDTO> _quarterFinals = new List<TournamentMatchDTO>();
        private List<TournamentMatchDTO> _semiFinals = new List<TournamentMatchDTO>();
        private TournamentMatchDTO _grandFinal = new TournamentMatchDTO();
        private string? _championName = string.Empty;

        /// <summary>Сообщает об изменении свойств сетки</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Матчи четвертьфинала</summary>
        public List<TournamentMatchDTO> QuarterFinals
        {
            get => _quarterFinals;
            set => SetField(ref _quarterFinals, value ?? new List<TournamentMatchDTO>());
        }

        /// <summary>Матчи полуфинала</summary>
        public List<TournamentMatchDTO> SemiFinals
        {
            get => _semiFinals;
            set => SetField(ref _semiFinals, value ?? new List<TournamentMatchDTO>());
        }

        /// <summary>Матч финала</summary>
        public TournamentMatchDTO GrandFinal
        {
            get => _grandFinal;
            set => SetField(ref _grandFinal, value ?? new TournamentMatchDTO());
        }

        /// <summary>Название чемпиона турнира</summary>
        public string? ChampionName
        {
            get => _championName;
            set => SetField(ref _championName, value ?? string.Empty);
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
