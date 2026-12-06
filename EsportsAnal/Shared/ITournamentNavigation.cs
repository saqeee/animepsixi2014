using System;
using System.Collections.Generic;
using System.Text;


namespace Shared
{
    /// <summary>
    /// Интерфейс навигации между окнами приложения
    /// </summary>
    public interface ITournamentNavigation
    {
        /// <summary>
        /// Открывает окно дополнительного сравнения команд
        /// </summary>
        void OpenExtraStatistics();

        /// <summary>
        /// Открывает окно управления командами
        /// </summary>
        void OpenTeamsManagement();
    }
}
