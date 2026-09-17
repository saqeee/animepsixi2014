using System;
using System.Collections.Generic;
using System.Linq;

namespace EsportsCore
{
    public class MapAnalyticsLogic
    {
        private List<TeamMapStats> _stats = new List<TeamMapStats>();
        private int _nextId = 1;

        // 1. Создать запись
        public int AddStat(string teamName, string mapName, double winRate, int mapsPlayed, string status)
        {
            var stat = new TeamMapStats
            {
                Id = _nextId++,
                TeamName = teamName,
                MapName = mapName,
                Wrate = winRate,
                MapCount = mapsPlayed,
            };
            _stats.Add(stat);
            return stat.Id;
        }

        // 2. Получить все записи
        public List<TeamMapStats> GetAllStats()
        {
            return _stats;
        }

        // 3. Обновить запись
        public bool UpdateStat(int id, double newWinRate, int newMapsPlayed)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            stat.Wrate = newWinRate;
            stat.MapCount = newMapsPlayed;
            return true;
        }

        // 4. Удалить запись
        public bool DeleteStat(int id)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            _stats.Remove(stat);
            return true;
        }

        // --- БИЗНЕС-ФУНКЦИЯ (Сравнение команд на карте) ---
        public string CompareTeamsOnMap(string mapName, string teamA, string teamB)
        {
            var statA = _stats.FirstOrDefault(s => s.MapName.ToLower() == mapName.ToLower() && s.TeamName.ToLower() == teamA.ToLower());
            var statB = _stats.FirstOrDefault(s => s.MapName.ToLower() == mapName.ToLower() && s.TeamName.ToLower() == teamB.ToLower());

            if (statA == null || statB == null)
                return $"Недостаточно данных для сравнения команд {teamA} и {teamB} на карте {mapName}.";

            double diff = statA.Wrate - statB.Wrate;

            if (diff > 0)
                return $"{teamA} сильнее на карте {mapName} на {diff}% (Винрейт: {statA.Wrate}% против {statB.Wrate}%)";
            else if (diff < 0)
                return $"{teamB} сильнее на карте {mapName} на {Math.Abs(diff)}% (Винрейт: {statB.Wrate}% против {statA.Wrate}%)";
            else
                return $"Шансы команд на карте {mapName} абсолютно равны (50% на 50%)";
        }
    }
}