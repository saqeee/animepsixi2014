using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// интерфейс для DataService
    /// </summary>
    public interface IDataService
    {
        List<Team> GetAllTeams();
        Team? GetTeam(string teamName);
        List<string> GetMaps();
        bool AddTeam(string name, string logo, out string error);
        bool UpdateTeam(string oldName, string newName, string logo, out string error);
        bool SaveMapStat(string teamName, MapStat stat, out string error);
        bool DeleteTeam(string name, out string error);
        bool DeleteMapStat(string teamName, string mapName, out string error);
    }
}
