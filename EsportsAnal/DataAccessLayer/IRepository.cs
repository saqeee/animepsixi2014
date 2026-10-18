namespace DataAccessLayer
{
    /// <summary>
    /// Общее хранилище для любой сущности у которой есть Id
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IRepository<T> where T : IDomainObject, new()
    {
        /// <summary>
        /// Добавляет новую сущность в БД
        /// </summary>
        /// <param name="obj">Новая сущность которую нужно сохранить</param>
        void Create(T obj);

        /// <summary>
        /// Читает все записи таблицы
        /// </summary>
        /// <returns>Все сущности таблицы</returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Ищет одну запись по Id
        /// </summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        T? ReadById(int id);

        /// <summary>
        /// Сохраняет изменения уже существующей записи
        /// </summary>
        /// <param name="obj">Сущность с новыми значениями полей и существующим Id</param>
        void Update(T obj);

        /// <summary>
        /// Удаляет из таблицы запись этой сущности
        /// Если такой записи нет метод ничего не делает
        /// </summary>
        /// <param name="obj">Сущность которую нужно удалить</param>
        void Delete(T obj);
    }
}