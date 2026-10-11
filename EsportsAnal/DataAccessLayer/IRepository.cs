namespace DataAccessLayer
{
    /// <summary>
    /// ПР2:Его реализуют и EF и Dapper-сценарий,
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        void Add(T entity);

        void Delete(int id);

        List<T> ReadAll();

        T? ReadById(int id);

        void Update(T entity);
    }
}
