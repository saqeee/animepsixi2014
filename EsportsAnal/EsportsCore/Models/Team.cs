using System.Collections.Generic;
using System.Linq;

namespace EsportsCore.Models
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team
    {
        /// <summary>Винрейт, который считается нейтральным, если по команде нет данных</summary>
        public const double NeutralWinRate = 50.0;

        public string Name { get; set; } = string.Empty;

        public string Logo { get; set; } = string.Empty;

        public Dictionary<string, MapStat> MapStats { get; set; } = new Dictionary<string, MapStat>();

        /// <summary>
        /// Возвращает статистику команды по карте
        /// </summary>

        public MapStat? GetMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return null;

            MapStats.TryGetValue(MakeKey(mapName), out var stat);
            return stat;
        }

        /// <summary>
        /// Добавляет статистику по карте или заменяет уже существующую.
        /// </summary>
        /// <param name="stat">Статистика, название карты берётся из нее самой.</param>
        public void SetMapStat(MapStat stat)
        {
            MapStats[MakeKey(stat.MapName)] = stat;
        }

        /// <summary>
        /// Удаляет статистику по карте.
        /// </summary>

        public bool RemoveMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return false;

            return MapStats.Remove(MakeKey(mapName));
        }

        /// <summary>
        /// Считает средний винрейт по всем картам. Карты где сыграно больше матчей весят больше.
        /// </summary>
        public double GetAverageWinRate()
        {
            if (MapStats.Count == 0) return NeutralWinRate;

            int totalMatches = MapStats.Values.Sum(m => m.MatchesPlayed);

            // если ни одного сыгранного матча нет, веса считать не из чего берем среднее
            if (totalMatches == 0) return MapStats.Values.Average(m => m.WinRate);

            return MapStats.Values.Sum(m => m.WinRate * m.MatchesPlayed) / totalMatches;
        }

        /// <summary>
        /// Превращает название карты в ключ словаря: без пробелов по краям и в нижнем регистре.
        /// </summary>
        private static string MakeKey(string mapName)
        {
            return mapName.Trim().ToLowerInvariant();
        }
    }
}
