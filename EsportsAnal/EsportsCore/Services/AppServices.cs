namespace EsportsCore.Services
{
    /// <summary>
    /// Единая точка доступа ко всем сервисам приложения.
    /// </summary>
    public class AppServices : IAppServices
    {
        /// <summary>
        /// Сервис чтения команд
        /// </summary>
        public ITeamQueryService TeamQuery { get; }
        /// <summary>
        /// сервис изменения команд и статы
        /// </summary>
        public ITeamEditorService TeamEditor { get; }
        /// <summary>
        /// Сервис сравнения команд
        /// </summary>
        public ITeamComparisonService Comparison { get; }
        /// <summary>
        ///  Сервис прогноза турниров
        /// </summary>
        public ITournamentService Tournament { get; }
        /// <summary>
        /// Создает объект объединяющий сервисы приложения
        /// </summary>
        /// <param name="teamQuery">Сервис чтения команд</param>
        /// <param name="teamEditor">Сервис изменения команд</param>
        /// <param name="comparison">Сервис сравнения команд</param>
        /// <param name="tournament">Сервис прогнозирования турниров</param>
        public AppServices(
            ITeamQueryService teamQuery,
            ITeamEditorService teamEditor,
            ITeamComparisonService comparison,
            ITournamentService tournament)
        {
            TeamQuery = teamQuery;
            TeamEditor = teamEditor;
            Comparison = comparison;
            Tournament = tournament;
        }
    }
}
