using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Контракт единой точки доступа к бизнес-логике приложения.
    /// </summary>
    public interface ILogicService
    {
        CompareResult Compare(string teamAName, string teamBName, string mapName);

        List<Team> GetAllTeams();

        Team? GetTeam(string name);

        List<string> GetMaps();

        bool AddTeam(string name, string logo, out string error);

        bool UpdateTeam(string oldName, string newName, string logo, out string error);

        bool DeleteTeam(string name, out string error);

        bool SaveMapStat(string teamName, MapStat stat, out string error);

        bool DeleteMapStat(string teamName, string map, out string error);

        TourMatch PredictMatch(Team? a, Team? b);

        TourBracketRes CalculateBracket(List<Team> teams8);
    }
}
