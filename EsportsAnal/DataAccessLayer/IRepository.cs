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
        void Add(T entity);

        /// <summary>Удаляет сущность по Id. Если такой записи нет, ничего не делает.</summary>
        void Delete(int id);

        /// <summary>Возвращает все сущности.</summary>
        List<T> ReadAll();

        /// <summary>Возвращает сущность по Id или null, если её нет.</summary>
        T? ReadById(int id);

        /// <summary>Сохраняет изменения сущности (ищет запись по entity.Id).</summary>
        void Update(T entity);
    }
}
