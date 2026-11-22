namespace EsportsCore.Services
{
    /// <summary>
    /// Единая точка доступа ко всем сервисам приложения.
    /// </summary>
    public class AppServices
    {
        public ITeamQueryService TeamQuery { get; }
        public ITeamEditorService TeamEditor { get; }
        public ITeamComparisonService Comparison { get; }
        public ITournamentService Tournament { get; }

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
