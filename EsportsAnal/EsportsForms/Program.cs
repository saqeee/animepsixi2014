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
            // ЛР3: контейнер создаётся в слое View и собирает бизнес-логику
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            LogicService logic = ninjectKernel.Get<LogicService>();
            Application.Run(new TournamentForm(logic));
        }
    }
}
