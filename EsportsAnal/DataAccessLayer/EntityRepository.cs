using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Сценарий через Entity Framework (слайды 3 и 11 лекции)
    /// Все операции идут через один DataContext, который приходит в конструктор
    /// </summary>
    /// <typeparam name="T">Тип сущности, например Team или MapStat</typeparam>
    // ЛЕКЦИЯ: class добавлен только потому, что DbContext.Set<T>() требует ссылочный тип
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        // ЛЕКЦИЯ, слайд 3: контекст хранится в поле и приходит через конструктор
        private readonly DataContext _context;

        /// <summary>
        /// Создаёт репозиторий на готовом контексте
        /// </summary>
        /// <param name="context">Контекст EF, один можно отдать нескольким репозиториям</param>
        public EntityRepository(DataContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу и сохраняет изменения
        /// После сохранения EF сам записывает полученный Id в obj.Id
        /// </summary>
        /// <param name="obj">Новая сущность, которую нужно сохранить</param>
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

            // слайд 11: origin.Name = obj.Name и т.д., для любого T это делает SetValues
            _context.Entry(origin).CurrentValues.SetValues(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет запись этой сущности
        /// Если такой записи нет, метод ничего не делает
        /// </summary>
        /// <param name="obj">Сущность, которую нужно удалить (запись ищется по obj.Id)</param>
        public void Delete(T obj)
        {
            T? origin = _context.Set<T>().Find(obj.Id);
            if (origin == null) return;

            _context.Set<T>().Remove(origin);
            _context.SaveChanges();
        }
    }
}