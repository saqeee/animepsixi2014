namespace EsportsCore.Abstractions
{
    /// <summary>Хранилище сущности с Id</summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IRepository<T> where T : class, IDomainObject, new()
    {
        /// <summary>Добавляет новую сущность в БД</summary>
        /// <param name="obj">Новая сущность, которую нужно сохранить</param>
        void Create(T obj);

        /// <summary>Читает все записи таблицы</summary>
        /// <returns>Все сущности таблицы</returns>
        IEnumerable<T> ReadAll();

        /// <summary>Ищет запись по Id</summary>
        /// <param name="id">Id нужной записи</param>
        /// <returns>Найденная сущность или null</returns>
        T? ReadById(int id);

        /// <summary>Сохраняет изменения существующей записи</summary>
        /// <param name="obj">Сущность с новыми полями и существующим Id</param>
        void Update(T obj);

        /// <summary>Удаляет запись этой сущности</summary>
        /// <param name="obj">Сущность, которую нужно удалить</param>
        void Delete(T obj);
    }
}
