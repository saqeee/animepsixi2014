using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// ПР2: EF-сценарий. Реализация IRepository через Entity Framework.
    /// На каждую операцию создаётся новый контекст, чтобы не держать соединение и не копить кэш.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Создаёт репозиторий; если БД или таблиц ещё нет, EF их создаст сам.</summary>
        public EntityRepository()
        {
            using var db = new Context();
            db.Database.EnsureCreated();
        }

        /// <inheritdoc/>
        public void Add(T entity)
        {
            using var db = new Context();
            db.Set<T>().Add(entity);
            db.SaveChanges(); // после этого EF записал сгенерированный Id в entity.Id
        }

        /// <inheritdoc/>
        public void Delete(int id)
        {
            using var db = new Context();
            var entity = db.Set<T>().Find(id);
            if (entity == null) return;

            db.Set<T>().Remove(entity);
            db.SaveChanges();
        }

        /// <inheritdoc/>
        public List<T> ReadAll()
        {
            using var db = new Context();
            return db.Set<T>().AsNoTracking().ToList();
        }

        /// <inheritdoc/>
        public T? ReadById(int id)
        {
            using var db = new Context();
            return db.Set<T>().Find(id);
        }

        /// <inheritdoc/>
        public void Update(T entity)
        {
            using var db = new Context();
            db.Set<T>().Update(entity);
            db.SaveChanges();
        }
    }
}
