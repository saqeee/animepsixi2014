using System;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Результат сравнения двух команд на одной карте.
    /// </summary>
    public class CompareResult
    {
        /// <summary>True, если сравнение удалось. Если false, причина лежит в Message</summary>
        public bool Success { get; set; }

        /// <summary>Текст результата или причина ошибки</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Первая команда</summary>
        public Team TeamA { get; set; } = null!;

        /// <summary>Вторая команда</summary>
        public Team TeamB { get; set; } = null!;

        /// <summary>Статистика первой команды на карте</summary>
        public MapStat StatA { get; set; } = null!;

        /// <summary>Статистика второй команды на карте</summary>
        public MapStat StatB { get; set; } = null!;

        /// <summary>Название победителя или "Равны"</summary>
        public string WinnerName { get; set; } = string.Empty;

        /// <summary>Разница винрейтов</summary>
        public double WinRateDiff { get; set; }
    }

    /// <summary>
    /// Сравнивает две команды на выбранной карте
    /// </summary>
    public class LogicService
    {
        /// <summary>Источник данных о командах</summary>
        private readonly DataService dataService;

        private readonly TournamentService tournamentService = new();

        /// <summary>
        /// Создает сервис со своими данными
        /// </summary>
        public LogicService() : this(new DataService()) { }
        /// <summary>
        /// Создаёт сервис сравнения
        /// </summary>
        public LogicService(DataService dataService)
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
/// <summary>
/// 
/// </summary>
/// <returns>ВОзвращает все команды</returns>
        public List<Team> GetAllTeams() => dataService.GetAllTeams();
/// <summary>
/// 
/// </summary>
/// <param name="name">Имя команды</param>
/// <returns>Возвращает команду</returns>
        public Team? GetTeam(string name) => dataService.GetTeam(name);
/// <summary>
/// 
/// </summary>
/// <returns>ВОзвращает список карт</returns>
        public List<string> GetMaps() => dataService.GetMaps();
/// <summary>
/// 
/// </summary>
/// 
/// <param name="name">Название команды</param>
/// <param name="logo">Логотип если есть вообще</param>
/// <param name="error">Соо об ошибке</param>
/// <returns>Добавляет команду</returns>
        public bool AddTeam(string name, string logo, out string error) => dataService.AddTeam(name, logo, out error);
/// <summary>
/// Обновляет команду
/// </summary>
/// <param name="oldName">Старое название команды</param>
/// <param name="newName">Новое имя команды</param>
/// <param name="logo">Лого если есть</param>
/// <param name="error">Соо об ошике</param>
/// <returns></returns>
        public bool UpdateTeam(string oldName, string newName, string logo, out string error) => dataService.UpdateTeam(oldName, newName, logo, out error);
/// <summary>
/// 
/// </summary>
/// <param name="name"></param>
/// <param name="error"></param>
/// <returns></returns>
        public bool DeleteTeam(string name, out string error) => dataService.DeleteTeam(name, out error);
/// <summary>
/// 
/// </summary>
/// <param name="teamName"></param>
/// <param name="stat"></param>
/// <param name="error"></param>
/// <returns></returns>
        public bool SaveMapStat(string teamName, MapStat stat, out string error) => dataService.SaveMapStat(teamName, stat, out error);

        /// <summary>
        /// УДаляет стату команды по карте
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="map">Карта</param>
        /// <param name="error">Соо об ошибке</param>
        /// <returns></returns>
        public bool DeleteMapStat(string teamName, string map, out string error) => dataService.DeleteMapStat(teamName, map, out error);
/// <summary>
/// 
/// </summary>
/// <param name="a"></param>
/// <param name="b"></param>
/// <returns></returns>
        public TourMatch PredictMatch(Team? a, Team? b) => tournamentService.PredictMatch(a, b);
/// <summary>
/// 
/// </summary>
/// <param name="teams8"></param>
/// <returns></returns>
        public TourBracketRes CalculateBracket(List<Team> teams8) => tournamentService.CalculateBracket(teams8);

        private static CompareResult Fail(string message)
        {
            return new CompareResult { Success = false, Message = message };
        }
    }
}
