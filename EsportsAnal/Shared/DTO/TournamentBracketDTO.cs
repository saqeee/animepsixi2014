using System.Collections.Generic;

namespace Shared.DTO
{
    /// <summary>
    /// Данные всей турнирной сетки
    /// </summary>
    public class TournamentBracketDTO
    {
        /// <summary>
        /// Четыре матча четвертьфинала
        /// </summary>
        public List<TournamentMatchDTO> QuarterFinals { get; set; }
            = new List<TournamentMatchDTO>();

        /// <summary>
        /// Два матча полуфинала
        /// </summary>
        public List<TournamentMatchDTO> SemiFinals { get; set; }
            = new List<TournamentMatchDTO>();

        /// <summary>
        /// Матч финала.
        /// </summary>
        public TournamentMatchDTO GrandFinal { get; set; }
            = new TournamentMatchDTO();

        /// <summary>
        /// Название победителя всего турнира
        /// </summary>
        public string? ChampionName { get; set; }
    }
}