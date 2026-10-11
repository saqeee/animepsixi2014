using System.Reflection;
using Dapper;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация IRepository на обычных SQL запросах
    /// Таблица называется как класс, колонки это простые свойства кроме Id
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Имя таблицы</summary>
        private static readonly string Table = typeof(T).Name;

        /// <summary>Свойства которые хранятся колонками</summary>
        private static readonly PropertyInfo[] Columns = typeof(T).GetProperties()
            .Where(p => p.Name != nameof(IDomainObject.Id) && p.CanRead && p.CanWrite && IsSimple(p.PropertyType))
            .ToArray();

        /// <summary>
        /// Создаёт репозиторий и готовит таблицу если таблицы ещё нет она создаётся
        /// </summary>
        public DapperRepository()
        {
            string columns = string.Join(", ", Columns.Select(c => $"{c.Name} {SqlType(c.PropertyType)} NOT NULL"));
            string sql = $"CREATE TABLE IF NOT EXISTS {Table} (Id INTEGER PRIMARY KEY AUTOINCREMENT, {columns})";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql);
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу
        /// </summary>
        /// <param name="entity">Новая сущность, которую нужно сохранить.</param>
        public void Add(T entity)
        {
            string names = string.Join(", ", Columns.Select(c => c.Name));
            string values = string.Join(", ", Columns.Select(c => "@" + c.Name));
            string sql = $"INSERT INTO {Table} ({names}) VALUES ({values}); SELECT last_insert_rowid();";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            entity.Id = db.ExecuteScalar<int>(sql, entity); // забираем Id, который выдала БД
        }

        /// <summary>
        /// Удаляет запись с указанным Id
        /// </summary>
        /// <param name="id">Id записи которую нужно удалить</param>
        public void Delete(int id)
        {
            string sql = $"DELETE FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql, new { id });
        }

        /// <summary>
        /// Читает все записи таблицы
        /// Dapper превращает каждую строку в объект T
        /// </summary>
        /// <returns>Список всех сущностей таблицы</returns>
        public List<T> ReadAll()
        {
            string sql = $"SELECT * FROM {Table}";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.Query<T>(sql).ToList();
        }

        /// <summary>
        /// Ищет одну запись по Id
        /// </summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        public T? ReadById(int id)
        {
            string sql = $"SELECT * FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.QuerySingleOrDefault<T>(sql, new { id });
        }

        /// <summary>
        /// Сохраняет изменения существующей записи
        /// Собирает запрос вида UPDATE Таблица SET Колонка = @Колонка, ... WHERE Id = @Id:
        /// </summary>
        /// <param name="entity">Сущность с новыми значениями полей и существующим Id</param>
        public void Update(T entity)
        {
            string set = string.Join(", ", Columns.Select(c => $"{c.Name} = @{c.Name}"));
            string sql = $"UPDATE {Table} SET {set} WHERE Id = @Id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql, entity);
        }

        private static bool IsSimple(Type type) => type == typeof(string) || type.IsPrimitive;

        private static string SqlType(Type type)
        {
            if (type == typeof(double) || type == typeof(float)) return "REAL";
            if (type == typeof(string)) return "TEXT";
            return "INTEGER";
        }
    }
}
