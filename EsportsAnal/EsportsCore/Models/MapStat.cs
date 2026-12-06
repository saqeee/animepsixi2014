using DataAccessLayer;

namespace EsportsCore.Models
{
    /// <summary>
    /// Статистика одной команды на одной карте
    /// </summary>
    public class MapStat : IDomainObject
    {
        /// <summary>
        /// Идентификатор записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///  id команды которой принадлежит статистика
        /// </summary>
        public int TeamId { get; set; }

        /// <summary>
        /// Назваине карты
        /// </summary>
        public string MapName { get; set; } = string.Empty;

        /// <summary>
        /// процент побед команды
        /// </summary>
        public double WinRate { get; set; }
        /// <summary>
        /// Колво сыгранных игр
        /// </summary>

        public int MatchesPlayed { get; set; }
        /// <summary>
        /// Кол-во выигранных раундов
        /// </summary>
        public int RoundsWon { get; set; }
        /// <summary>
        /// Кол-во проигранных раундов
        /// </summary>
        public int RoundsLost { get; set; }
    }
}
