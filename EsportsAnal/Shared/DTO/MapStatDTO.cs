using System;
using System.Collections.Generic;
using System.Text;


namespace Shared.DTO
{
    /// <summary>
    /// Данные статистики команды на одной карте
    /// </summary>
    public class MapStatDTO
    {
        /// <summary>
        /// Название карты
        /// </summary>
        public string MapName { get; set; }

        /// <summary>
        /// Процент побед команды на карте
        /// </summary>
        public double WinRate { get; set; }

        /// <summary>
        /// Количество сыгранных матчей
        /// </summary>
        public int MatchesPlayed { get; set; }

        /// <summary>
        /// Количество выигранных раундов
        /// </summary>
        public int RoundsWon { get; set; }

        /// <summary>
        /// Количество проигранных раундов
        /// </summary>
        public int RoundsLost { get; set; }
    }
}

