using EsportsCore.Abstractions;

namespace DataAccessLayer
{
    /// <summary>Выбирает реализацию доступа к данным</summary>
    public static class DataAccessFactory
    {
        /// <summary>true - EF, false - Dapper</summary>
        public const bool UseEntityFramework = false;

        /// <summary>Создает UoW для выбранного хранилища</summary>
        public static IUnitOfWork CreateUnitOfWork()
        {
            if (UseEntityFramework) return new EfUnitOfWork();
            var factory = new SqliteConnectionFactory(DbSettings.ConnectionString);
            return new DapperUnitOfWork(factory);
        }
    }
}
