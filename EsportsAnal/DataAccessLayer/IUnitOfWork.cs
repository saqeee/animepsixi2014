namespace DataAccessLayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<T> GetRepository<T>() where T : IDomainObject, new();
        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
