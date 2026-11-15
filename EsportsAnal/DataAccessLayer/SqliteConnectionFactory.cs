using System.Data;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>Создает соединения SQLite, строка подключения передается снаружи</summary>
    public class SqliteConnectionFactory : IDbConnectionFactory
    {
        private readonly string connectionString;

        /// <summary>Создает фабрику для строки подключения</summary>
        /// <param name="connectionString">Строка подключения к файлу БД</param>
        public SqliteConnectionFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>Создает соединение SQLite</summary>
        public IDbConnection Create()
        {
            return new SqliteConnection(connectionString);
        }
    }
}
