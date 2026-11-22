namespace EsportsCore.Abstractions
{
    /// <summary>UOW: одно соединение с БД, общие репозитории и одна транзакция на операцию</summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>Открыта ли сейчас транзакция</summary>
        bool IsInTransaction { get; }

        /// <summary>Отдает репозиторий сущности</summary>
        /// <typeparam name="T">Тип сущности</typeparam>
        IRepository<T> GetRepository<T>() where T : class, IDomainObject, new();

        /// <summary>Начинает транзакцию, вторую одновременно открыть нельзя</summary>
        void BeginTransaction();

        /// <summary>Фиксирует открытую транзакцию</summary>
        void Commit();

        /// <summary>Откатывает открытую транзакцию</summary>
        void Rollback();
    }
}
