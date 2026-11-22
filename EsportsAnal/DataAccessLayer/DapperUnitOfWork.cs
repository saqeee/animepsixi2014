using System.Data;
using EsportsCore.Abstractions;

namespace DataAccessLayer
{
    /// <summary>UOW для Dapper</summary>
    public class DapperUnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection connection;
        private readonly Dictionary<Type, object> repositories = new Dictionary<Type, object>();
        private IDbTransaction? transaction;
        private bool disposed;

        /// <summary>Создает UOW на соединении из фактори</summary>
        /// <param name="connectionFactory">Фактори соединений</param>
        public DapperUnitOfWork(IDbConnectionFactory connectionFactory)
        {
            connection = connectionFactory.Create();
            connection.Open();
        }

        /// <summary>Открыта ли сейчас транзакция</summary>
        public bool IsInTransaction => transaction != null;

        /// <summary>Отдает репозиторий сущности, создает его один раз и потом отдает тот же</summary>
        public IRepository<T> GetRepository<T>() where T : class, IDomainObject, new()
        {
            if (disposed) throw new ObjectDisposedException(nameof(DapperUnitOfWork));

            Type entityType = typeof(T);

            if (!repositories.TryGetValue(entityType, out object? repository))
            {
                // репозиторий берет текущую транзакцию через эту функцию, поэтому видит и открытую позже
                repository = new DapperRepository<T>(connection, () => transaction);
                repositories[entityType] = repository;
            }

            return (IRepository<T>)repository;
        }

        /// <summary>Начинает транзакцию, вторую одновременно открыть нельзя</summary>
        public void BeginTransaction()
        {
            if (transaction != null)
            {
                throw new InvalidOperationException("Транзакция уже открыта.");
            }

            transaction = connection.BeginTransaction();
        }

        /// <summary>Фиксирует открытую транзакцию</summary>
        public void Commit()
        {
            IDbTransaction current = transaction
                ?? throw new InvalidOperationException("Commit вызван без открытой транзакции.");

            try
            {
                current.Commit();
            }
            finally
            {
                current.Dispose();
                transaction = null;
            }
        }

        /// <summary>Откатывает открытую транзакцию</summary>
        public void Rollback()
        {
            IDbTransaction current = transaction
                ?? throw new InvalidOperationException("Rollback вызван без открытой транзакции.");

            try
            {
                current.Rollback();
            }
            finally
            {
                current.Dispose();
                transaction = null;
            }
        }

        /// <summary>Откатывает незакрытую транзакцию и закрывает соединение</summary>
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            try
            {
                transaction?.Rollback();
            }
            finally
            {
                transaction?.Dispose();
                transaction = null;
                connection.Dispose();
            }
        }
    }
}
