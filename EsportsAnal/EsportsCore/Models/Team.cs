using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // ПР2: для [NotMapped]
using DataAccessLayer; // ПР2: IDomainObject
using System.Linq;

namespace EsportsCore.Models
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team : IDomainObject // ПР2: модель реализует IDomainObject
    {
        /// <summary>Винрейт, который считается нейтральным, если по команде нет данных</summary>
        public const double NeutralWinRate = 50.0;

        // ПР2: Id - первичный ключ, присваивается БД
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Logo { get; set; } = string.Empty;

        // ПР2: словарь не хранится в таблице Team: статистика лежит в таблице MapStat, DataService подставляет её сюда
        [NotMapped]
        public Dictionary<string, MapStat> MapStats { get; set; } = new Dictionary<string, MapStat>();

        /// <summary>
        /// Возвращает статистику команды по карте.
        /// </summary>
        /// <param name="mapName">Название карты (регистр не важен).</param>
        /// <returns>Статистика по карте или null, если её нет или название пустое.</returns>
        public MapStat? GetMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return null;

            MapStats.TryGetValue(MakeKey(mapName), out var stat);
            return stat;
        }

        /// <summary>
        /// Добавляет статистику по карте или заменяет уже существующую.
        /// </summary>
        /// <param name="stat">Статистика, которую нужно положить в словарь команды.</param>
        public void SetMapStat(MapStat stat)
        {
            MapStats[MakeKey(stat.MapName)] = stat;
        }

        /// <summary>
        /// Убирает статистику по карте из словаря команды (в памяти, саму БД не трогает).
        /// </summary>
        /// <param name="mapName">Название карты (регистр не важен).</param>
        /// <returns>true, если статистика была и удалена; иначе false.</returns>
        public bool RemoveMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return false;

            return MapStats.Remove(MakeKey(mapName));
        }

        /// <summary>
        /// Считает средний винрейт команды по всем картам.
        /// Каждая карта учитывается с весом, равным числу сыгранных на ней матчей.
        /// </summary>
        /// <returns>Средний WR в процентах; если статистики нет, нейтральное значение 50.</returns>
        public double GetAverageWinRate()
        {
            if (MapStats.Count == 0) return NeutralWinRate;

            int totalMatches = MapStats.Values.Sum(m => m.MatchesPlayed);

            // если ни одного сыгранного матча нет, веса считать не из чего берем среднее
            if (totalMatches == 0) return MapStats.Values.Average(m => m.WinRate);

            return MapStats.Values.Sum(m => m.WinRate * m.MatchesPlayed) / totalMatches;
        }

        /// <summary>
        /// Превращает название карты в ключ словаря
        /// </summary>
        private static string MakeKey(string mapName)
        {
            return mapName.Trim().ToLowerInvariant();
        }
    }
}
