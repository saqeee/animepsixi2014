using System.Collections.Generic;
using System.Net;

namespace EsportsCore.Models
{
    /// <summary>
    /// Команда. Одна команда = один объект.
    /// В будущем добавишь Players, Country и т.д.
    /// </summary>
    public class Team
    {
        public string Name { get; set; }
        public string LogoUrl { get; set; }

        // Словарь: ключ = название карты (lowercase), значение = статистика
        public Dictionary<string, MapStat> MapStats { get; set; } = new Dictionary<string, MapStat>();

        // Удобный метод получения статы по карте
        public MapStat GetMapStat(string mapName)
        {
            MapStats.TryGetValue(mapName.ToLower(), out var stat);
            return stat;
        }

        public Allwinrate GetAllwinrate
    }
}