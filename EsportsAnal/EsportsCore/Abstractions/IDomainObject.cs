namespace EsportsCore.Abstractions
{
    /// <summary>Любая сущность, которую можно хранить в БД</summary>
    public interface IDomainObject
    {
        /// <summary>Первичный ключ</summary>
        int Id { get; set; }
    }
}
