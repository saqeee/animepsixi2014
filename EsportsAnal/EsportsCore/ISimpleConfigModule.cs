using Ninject.Modules;

namespace EsportsCore
{
    /// <summary>Контракт настройки Ninject: какие классы подставлять вместо интерфейсов</summary>
    public interface ISimpleConfigModule : INinjectModule
    {
        /// <summary>Привязки интерфейсов к классам</summary>
        void Load();
    }
}
