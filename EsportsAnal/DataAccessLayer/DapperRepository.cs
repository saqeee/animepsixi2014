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

        /// <summary>
        /// Создаёт репозиторий и готовит таблицу.
        /// Выполняет CREATE TABLE IF NOT EXISTS: если таблицы ещё нет, она создаётся
        /// (Id с автоинкрементом и колонки по свойствам класса), если есть, ничего не меняется.
        /// Файл БД при первом обращении создаётся автоматически.
        /// </summary>
        public DapperRepository()
        {
            string columns = string.Join(", ", Columns.Select(c => $"{c.Name} {SqlType(c.PropertyType)} NOT NULL"));
            string sql = $"CREATE TABLE IF NOT EXISTS {Table} (Id INTEGER PRIMARY KEY AUTOINCREMENT, {columns})";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql);
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу.
        /// Собирает запрос вида INSERT INTO Таблица (Колонки) VALUES (@Параметры), значения
        /// берутся из свойств объекта. Затем запрос last_insert_rowid() возвращает Id, который
        /// выдала БД, и он записывается в entity.Id.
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
        /// Удаляет запись с указанным Id (DELETE FROM Таблица WHERE Id = @id).
        /// Если записи с таким Id нет, запрос ничего не удаляет и ошибки не будет.
        /// </summary>
        /// <param name="id">Id записи, которую нужно удалить.</param>
        public void Delete(int id)
        {
            string sql = $"DELETE FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            db.Execute(sql, new { id });
        }

        /// <summary>
        /// Читает все записи таблицы (SELECT * FROM Таблица).
        /// Dapper превращает каждую строку в объект T, сопоставляя колонки со свойствами по имени.
        /// </summary>
        /// <returns>Список всех сущностей таблицы (пустой, если записей нет).</returns>
        public List<T> ReadAll()
        {
            string sql = $"SELECT * FROM {Table}";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.Query<T>(sql).ToList();
        }

        /// <summary>
        /// Ищет одну запись по Id (SELECT * FROM Таблица WHERE Id = @id).
        /// </summary>
        /// <param name="id">Id нужной записи.</param>
        /// <returns>Найденная сущность или null, если записи с таким Id нет.</returns>
        public T? ReadById(int id)
        {
            string sql = $"SELECT * FROM {Table} WHERE Id = @id";

            using var db = new SqliteConnection(DbSettings.ConnectionString);
            return db.QuerySingleOrDefault<T>(sql, new { id });
        }

        /// <summary>
        /// Сохраняет изменения существующей записи.
        /// Собирает запрос вида UPDATE Таблица SET Колонка = @Колонка, ... WHERE Id = @Id:
        /// запись определяется по entity.Id, а все колонки перезаписываются значениями из объекта.
        /// </summary>
        /// <param name="entity">Сущность с новыми значениями полей и существующим Id.</param>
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
