namespace EsportsCore.Models
{
    /// <summary>
    /// Статистика одной команды на одной карте
    /// </summary>
    public class MapStat
    {
        public string MapName { get; set; } = string.Empty;

        public double WinRate { get; set; }

        public int MatchesPlayed { get; set; }

        public int RoundsWon { get; set; }

        public int RoundsLost { get; set; }
    }
}
