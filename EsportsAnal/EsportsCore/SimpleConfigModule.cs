using DataAccessLayer;
using EsportsCore.Models;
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

            // EF. Один DataContext на оба репозитория
            Bind<DataContext>().ToSelf().InSingletonScope();
            Bind<IRepository<Team>>().To<EntityRepository<Team>>().InSingletonScope();
            Bind<IRepository<MapStat>>().To<EntityRepository<MapStat>>().InSingletonScope();

            // Dapper
            // Bind<IRepository<Team>>().To<DapperRepository<Team>>().InSingletonScope()
            //     .WithConstructorArgument("connectionString", DbSettings.ConnectionString);
            //Bind<IRepository<MapStat>>().To<DapperRepository<MapStat>>().InSingletonScope()
            //    .WithConstructorArgument("connectionString", DbSettings.ConnectionString);
        }
    }
}
