using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Сценарий через EF
    /// </summary>
    /// <typeparam name="T">Тип сущности, например Team или MapStat</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Создаёт репозиторий если БД или таблиц ещё нет</summary>
        public EntityRepository()
        {
            using var db = new Context();
            db.Database.EnsureCreated();
        }
        /// <summary>
        /// Добавляет новую сущность в таблицу
        /// </summary>
        /// <param name="entity">Новая сущность, которую нужно сохранить</param>
        public void Add(T entity)
        {
            using var db = new Context();
            db.Set<T>().Add(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Удаляет запись с указанным Id
        /// </summary>
        /// <param name="id">Id записи, которую нужно удалить</param>
        public void Delete(int id)
        {
            using var db = new Context();
            var entity = db.Set<T>().Find(id);
            if (entity == null) return;

            db.Set<T>().Remove(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Читает все записи таблицы
        /// </summary>
        /// <returns>Список всех сущностей таблицы</returns>
        public List<T> ReadAll()
        {
            using var db = new Context();
            return db.Set<T>().AsNoTracking().ToList();
        }

        /// <summary>
        /// Ищет одну запись по Id
        /// </summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        public T? ReadById(int id)
        {
            using var db = new Context();
            return db.Set<T>().Find(id);
        }

        /// <summary>
        /// Сохраняет изменения существующей записи
        /// </summary>
        /// <param name="entity">Сущность с новыми значениями полей и существующим Id</param>
        public void Update(T entity)
        {
            using var db = new Context();
            db.Set<T>().Update(entity);
            db.SaveChanges();
        }
    }
}
