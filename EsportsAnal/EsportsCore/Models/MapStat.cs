using EsportsCore.Abstractions;

namespace EsportsCore.Models
{
    /// <summary>
    /// Статистика одной команды на одной карте
    /// </summary>
    public class MapStat : IDomainObject
    {
        // id - первичный ключ, присваивается БД
        public int Id { get; set; }

        //  id команды, которой принадлежит статистика
        public int TeamId { get; set; }

        public string MapName { get; set; } = string.Empty;

        public double WinRate { get; set; }

        public int MatchesPlayed { get; set; }

        public int RoundsWon { get; set; }

        public int RoundsLost { get; set; }
    }
}
