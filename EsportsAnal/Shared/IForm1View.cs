using System;
using System.Collections.Generic;
using System.Text;
using Shared.DTO;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления для сравнения двух команд
    /// </summary>
    public interface IForm1View
    {
        /// <summary>
        /// Возникает при выборе первой команды
        /// </summary>
        event Action<string?> TeamASelectionChangedEvent;

        /// <summary>
        /// Возникает при выборе второй команды
        /// </summary>
        event Action<string?> TeamBSelectionChangedEvent;

        /// <summary>
        /// Возникает при запросе сравнения команд
        /// </summary>
        event Action<string, string, string> CompareRequestedEvent;

        /// <summary>
        /// Отображает список команд
        /// </summary>
        void ShowTeams(List<TeamDTO> teams);

        /// <summary>
        /// Отображает список карт
        /// </summary>
        void ShowMaps(List<string> maps);

        /// <summary>
        /// Показывает логотип первой команды
        /// </summary>
        void ShowTeamALogo(string? logoPath);

        /// <summary>
        /// Показывает логотип второй команды
        /// </summary>
        void ShowTeamBLogo(string? logoPath);

        /// <summary>
        /// Отображает результат сравнения команд
        /// </summary>
        void ShowComparisonResult(ComparisonDTO result);
    }
}

