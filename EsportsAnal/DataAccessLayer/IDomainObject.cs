namespace DataAccessLayer
{
    /// <summary>
    ///любая сущность, которую можно хранить в БД. Модели реализуют этот интерфейс
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>Первичный ключ. Его присваивает БД при добавлении записи</summary>
        int Id { get; set; }
    }
}
