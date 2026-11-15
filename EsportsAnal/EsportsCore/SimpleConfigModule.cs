using DataAccessLayer;
using EsportsCore.Services;
using Ninject.Modules;

namespace EsportsCore
{
    /// <summary>
    /// точка настройки Ninject
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// какой класс подставлять вместо какого интерфейса
        /// </summary>
        public override void Load()
        {
            Bind<ITournamentService>().To<TournamentService>();
            Bind<IDataService>().To<DataService>();
            Bind<ITeamComparisonService>().To<TeamComparisonService>();
            Bind<ILogicService>().To<LogicService>();

            // Один Unit of Work хранит общее подключение и репозитории Dapper.
            Bind<IUnitOfWork>().To<DapperUnitOfWork>().InSingletonScope();

            // EntityRepository и DataContext оставлены в проекте как вариант доступа через EF.
        }
    }
}