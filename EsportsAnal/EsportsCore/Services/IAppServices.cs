using System;
using System.Collections.Generic;
using System.Text;

namespace EsportsCore.Services
{
    /// <summary>
    /// Интерфейс единой точки доступа ко всем сервисам приложения.
    /// </summary>
    public interface IAppServices
    {
        /// <summary>
        /// Сервис чтения команд
        /// </summary>
        ITeamQueryService TeamQuery { get; }
        /// <summary>
        /// Сервис изменения команд и статистики
        /// </summary>
        ITeamEditorService TeamEditor { get; }
        /// <summary>
        /// Сервис сравнения команд
        /// </summary>
        ITeamComparisonService Comparison { get; }
        /// <summary>
        /// Сервис прогнозирования турниров
        /// </summary>
        ITournamentService Tournament { get; }
    }
}
