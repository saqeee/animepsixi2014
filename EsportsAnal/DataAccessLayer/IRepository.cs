namespace DataAccessLayer
{
    /// <summary>
    /// Общее хранилище для любой сущности, у которой есть Id
    /// DataService знает только этот интерфейс, а как именно хранятся данные (EF или Dapper), ему не важно
    /// </summary>
    /// <typeparam name="T">Тип сущности, например Team или MapStat</typeparam>
    // ЛЕКЦИЯ, слайд 1: where T : IDomainObject, new()
    public interface IRepository<T> where T : IDomainObject, new()
    {
        /// <summary>
        /// Добавляет новую сущность в БД
        /// Id указывать не нужно, его присваивает сама БД и записывает обратно в obj.Id
        /// </summary>
        /// <param name="obj">Новая сущность, которую нужно сохранить</param>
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
        /// Запись ищется по obj.Id, а остальные поля перезаписываются значениями из объекта
        /// </summary>
        /// <param name="obj">Сущность с новыми значениями полей и существующим Id</param>
        void Update(T obj);

        /// <summary>
        /// Удаляет из таблицы запись этой сущности
        /// Если такой записи нет, метод ничего не делает
        /// </summary>
        /// <param name="obj">Сущность, которую нужно удалить (запись ищется по obj.Id)</param>
        void Delete(T obj);
    }
}