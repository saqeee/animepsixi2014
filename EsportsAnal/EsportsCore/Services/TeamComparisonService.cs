using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Выполняет сравнение команд на основании их статистики по картам.
    /// </summary>
    public class TeamComparisonService : ITeamComparisonService
    {
        private readonly IDataService dataService;

        /// <summary>
        /// Создает сервис сравнения, используя сервис получения данных о командах
        /// </summary>
        public TeamComparisonService(IDataService dataService)
        {
            this.dataService = dataService;
        }

        /// <summary>
        /// Сравнивает винрейты двух команд на карте и определяет кто сильнее
        /// </summary>
        public CompareResult Compare(string teamAName, string teamBName, string mapName)
        {
            var teamA = dataService.GetTeam(teamAName);
            var teamB = dataService.GetTeam(teamBName);

            if (teamA == null || teamB == null)
            {
                return Fail("Одна из команд не найдена.");
            }

            var statA = teamA.GetMapStat(mapName);
            var statB = teamB.GetMapStat(mapName);

            if (statA == null || statB == null)
            {
                return Fail($"Нет данных по карте {mapName} для одной из команд.");
            }

            double diff = statA.WinRate - statB.WinRate;

            string winner;
            string message;

            if (diff > 0)
            {
                winner = teamA.Name;
                message = $"{teamA.Name} сильнее на {mapName}: {statA.WinRate}% vs {statB.WinRate}% (+{diff:F1}%)";
            }
            else if (diff < 0)
            {
                winner = teamB.Name;
                message = $"{teamB.Name} сильнее на {mapName}: {statB.WinRate}% vs {statA.WinRate}% (+{Math.Abs(diff):F1}%)";
            }
            else
            {
                winner = "Равны";
                message = $"Равные шансы на {mapName}: {statA.WinRate}% vs {statB.WinRate}%";
            }

            return new CompareResult
            {
                Success = true,
                TeamA = teamA,
                TeamB = teamB,
                StatA = statA,
                StatB = statB,
                WinnerName = winner,
                WinRateDiff = Math.Abs(diff),
                Message = message
            };
        }

        private static CompareResult Fail(string message)
        {
            return new CompareResult { Success = false, Message = message };
        }
    }
}
