namespace DataAccessLayer
{
    /// <summary>
    /// Общий контракт хранилища для любой сущности, у которой есть Id (набор CRUD-операций).
    /// Бизнес-логика (DataService) знает только этот интерфейс и не знает, как именно
    /// данные попадают в БД: через Entity Framework или через Dapper.
    /// </summary>
    /// <typeparam name="T">Тип сущности, например Team или MapStat.</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в таблицу БД.
        /// Id указывать не нужно: его присваивает сама БД (автоинкремент).
        /// После сохранения репозиторий записывает полученный Id обратно в entity.Id.
        /// </summary>
        /// <param name="entity">Новая сущность (например, команда), которую нужно сохранить.</param>
        void Add(T entity);

        /// <summary>
        /// Удаляет из таблицы запись с указанным Id.
        /// Если такой записи нет, метод ничего не делает и ошибку не выбрасывает.
        /// </summary>
        /// <param name="id">Id записи, которую нужно удалить.</param>
        void Delete(int id);

        /// <summary>
        /// Ищет в таблице одну запись по её Id.
        /// </summary>
        /// <param name="id">Id нужной записи.</param>
        /// <returns>Найденная сущность или null, если записи с таким Id нет.</returns>
        List<T> ReadAll();

        /// <summary>
        /// Ищет в таблице одну запись по её Id.
        /// </summary>
        /// <param name="id">Id нужной записи.</param>
        /// <returns>Найденная сущность или null, если записи с таким Id нет.</returns>
        T? ReadById(int id);

        /// <summary>
        /// Сохраняет изменения уже существующей записи.
        /// Запись ищется по entity.Id, а все остальные поля перезаписываются значениями из объекта.
        /// </summary>
        /// <param name="entity">Сущность с новыми значениями полей и существующим Id.</param>
        void Update(T entity);
    }
}
