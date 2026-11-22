using System.Data;
using System.Reflection;
using Dapper;
using EsportsCore.Abstractions;

namespace DataAccessLayer
{
    /// <summary>Репозиторий на Dapper для таблицы сущности</summary>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly IDbConnection connection;
        private readonly Func<IDbTransaction?> getTransaction;

        private static readonly string Table = typeof(T).Name;

        private static readonly PropertyInfo[] Columns = typeof(T).GetProperties()
            .Where(p => p.Name != nameof(IDomainObject.Id) && p.CanRead && p.CanWrite && IsSimple(p.PropertyType))
            .ToArray();

        /// <summary>Создает репозиторий и таблицу, если ее еще нет</summary>
        /// <param name="connection">Открытое соединение с БД</param>
        /// <param name="getTransaction">Функция, возвращающая текущую транзакцию или null</param>
        public DapperRepository(IDbConnection connection, Func<IDbTransaction?> getTransaction)
        {
            this.connection = connection;
            this.getTransaction = getTransaction;

            string columns = string.Join(", ", Columns.Select(c => c.Name + " " + SqlType(c.PropertyType) + " NOT NULL"));
            connection.Execute("CREATE TABLE IF NOT EXISTS " + Table + " (Id INTEGER PRIMARY KEY AUTOINCREMENT, " + columns + ")");
        }

        /// <summary>Добавляет запись и записывает ей Id</summary>
        /// <param name="obj">Сущность для вставки</param>
        public void Create(T obj)
        {
            string names = string.Join(", ", Columns.Select(c => c.Name));
            string values = string.Join(", ", Columns.Select(c => "@" + c.Name));
            string script = "INSERT INTO " + Table + " (" + names + ") VALUES (" + values + ")";

            var transaction = getTransaction();
            connection.Execute(script, obj, transaction: transaction);
            obj.Id = connection.ExecuteScalar<int>("SELECT last_insert_rowid()", transaction: transaction);
        }

        /// <summary>Читает все записи</summary>
        /// <returns>Список сущностей</returns>
        public IEnumerable<T> ReadAll()
        {
            return connection.Query<T>("SELECT * FROM " + Table, transaction: getTransaction()).ToList();
        }

        /// <summary>Ищет запись по Id</summary>
        /// <param name="id">Id записи</param>
        /// <returns>Сущность или null, если запись не найдена</returns>
        public T? ReadById(int id)
        {
            return connection.Query<T>(
                "SELECT * FROM " + Table + " WHERE Id = @Id",
                new { Id = id },
                transaction: getTransaction()
            ).FirstOrDefault();
        }

        /// <summary>Обновляет запись по Id</summary>
        /// <param name="obj">Сущность с новыми значениями</param>
        public void Update(T obj)
        {
            string set = string.Join(", ", Columns.Select(c => c.Name + " = @" + c.Name));
            string script = "UPDATE " + Table + " SET " + set + " WHERE Id = @Id";
            connection.Execute(script, obj, transaction: getTransaction());
        }

        /// <summary>Удаляет запись по Id</summary>
        /// <param name="obj">Сущность, которую надо удалить</param>
        public void Delete(T obj)
        {
            connection.Execute(
                "DELETE FROM " + Table + " WHERE Id = @Id",
                new { obj.Id },
                transaction: getTransaction()
            );
        }

        private static bool IsSimple(Type type)
        {
            return type == typeof(string) || type.IsPrimitive;
        }

        private static string SqlType(Type type)
        {
            if (type == typeof(double) || type == typeof(float)) return "REAL";
            if (type == typeof(string)) return "TEXT";
            return "INTEGER";
        }
    }
}
