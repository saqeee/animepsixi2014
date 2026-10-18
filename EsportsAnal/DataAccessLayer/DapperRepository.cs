using System.Data;
using System.Reflection;
using Dapper;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// Dapper
    /// Обычные SQL запросы таблица называется как класс колонки это простые свойства кроме Id
    /// </summary>
    /// <typeparam name="T">Тип сущности например Team или MapStat</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : IDomainObject, new()
    {
        private string connectionString;

        /// <summary>Имя таблицы</summary>
        private static readonly string Table = typeof(T).Name;

        /// <summary>Свойства которые хранятся колонками</summary>
        private static readonly PropertyInfo[] Columns = typeof(T).GetProperties()
            .Where(p => p.Name != nameof(IDomainObject.Id) && p.CanRead && p.CanWrite && IsSimple(p.PropertyType))
            .ToArray();

        /// <summary>
        /// Создает репозиторий и если таблицы ещё нет создает ее
        /// </summary>
        /// <param name="connectionString">Строка подключения к БД</param>
        public DapperRepository(string connectionString)
        {
            this.connectionString = connectionString;

            string columns = string.Join(", ", Columns.Select(c => c.Name + " " + SqlType(c.PropertyType) + " NOT NULL"));
            UseScript("CREATE TABLE IF NOT EXISTS " + Table + " (Id INTEGER PRIMARY KEY AUTOINCREMENT, " + columns + ")");
        }

        private void UseScript(string script, object? param = null)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using (IDbConnection db = new SqliteConnection(connectionString))
                {
                    db.Execute(script, param);
                }
            }
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу
        /// После вставки забирает Id который выдала БД и записывает его в obj.Id
        /// </summary>
        /// <param name="obj">Новая сущность которую нужно сохранить</param>
        public void Create(T obj)
        {
            string names = string.Join(", ", Columns.Select(c => c.Name));
            string values = string.Join(", ", Columns.Select(c => "@" + c.Name));
            string script = "INSERT INTO " + Table + " (" + names + ") VALUES (" + values + ")";
            UseScript(script, obj);

            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                obj.Id = db.ExecuteScalar<int>("SELECT MAX(Id) FROM " + Table);
            }
        }

        /// <summary>
        /// Читает все записи таблицы
        /// Dapper превращает каждую строку в объект T
        /// </summary>
        /// <returns>Список всех сущностей таблицы</returns>
        public IEnumerable<T> ReadAll()
        {
            List<T> items;
            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                items = db.Query<T>("SELECT * FROM " + Table).ToList();
            }
            return items;
        }

        /// <summary>
        /// Ищет одну запись по Id
        /// </summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        public T? ReadById(int id)
        {
            T? item;
            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                item = db.Query<T>("SELECT * FROM " + Table + " WHERE Id = " + id).FirstOrDefault();
            }
            return item;
        }

        /// <summary>
        /// Сохраняет изменения существующей записи
        /// </summary>
        /// <param name="obj">Сущность с новыми значениями полей и существующим Id</param>
        public void Update(T obj)
        {
            string set = string.Join(", ", Columns.Select(c => c.Name + " = @" + c.Name));
            string script = "UPDATE " + Table + " SET " + set + " WHERE Id = @Id";
            UseScript(script, obj);
        }

        /// <summary>
        /// Удаляет запись этой сущности
        /// Если такой записи нет, запрос просто ничего не удалит
        /// </summary>
        /// <param name="obj">Сущность которую нужно удалить</param>
        public void Delete(T obj)
        {
            string script = "DELETE FROM " + Table + " WHERE Id = " + obj.Id;
            UseScript(script);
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