namespace EsportsCore.Models
{
    /// <summary>
    /// Статистика команды на одной карте.
    /// Хочешь добавить новое поле (например PistolRoundWinRate) — просто добавляешь сюда.
    /// </summary>
    public class MapStat
    {
        public string MapName { get; set; }
        public double WinRate { get; set; }      // Винрейт в %
        public int MatchesPlayed { get; set; }   // Сколько матчей сыграно
        public int RoundsWon { get; set; }       // Выиграно раундов (для будущего)
        public int RoundsLost { get; set; }      // Проиграно раундов (для будущего)
    }
}