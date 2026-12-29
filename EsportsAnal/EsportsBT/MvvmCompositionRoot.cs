using DataAccessLayer;
using EsportsCore.Services;
using Ninject;

namespace EsportsBT
{
    /// <summary>Собирает зависимости для оконного приложения</summary>
    public sealed class MvvmCompositionRoot : IDisposable
    {
        private readonly IKernel _kernel;

        /// <summary>Сервисы приложения</summary>
        public IAppServices Services { get; }

        /// <summary>Создает контейнер и подготавливает базу данных</summary>
        public MvvmCompositionRoot()
        {
            _kernel = new StandardKernel(new SimpleConfigModule(DataAccessFactory.CreateUnitOfWork));
            _kernel.Get<DatabaseSeeder>().SeedIfEmpty();
            Services = _kernel.Get<IAppServices>();
        }

        /// <summary>Освобождает контейнер зависимостей</summary>
        public void Dispose()
        {
            _kernel.Dispose();
        }
    }
}
