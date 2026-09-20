namespace EsportsCore.Models
{
    public class MapStat
    {
        public string MapName { get; set; }
        public double WinRate { get; set; }
        public int MatchesPlayed { get; set; } 
        public int RoundsWon { get; set; }
        public int RoundsLost { get; set; }

    }
}