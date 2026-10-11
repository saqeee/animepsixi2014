namespace DataAccessLayer
{
    /// <summary>
    /// ПР2: общий контракт для хранилища сущностей (CRUD). Его реализуют и EF-, и Dapper-сценарий,
    /// поэтому бизнес-логика не знает, чем именно пользуется для работы с БД.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        /// <summary>Добавляет сущность. После вызова в entity.Id лежит Id, присвоенный БД.</summary>
        /// <param name="entity">Новая сущность.</param>
        void Add(T entity);

        /// <summary>Удаляет сущность по Id. Если такой записи нет, ничего не делает.</summary>
        /// <param name="id">Id удаляемой записи.</param>
        void Delete(int id);

        /// <summary>Возвращает все сущности.</summary>
        /// <returns>Список всех записей таблицы.</returns>
        List<T> ReadAll();

        /// <summary>Возвращает сущность по Id или null, если её нет.</summary>
        /// <param name="id">Id нужной записи.</param>
        /// <returns>Найденная сущность или null.</returns>
        T? ReadById(int id);

        /// <summary>Сохраняет изменения сущности (ищет запись по entity.Id).</summary>
        /// <param name="entity">Сущность с новыми значениями и существующим Id.</param>
        void Update(T entity);
    }
}
