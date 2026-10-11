using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Сценарий через Entity Framework: реализация IRepository, где SQL-запросы
    /// генерирует сам EF. Мы работаем с обычными объектами (Team, MapStat), а EF сам
    /// превращает вызовы в INSERT, SELECT, UPDATE и DELETE.
    /// На каждую операцию создаётся новый контекст (Context): он открывает соединение
    /// с файлом БД, выполняет запрос и сразу закрывается.
    /// </summary>
    /// <typeparam name="T">Тип сущности, например Team или MapStat.</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Создаёт репозиторий если БД или таблиц ещё нет</summary>
        public EntityRepository()
        {
            using var db = new Context();
            db.Database.EnsureCreated();
        }
        /// <summary>
        /// Добавляет новую сущность в таблицу.
        /// EF сначала только помечает объект как новый (Add), а реальный INSERT выполняется
        /// в SaveChanges. После этого EF записывает Id, выданный базой, в entity.Id.
        /// </summary>
        /// <param name="entity">Новая сущность, которую нужно сохранить.</param>
        public void Add(T entity)
        {
            using var db = new Context();
            db.Set<T>().Add(entity);
            db.SaveChanges(); // после этого EF записал сгенерированный Id в entity.Id
        }

        /// <summary>
        /// Удаляет запись с указанным Id.
        /// Сначала запись ищется (Find), затем помечается на удаление, а DELETE выполняется
        /// в SaveChanges. Если записи с таким Id нет, метод просто завершается.
        /// </summary>
        /// <param name="id">Id записи, которую нужно удалить.</param>
        public void Delete(int id)
        {
            using var db = new Context();
            var entity = db.Set<T>().Find(id);
            if (entity == null) return;

            db.Set<T>().Remove(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Читает все записи таблицы (SELECT * FROM таблица).
        /// AsNoTracking означает, что EF не следит за изменениями этих объектов:
        /// мы только читаем данные, поэтому слежение не нужно.
        /// </summary>
        /// <returns>Список всех сущностей таблицы (пустой, если записей нет).</returns>
        public List<T> ReadAll()
        {
            using var db = new Context();
            return db.Set<T>().AsNoTracking().ToList();
        }

        /// <summary>
        /// Ищет одну запись по Id (Find смотрит по первичному ключу).
        /// </summary>
        /// <param name="id">Id нужной записи.</param>
        /// <returns>Найденная сущность или null, если записи с таким Id нет.</returns>
        public T? ReadById(int id)
        {
            using var db = new Context();
            return db.Set<T>().Find(id);
        }

        /// <summary>
        /// Сохраняет изменения существующей записи.
        /// Update помечает объект как изменённый, а UPDATE ... WHERE Id = ... выполняется
        /// в SaveChanges. Нужная запись определяется по entity.Id, обновляются все колонки.
        /// </summary>
        /// <param name="entity">Сущность с новыми значениями полей и существующим Id.</param>
        public void Update(T entity)
        {
            using var db = new Context();
            db.Set<T>().Update(entity);
            db.SaveChanges();
        }
    }
}
