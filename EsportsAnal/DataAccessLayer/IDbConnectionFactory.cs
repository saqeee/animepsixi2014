using System.Data;

namespace DataAccessLayer
{
    /// <summary>Создает соединение с БД</summary>
    public interface IDbConnectionFactory
    {
        /// <summary>Создает новое соединение, еще не открытое</summary>
        IDbConnection Create();
    }
}
