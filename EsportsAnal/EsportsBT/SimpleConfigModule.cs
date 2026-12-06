using DataAccessLayer;
using EsportsCore.Services;
using Ninject;
using Ninject.Modules;

namespace EsportsBT
{
    /// <summary>
    /// Настраивает зависимости приложения для Ninject
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        private readonly Func<IUnitOfWork> unitOfWorkFactory;

        /// <summary>
        /// Создает модуль настройки зависимостей
        /// </summary>
        /// <param name="unitOfWorkFactory">Фабрика Unit of Work</param>
        public SimpleConfigModule(Func<IUnitOfWork> unitOfWorkFactory)
        {
            this.unitOfWorkFactory = unitOfWorkFactory;
        }

        /// <summary>
        /// Регистрирует интерфейсы и их реализации в Ninject
        /// </summary>
        public override void Load()
        {
            Bind<IUnitOfWork>()
                .ToMethod(_ => unitOfWorkFactory())
                .InSingletonScope();

            Bind<DataService>().ToSelf().InSingletonScope();

            Bind<ITeamQueryService>()
                .ToMethod(context => context.Kernel.Get<DataService>());

            Bind<ITeamEditorService>()
                .ToMethod(context => context.Kernel.Get<DataService>());

            Bind<ITournamentService>().To<TournamentService>();

            Bind<ITeamComparisonService>().To<TeamComparisonService>();

            Bind<IAppServices>().To<AppServices>().InSingletonScope();
        }
    }
}