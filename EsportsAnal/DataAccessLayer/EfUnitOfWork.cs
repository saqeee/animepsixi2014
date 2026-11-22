using EsportsCore.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataAccessLayer
{
    /// <summary>UoW для EF</summary>
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly DataContext context;
        private readonly Dictionary<Type, object> repositories = new Dictionary<Type, object>();
        private IDbContextTransaction? transaction;
        private bool disposed;

        /// <summary>Создает UoW и контекст EF</summary>
        public EfUnitOfWork() { context = new DataContext(); }

        /// <summary>Открыта ли сейчас транзакция</summary>
        public bool IsInTransaction => transaction != null;

        /// <summary>Возвращает репозиторий сущности</summary>
        public IRepository<T> GetRepository<T>() where T : class, IDomainObject, new()
        {
            if (disposed) throw new ObjectDisposedException(nameof(EfUnitOfWork));
            Type entityType = typeof(T);
            if (!repositories.TryGetValue(entityType, out object? repository))
            {
                repository = new EntityRepository<T>(context);
                repositories[entityType] = repository;
            }
            return (IRepository<T>)repository;
        }

        /// <summary>Начинает транзакцию</summary>
        public void BeginTransaction()
        {
            if (transaction != null) throw new InvalidOperationException("Транзакция уже открыта.");
            transaction = context.Database.BeginTransaction();
        }

        /// <summary>Сохраняет изменения и фиксирует транзакцию</summary>
        public void Commit()
        {
            IDbContextTransaction current = transaction
                ?? throw new InvalidOperationException("Commit вызван без открытой транзакции.");
            try
            {
                context.SaveChanges();
                current.Commit();
            }
            finally
            {
                current.Dispose();
                transaction = null;
            }
        }

        /// <summary>Откатывает транзакцию</summary>
        public void Rollback()
        {
            IDbContextTransaction current = transaction
                ?? throw new InvalidOperationException("Rollback вызван без открытой транзакции.");
            try
            {
                current.Rollback();
                context.ChangeTracker.Clear();
            }
            finally
            {
                current.Dispose();
                transaction = null;
            }
        }

        /// <summary>Закрывает транзакцию и контекст</summary>
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            try { transaction?.Rollback(); }
            finally
            {
                transaction?.Dispose();
                transaction = null;
                context.Dispose();
            }
        }
    }
}
