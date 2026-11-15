using DataAccessLayer;
using EsportsCore;
using EsportsCore.Abstractions;
using EsportsCore.Services;
using Ninject;


namespace EsportsForms
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule(DataAccessFactory.CreateUnitOfWork));

            ninjectKernel.Get<DatabaseSeeder>().SeedIfEmpty();

            var tournamentForm = new TournamentForm(
                ninjectKernel.Get<ITeamQueryService>(),
                ninjectKernel.Get<ITeamEditorService>(),
                ninjectKernel.Get<ITeamComparisonService>(),
                ninjectKernel.Get<ITournamentService>());

            Application.Run(tournamentForm);
        }

    }
}
