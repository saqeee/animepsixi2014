using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>Только чтение команд и карт</summary>
    public interface ITeamQueryService
    {
        /// <summary>Все команды со статистикой по картам</summary>
        List<Team> GetAllTeams();

        /// <summary>Ищет команду по названию</summary>
        /// <param name="teamName">Название команды</param>
        /// <returns>Команда или null, если не найдена</returns>
        Team? GetTeam(string teamName);

        /// <summary>Список карт, по которым ведется статистика</summary>
        List<string> GetMaps();
    }
}
