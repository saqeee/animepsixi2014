using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Все операции идут через один DataContext который приходит в конструктор
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;

        /// <summary>
        /// Создает репозиторий на готовом контексте
        /// </summary>
        /// <param name="context">Контекст EF, один можно отдать нескольким репозиториям</param>
        public EntityRepository(DataContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу и сохраняет изменения
        /// </summary>
        /// <param name="obj">Новая сущность которую нужно сохранить</param>
        public void Create(T obj)
        {
            _context.Set<T>().Add(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Читает все записи таблицы
        /// </summary>
        /// <returns>Список всех сущностей таблицы</returns>
        public IEnumerable<T> ReadAll()
        {
            return new List<T>(_context.Set<T>());
        }

        /// <summary>
        /// Ищет одну запись по Id
        /// </summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        public T? ReadById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        /// <summary>
        /// Сохраняет изменения существующей записи
        /// Находит запись в БД по Id и копирует в неё значения из obj
        /// </summary>
        /// <param name="obj">Сущность с новыми значениями полей и существующим Id</param>
        public void Update(T obj)
        {
            T? origin = _context.Set<T>().Find(obj.Id);
            if (origin == null) return;

            _context.Entry(origin).CurrentValues.SetValues(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет запись этой сущности
        /// Если такой записи нет метод ничего не делает
        /// </summary>
        /// <param name="obj">Сущность которую нужно удалить</param>
        public void Delete(T obj)
        {
            T? origin = _context.Set<T>().Find(obj.Id);
            if (origin == null) return;

            _context.Set<T>().Remove(origin);
            _context.SaveChanges();
        }
    }
}