using DataAccessLayer; //
                       //
                       //
                       // IDomainObject

namespace EsportsCore.Models
{
    /// <summary>
    /// Статистика одной команды на одной карте
    /// </summary>
    public class MapStat : IDomainObject // ПР2: модель реализует IDomainObject
    {
        // ПР2: Id - первичный ключ, присваивается БД
        public int Id { get; set; }

        // ПР2: Id команды, которой принадлежит статистика (связь один ко многим)
        public int TeamId { get; set; }

        public string MapName { get; set; } = string.Empty;

        public double WinRate { get; set; }

        public int MatchesPlayed { get; set; }

        public int RoundsWon { get; set; }

        public int RoundsLost { get; set; }
    }
}
