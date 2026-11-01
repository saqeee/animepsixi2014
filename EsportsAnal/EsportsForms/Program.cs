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

            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ninjectKernel.Get<DatabaseSeeder>().SeedIfEmpty();
            LogicService logic = ninjectKernel.Get<LogicService>();
            Application.Run(new TournamentForm(logic));
        }
    }
}
