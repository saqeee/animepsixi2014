using System.Data;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    public class DapperUnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection connection;
        private IDbTransaction? transaction;

        public DapperUnitOfWork()
        {
            connection = new SqliteConnection(DbSettings.ConnectionString);
            connection.Open();
        }

        public IRepository<T> GetRepository<T>() where T : IDomainObject, new()
        {
            return new DapperRepository<T>(connection, () => transaction);
        }

        public void BeginTransaction()
        {
            transaction = connection.BeginTransaction();
        }

        public void Commit()
        {
            transaction?.Commit();
            transaction?.Dispose();
            transaction = null;
        }

        public void Rollback()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            transaction = null;
        }

        public void Dispose()
        {
            Rollback();
            connection.Dispose();
        }
    }
}
