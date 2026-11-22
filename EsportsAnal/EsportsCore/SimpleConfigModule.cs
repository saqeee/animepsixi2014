using DataAccessLayer;
using EsportsCore.Services;
using Ninject;
using Ninject.Modules;

namespace EsportsCore
{
    /// <summary>Настройка Ninject - какой класс подставлять вместо интерфейса</summary>
    public class SimpleConfigModule : NinjectModule, ISimpleConfigModule
    {
        private readonly Func<IUnitOfWork> unitOfWorkFactory;

        /// <summary>Создает модуль с фабрикой UOW</summary>
        /// <param name="unitOfWorkFactory">Фабрика UOW, созданная в точке сборки</param>
        public SimpleConfigModule(Func<IUnitOfWork> unitOfWorkFactory)
        {
            this.unitOfWorkFactory = unitOfWorkFactory;
        }

        /// <summary>Привязки интерфейсов к классам</summary>
        public override void Load()
        {
            // Один UOW хранит общее подключение контекст и репозитории выбранного хранилища.
            Bind<IUnitOfWork>().ToMethod(_ => unitOfWorkFactory()).InSingletonScope();

            // DataService один на оба интерфейса и на чтение и на изменение
            Bind<DataService>().ToSelf().InSingletonScope();
            Bind<ITeamQueryService>().ToMethod(context => context.Kernel.Get<DataService>());
            Bind<ITeamEditorService>().ToMethod(context => context.Kernel.Get<DataService>());

            Bind<ITournamentService>().To<TournamentService>();
            Bind<ITeamComparisonService>().To<TeamComparisonService>();

            Bind<AppServices>().ToSelf().InSingletonScope();
        }
    }
}
