using DataAccessLayer;
using EsportsCore.Models;
using Ninject.Modules;

namespace EsportsCore
{
    /// <summary>
    /// Единая точка настройки зависимостей «абстракция - реализация» (DI-контейнер Ninject)
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Регистрирует правила: какой класс подставлять вместо какого интерфейса
        /// Каждый репозиторий создаётся один раз (Singleton)
        /// </summary>
        public override void Load()
        {
            // сценарий 1: Entity Framework. Один DataContext на оба репозитория
            Bind<DataContext>().ToSelf().InSingletonScope();
            Bind<IRepository<Team>>().To<EntityRepository<Team>>().InSingletonScope();
            Bind<IRepository<MapStat>>().To<EntityRepository<MapStat>>().InSingletonScope();

            // сценарий 2: Dapper. Закомментируй три строки выше и раскомментируй четыре ниже
            // Bind<IRepository<Team>>().To<DapperRepository<Team>>().InSingletonScope()
            //     .WithConstructorArgument("connectionString", DbSettings.ConnectionString);
            // Bind<IRepository<MapStat>>().To<DapperRepository<MapStat>>().InSingletonScope()
            //     .WithConstructorArgument("connectionString", DbSettings.ConnectionString);
        }
    }
}