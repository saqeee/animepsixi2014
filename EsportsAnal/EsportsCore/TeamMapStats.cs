namespace EsportsCore
{
    public class MapStats
    {

        public string MapName { get; set; }
        public double Winrate { get; set; }
        public int MapsPlayed { get; set; }

    }
    public class Team
    {
        public string TeamName { get; set; }
        public string LogoUrl { get; set; }
        public int Id { get; set; }

        public List<MapStats> maps { get; set; } = new List<MapStats>();
    }
}
