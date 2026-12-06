using System;
using System.Collections.Generic;
using System.Text;
using Shared.DTO;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления для управления командами и статистикой карт
    /// </summary>
    public interface ITeamsView
    {
        /// <summary>
        /// Возникает при добавлении команды
        /// </summary>
        event Action<TeamDTO> AddTeamEvent;

        /// <summary>
        /// Возникает при изменении команды
        /// </summary>
        event Action<string, TeamDTO> UpdateTeamEvent;

        /// <summary>
        /// Возникает при удалении команды
        /// </summary>
        event Action<string> DeleteTeamEvent;

        /// <summary>
        /// Возникает при выборе команды
        /// </summary>
        event Action<string?> TeamSelectionChangedEvent;

        /// <summary>
        /// Возникает при сохранении статистики карты
        /// </summary>
        event Action<string, MapStatDTO> SaveMapStatEvent;

        /// <summary>
        /// Возникает при удалении статистики карты
        /// </summary>
        event Action<string, string> DeleteMapStatEvent;

        /// <summary>
        /// Отображает список команд
        /// </summary>
        void ShowTeams(List<TeamDTO> teams, string? selectedTeamName);

        /// <summary>
        /// Отображает выбранную команду и ее статистику
        /// </summary>
        void ShowSelectedTeam(TeamDTO? team, List<MapStatDTO> stats);

        /// <summary>
        /// Отображает список доступных карт
        /// </summary>
        void ShowMaps(List<string> maps);

        /// <summary>
        /// Отображает сообщение пользователю
        /// </summary>
        void ShowMessage(string message, bool isError);
    }
}

