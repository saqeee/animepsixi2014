using System;
using System.Reflection.Metadata.Ecma335;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    public class CompareRes
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public Team TeamA { get; set; }
        public Team TeamB { get; set; }
        public MapStat StatA { get; set; }
        public MapStat StatB { get; set; }
        public string WinnerName { get; set; }
        public double WinRateDiff { get; set; }
    }


    /// <summary>
    /// Бизнес-логика: сравнение команд, расчёт преимущества и т.д.
    /// </summary>
    public class LogicService
    {
        private readonly DataService dataService;

        public LogicService(DataService dataService)
        {
            this.dataService = dataService;
        }

        /// <summary>
        /// Сравнивает две команды на карте. Возвращает результат с деталями.
        /// </summary>
        public CompareRes Compare(string teamAName, string teamBName, string mapName)
        {
            var teamA = dataService.GetTeam(teamAName);
            var teamB = dataService.GetTeam(teamBName);

            if (teamA == null || teamB == null)
            {
                return new CompareRes
                {
                    Flag = false,
                    Message = "Одна из команд не найдена."
                };
            }

            var statA = teamA.GetMapStat(mapName);
            var statB = teamB.GetMapStat(mapName);

            if (statA == null || statB == null)
            {
                return new CompareRes
                {
                    Flag = false,
                    Message = $"Нет данных по карте {mapName} для одной из команд."
                };
            }

            double diff = statA.WinRate - statB.WinRate;

            string winner;

            if (diff > 0)
            {
                winner = teamA.Name;
            }
            else if (diff < 0)
            {
                winner = teamB.Name;
            }
            else
            {
                winner = "Равны";
            }

            string sum;

            if (diff > 0)
                sum = $"{teamA.Name} сильнее на {mapName}: {statA.WinRate}% vs {statB.WinRate}% (+{diff:F1}%)";
            else if (diff < 0)
                sum = $"{teamB.Name} сильнее на {mapName}: {statB.WinRate}% vs {statA.WinRate}% (+{Math.Abs(diff):F1}%)";
            else
                sum = $"Равные шансы на {mapName}: {statA.WinRate}% vs {statB.WinRate}%";

            return new CompareRes
            {
                Flag = true,
                TeamA = teamA,
                TeamB = teamB,
                StatA = statA,
                StatB = statB,
                WinnerName = winner,
                WinRateDiff = Math.Abs(diff),
                Message = sum
            };
        }
    }
    
}