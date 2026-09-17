using System;
using System.Collections.Generic;
using System.Linq;

namespace EsportsCore
{
    public class MapAnalyticsLogic
    {
        private List<TeamMapStats> _stats = new List<TeamMapStats>();
        private int _nextId = 1;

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

        public List<TeamMapStats> GetAllStats()
        {
            return _stats;
        }

        // Метод, который возвращает список уникальных названий команд для ComboBox
        public List<string> GetAllTeamNames()
        {
            return _stats.Select(s => s.TeamName).Distinct().ToList();
        }

        // Метод поиска статистики команды на конкретной карте
        public TeamMapStats GetTeamMapStat(string teamName, string mapName)
        {
            return _stats.FirstOrDefault(s =>
                s.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase) &&
                s.MapName.Equals(mapName, StringComparison.OrdinalIgnoreCase));
        }

        public bool UpdateStat(int id, double newWinRate, int newMapsPlayed)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            stat.Wrate = newWinRate;
            stat.MapCount = newMapsPlayed;
            return true;
        }

        public bool DeleteStat(int id)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            _stats.Remove(stat);
            return true;
        }

        public string CompareTeamsOnMap(string mapName, string teamA, string teamB)
        {
            var statA = GetTeamMapStat(teamA, mapName);
            var statB = GetTeamMapStat(teamB, mapName);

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