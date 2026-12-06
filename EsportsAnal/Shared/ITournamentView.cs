using System;
using System.Collections.Generic;
using Shared.DTO;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления для работы с турнирной сеткой
    /// </summary>
    public interface ITournamentView
    {
        /// <summary>
        /// Возникает при изменении выбора команд в турнирной сетке
        /// </summary>
        event Action<TournamentBracketDTO>? BracketSelectionChangedEvent;

        /// <summary>
        /// Возникает при запросе дополнительного сравнения команд
        /// </summary>
        event Action? ExtraStatisticsRequestedEvent;

        /// <summary>
        /// Возникает при запросе открытия управления командами
        /// </summary>
        event Action? TeamsManagementRequestedEvent;

        /// <summary>
        /// Заполняет начальные списки четвертьфиналов
        /// </summary>
        void ShowInitialTeams(List<string> teams);

        /// <summary>
        /// Возвращает текущий выбор команд в турнирной сетке
        /// </summary>
        TournamentBracketDTO GetCurrentSelection();

        /// <summary>
        /// Отображает результаты расчёта турнирной сетки
        /// </summary>
        void ShowBracket(TournamentBracketDTO bracket);
    }
}