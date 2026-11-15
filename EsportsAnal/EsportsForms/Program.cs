using EsportsCore;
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

            using IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ninjectKernel.Get<DatabaseSeeder>().SeedIfEmpty();
            ILogicService logic = ninjectKernel.Get<ILogicService>();
            Application.Run(new TournamentForm(logic));
        }
    }
}
