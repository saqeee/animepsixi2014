using System.Collections.Generic;
using System.Net;

namespace EsportsCore.Models
{
    public class Team
    {
        public string Name { get; set; }
        public string Logo { get; set; }

        public Dictionary<string, MapStat> MapStats { get; set; } = new Dictionary<string, MapStat>();

        // Удобный метод получения статы по карте
        public MapStat GetMapStat(string mapName)
        {
            MapStats.TryGetValue(mapName.ToLower(), out var stat);
            return stat;
        }

    }
}