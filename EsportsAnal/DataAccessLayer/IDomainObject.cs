namespace DataAccessLayer
{
    /// <summary>
    /// ПР2: любая сущность, которую можно хранить в БД. Модели (Team, MapStat) реализуют этот интерфейс.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>Первичный ключ. Его присваивает БД при добавлении записи.</summary>
        int Id { get; set; }
    }
}
