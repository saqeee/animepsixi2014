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
        /// Создаёт сервис поверх уже существующего DataService.
        /// </summary>
        /// <param name="dataService">Сервис данных, с которым будет работать LogicService.</param>
        public LogicService(DataService dataService)
        {
            this.dataService = dataService;
        }

        /// <summary>
        /// Сравнивает винрейты двух команд на карте и определяет, кто сильнее.
        /// </summary>
        /// <param name="teamAName">Название первой команды.</param>
        /// <param name="teamBName">Название второй команды.</param>
        /// <param name="mapName">Название карты.</param>
        /// <returns>Результат сравнения: победитель, разница WR и сообщение; при ошибке Success = false.</returns>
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
        /// Возвращает все команды.
        /// </summary>
        /// <returns>Список всех команд со статистикой.</returns>
        public List<Team> GetAllTeams() => dataService.GetAllTeams();
        /// <summary>
        /// Ищет команду по названию.
        /// </summary>
        /// <param name="name">Название команды.</param>
        /// <returns>Команда или null, если не найдена.</returns>
        public Team? GetTeam(string name) => dataService.GetTeam(name);
        /// <summary>
        /// Возвращает пул карт.
        /// </summary>
        /// <returns>Список названий карт.</returns>
        public List<string> GetMaps() => dataService.GetMaps();
        /// <summary>
        /// Добавляет новую команду.
        /// </summary>
        /// <param name="name">Название команды.</param>
        /// <param name="logo">Путь к логотипу (может быть пустым).</param>
        /// <param name="error">Текст ошибки, если добавить не удалось.</param>
        /// <returns>true, если команда добавлена; иначе false.</returns>
        public bool AddTeam(string name, string logo, out string error) => dataService.AddTeam(name, logo, out error);
        /// <summary>
        /// Меняет название и логотип команды.
        /// </summary>
        /// <param name="oldName">Текущее название команды.</param>
        /// <param name="newName">Новое название команды.</param>
        /// <param name="logo">Новый путь к логотипу.</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось.</param>
        /// <returns>true, если изменения сохранены; иначе false.</returns>
        public bool UpdateTeam(string oldName, string newName, string logo, out string error) => dataService.UpdateTeam(oldName, newName, logo, out error);
        /// <summary>
        /// Удаляет команду вместе со всей её статистикой.
        /// </summary>
        /// <param name="name">Название команды.</param>
        /// <param name="error">Текст ошибки, если удалить не удалось.</param>
        /// <returns>true, если команда удалена; иначе false.</returns>
        public bool DeleteTeam(string name, out string error) => dataService.DeleteTeam(name, out error);
        /// <summary>
        /// Добавляет статистику команды по карте или заменяет уже существующую.
        /// </summary>
        /// <param name="teamName">Название команды.</param>
        /// <param name="stat">Статистика по карте.</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось.</param>
        /// <returns>true, если статистика сохранена; иначе false.</returns>
        public bool SaveMapStat(string teamName, MapStat stat, out string error) => dataService.SaveMapStat(teamName, stat, out error);

        /// <summary>
        /// Удаляет статистику команды по карте.
        /// </summary>
        /// <param name="teamName">Название команды.</param>
        /// <param name="map">Название карты.</param>
        /// <param name="error">Текст ошибки, если удалить не удалось.</param>
        /// <returns>true, если статистика удалена; иначе false.</returns>
        public bool DeleteMapStat(string teamName, string map, out string error) => dataService.DeleteMapStat(teamName, map, out error);
        /// <summary>
        /// Прогнозирует исход матча двух команд.
        /// </summary>
        /// <param name="a">Первая команда (может быть null).</param>
        /// <param name="b">Вторая команда (может быть null).</param>
        /// <returns>Прогноз: победитель и вероятность победы каждой команды в процентах.</returns>
        public TourMatch PredictMatch(Team? a, Team? b) => tournamentService.PredictMatch(a, b);
        /// <summary>
        /// Строит прогноз всей турнирной сетки на 8 команд.
        /// </summary>
        /// <param name="teams8">Список из 8 команд в порядке сетки: пары берутся подряд (1-2, 3-4 и т.д.).</param>
        /// <returns>Прогнозы четвертьфиналов, полуфиналов и финала.</returns>
        public TourBracketRes CalculateBracket(List<Team> teams8) => tournamentService.CalculateBracket(teams8);

        private static CompareResult Fail(string message)
        {
            return new CompareResult { Success = false, Message = message };
        }
    }
}
