using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Самостоятельно не выполняет никакой работы, а делегирует их сервисам
    /// </summary>
    public class LogicService : ILogicService
    {
        private readonly IDataService dataService;
        private readonly ITournamentService tournamentService;
        private readonly ITeamComparisonService comparisonService;

        /// <summary>
        /// Получает необходимые сервисы через конструктор
        /// </summary>
        public LogicService(
            IDataService dataService,
            ITournamentService tournamentService,
            ITeamComparisonService comparisonService)
        {
            this.dataService = dataService;
            this.tournamentService = tournamentService;
            this.comparisonService = comparisonService;
        }

        /// <summary>Сравнивает две команды на выбранной карте</summary>
        public CompareResult Compare(string teamAName, string teamBName, string mapName)
            => comparisonService.Compare(teamAName, teamBName, mapName);

        /// <summary>Возвращает все команды с их статистикой</summary>
        public List<Team> GetAllTeams() => dataService.GetAllTeams();

        /// <summary>Ищет команду по названию</summary>
        public Team? GetTeam(string name) => dataService.GetTeam(name);

        /// <summary>Возвращает список доступных карт</summary>
        public List<string> GetMaps() => dataService.GetMaps();

        /// <summary>Добавляет новую команду</summary>
        public bool AddTeam(string name, string logo, out string error)
            => dataService.AddTeam(name, logo, out error);

        /// <summary>Обновляет название и логотип команды</summary>
        public bool UpdateTeam(string oldName, string newName, string logo, out string error)
            => dataService.UpdateTeam(oldName, newName, logo, out error);

        /// <summary>Удаляет команду и ее статистику</summary>
        public bool DeleteTeam(string name, out string error)
            => dataService.DeleteTeam(name, out error);

        /// <summary>Сохраняет статистику команды на карте</summary>
        public bool SaveMapStat(string teamName, MapStat stat, out string error)
            => dataService.SaveMapStat(teamName, stat, out error);

        /// <summary>Удаляет статистику команды на карте</summary>
        public bool DeleteMapStat(string teamName, string map, out string error)
            => dataService.DeleteMapStat(teamName, map, out error);

        /// <summary>Рассчитывает прогноз отдельного матча</summary>
        public TourMatch PredictMatch(Team? a, Team? b)
            => tournamentService.PredictMatch(a, b);

        /// <summary>Рассчитывает прогноз турнирной сетки на восемь команд</summary>
        public TourBracketRes CalculateBracket(List<Team> teams8)
            => tournamentService.CalculateBracket(teams8);
    }
}
