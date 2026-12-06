using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer;
using System.Linq;

namespace EsportsCore.Models
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team : IDomainObject
    {
        /// <summary>Винрейт который считается нейтральным если по команде нет данных</summary>
        public const double NeutralWinRate = 50.0;

        /// <summary>
        /// Идентиф команды в бд
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// название команды
        /// </summary>

        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Лого команды(путь)
        /// </summary>
        public string Logo { get; set; } = string.Empty;

        /// <summary>
        /// словарь не хранится в таблице Team, статистика лежит в таблице MapStat, DataService подставляет её сюда
        /// </summary>
        [NotMapped]
        public Dictionary<string, MapStat> MapStats { get; set; } = new Dictionary<string, MapStat>();

        /// <summary>
        /// Возвращает статистику команды по карте
        /// </summary>
        /// <param name="mapName">Название карты</param>
        /// <returns>Статистика по карте или null если ее нет или название пустое.</returns>
        public MapStat? GetMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return null;

            MapStats.TryGetValue(MakeKey(mapName), out var stat);
            return stat;
        }

        /// <summary>
        /// Добавляет статистику по карте или заменяет уже существующую
        /// </summary>
        /// <param name="stat">Статистика которую нужно положить в словарь команды</param>
        public void SetMapStat(MapStat stat)
        {
            MapStats[MakeKey(stat.MapName)] = stat;
        }

        /// <summary>
        /// Убирает статистику по карте из словаря команды
        /// </summary>
        /// <param name="mapName">Название карты</param>
        /// <returns>true если статистика была и удалена иначе false</returns>
        public bool RemoveMapStat(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return false;

            return MapStats.Remove(MakeKey(mapName));
        }

        /// <summary>
        /// Считает средний винрейт команды по всем картам
        /// </summary>
        /// <returns>Средний WR в процентах если статистики нет 50</returns>
        public double GetAverageWinRate()
        {
            if (MapStats.Count == 0) return NeutralWinRate;

            int totalMatches = MapStats.Values.Sum(m => m.MatchesPlayed);

            // если ни одного сыгранного матча нет, веса считать не из чего берем среднее
            if (totalMatches == 0) return MapStats.Values.Average(m => m.WinRate);

            return MapStats.Values.Sum(m => m.WinRate * m.MatchesPlayed) / totalMatches;
        }

        private static string MakeKey(string mapName)
        {
            return mapName.Trim().ToLowerInvariant();
        }
    }
}
