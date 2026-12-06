
using System;

namespace EsportsCore.Services
{
    /// <summary>
    /// Тип изменения данных команды или еe статистики
    /// </summary>
    public enum TeamDataChangeType
    {
        /// <summary>
        /// Команда добавлена
        /// </summary>
        TeamAdded,

        /// <summary>
        /// Команда изменена
        /// </summary>
        TeamUpdated,

        /// <summary>
        /// Команда удалена
        /// </summary>
        TeamDeleted,

        /// <summary>
        /// Статистика карты сохранена
        /// </summary>
        MapStatSaved,

        /// <summary>
        /// Статистика карты удалена
        /// </summary>
        MapStatDeleted
    }

    /// <summary>
    /// Содержит информацию об изменении данных команды
    /// </summary>
    public class TeamDataChangedEventArgs : EventArgs
    {
        /// <summary>
        /// Тип выполненного изменения
        /// </summary>
        public TeamDataChangeType ChangeType { get; }

        /// <summary>
        /// Название затронутой команды
        /// </summary>
        public string TeamName { get; }

        /// <summary>
        /// Создает данные о выполненном изменении
        /// </summary>
        /// <param name="changeType">Тип изменения</param>
        /// <param name="teamName">Название команды</param>
        public TeamDataChangedEventArgs(TeamDataChangeType changeType,string teamName)
        {
            ChangeType = changeType;
            TeamName = teamName;
        }
    }
}
