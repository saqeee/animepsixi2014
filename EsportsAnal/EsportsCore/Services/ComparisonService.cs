using System;
using System.Reflection.Metadata.Ecma335;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Бизнес-логика: сравнение команд, расчёт преимущества и т.д.
    /// </summary>
    public class ComparisonService
    {
        private readonly DataService _dataService;

        public ComparisonService(DataService dataService)
        {
            _dataService = dataService;
        }

        /// <summary>
        /// Сравнивает две команды на карте. Возвращает результат с деталями.
        /// </summary>
        public ComparisonResult Compare(string teamAName, string teamBName, string mapName)
        {
            var teamA = _dataService.GetTeam(teamAName);
            var teamB = _dataService.GetTeam(teamBName);

            if (teamA == null || teamB == null)
            {
                return new ComparisonResult
                {
                    Success = false,
                    Message = "Одна из команд не найдена."
                };
            }

            var statA = teamA.GetMapStat(mapName);
            var statB = teamB.GetMapStat(mapName);

            if (statA == null || statB == null)
            {
                return new ComparisonResult
                {
                    Success = false,
                    Message = $"Нет данных по карте {mapName} для одной из команд."
                };
            }

            double diff = statA.WinRate - statB.WinRate;
            string winner = diff > 0 ? teamA.Name : diff < 0 ? teamB.Name : "Равны";

            string summary;
            if (diff > 0)
                summary = $"{teamA.Name} сильнее на {mapName}: {statA.WinRate}% vs {statB.WinRate}% (+{diff:F1}%)";
            else if (diff < 0)
                summary = $"{teamB.Name} сильнее на {mapName}: {statB.WinRate}% vs {statA.WinRate}% (+{Math.Abs(diff):F1}%)";
            else
                summary = $"Равные шансы на {mapName}: {statA.WinRate}% vs {statB.WinRate}%";

            return new ComparisonResult
            {
                Success = true,
                TeamA = teamA,
                TeamB = teamB,
                StatA = statA,
                StatB = statB,
                WinnerName = winner,
                WinRateDiff = Math.Abs(diff),
                Message = summary
            };
        }
    }

    /// <summary>
    /// Результат сравнения — удобно передавать в UI.
    /// </summary>
    public class ComparisonResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Team TeamA { get; set; }
        public Team TeamB { get; set; }
        public MapStat StatA { get; set; }
        public MapStat StatB { get; set; }
        public string WinnerName { get; set; }
        public double WinRateDiff { get; set; }
    }

    public class ComparLadder
    {
        private readonly DataService _dataService;

        public ComparLadder(DataService dataService)
        {
            _dataService = dataService;
        }

        
    }
}