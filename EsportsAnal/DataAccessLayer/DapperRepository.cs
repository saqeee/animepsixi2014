using System.Reflection;
using Dapper;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// ПР2: Dapper-сценарий. Реализация IRepository на обычных SQL-запросах через Dapper.
    /// Таблица называется как класс, колонки - это простые свойства (число, строка) кроме Id.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Имя таблицы (совпадает с тем, что создаёт EF).</summary>
        private static readonly string Table = typeof(T).Name;

        /// <summary>Свойства, которые хранятся колонками. Словари и коллекции сюда не попадают.</summary>
        private static readonly PropertyInfo[] Columns = typeof(T).GetProperties()
            .Where(p => p.Name != nameof(IDomainObject.Id) && p.CanRead && p.CanWrite && IsSimple(p.PropertyType))
            .ToArray();

        /// <summary>Создаёт репозиторий; если таблицы ещё нет, создаёт её.</summary>
        public DapperRepository()
        {
            string columns = string.Join(", ", Columns.Select(c => $"{c.Name} {SqlType(c.PropertyType)} NOT NULL"));
            string sql = $"CREATE TABLE IF NOT EXISTS {Table} (Id INTEGER PRIMARY KEY AUTOINCREMENT, {columns})";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql);
        }

        /// <inheritdoc/>
        public void Add(T entity)
        {
            string names = string.Join(", ", Columns.Select(c => c.Name));
            string values = string.Join(", ", Columns.Select(c => "@" + c.Name));
            string sql = $"INSERT INTO {Table} ({names}) VALUES ({values}); SELECT last_insert_rowid();";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            entity.Id = db.ExecuteScalar<int>(sql, entity); // забираем Id, который выдала БД
        }

        /// <inheritdoc/>
        public void Delete(int id)
        {
            string sql = $"DELETE FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql, new { id });
        }

        /// <inheritdoc/>
        public List<T> ReadAll()
        {
            string sql = $"SELECT * FROM {Table}";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.Query<T>(sql).ToList();
        }

        /// <inheritdoc/>
        public T? ReadById(int id)
        {
            string sql = $"SELECT * FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.QuerySingleOrDefault<T>(sql, new { id });
        }

        /// <inheritdoc/>
        public void Update(T entity)
        {
            string set = string.Join(", ", Columns.Select(c => $"{c.Name} = @{c.Name}"));
            string sql = $"UPDATE {Table} SET {set} WHERE Id = @Id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql, entity);
        }

        /// <summary>Простой тип = строка или число/bool (то, что кладётся в одну колонку).</summary>
        private static bool IsSimple(Type type) => type == typeof(string) || type.IsPrimitive;

        /// <summary>Тип колонки SQLite для свойства.</summary>
        private static string SqlType(Type type)
        {
            if (type == typeof(double) || type == typeof(float)) return "REAL";
            if (type == typeof(string)) return "TEXT";
            return "INTEGER";
        }
    }
}
