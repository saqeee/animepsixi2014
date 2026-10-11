using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// ПР2: настройки подключения. БД - один файл esports.db рядом с программой.
    /// Строка используется и EF, и Dapper, так что оба сценария работают с одной и той же БД.
    /// </summary>
    public static class DbSettings
    {
        /// <summary>Строка подключения к SQLite.</summary>
        public static readonly string ConnectionString =
            "Data Source=" + Path.Combine(AppContext.BaseDirectory, "esports.db");
    }

    /// <summary>
    /// ПР2: контекст EF (EF-сценарий). Сам находит все сущности - классы, которые реализуют IDomainObject,
    /// поэтому DataAccessLayer не зависит от проекта с моделями. Таблица называется так же, как класс.
    /// </summary>
    public class Context : DbContext
    {
        /// <summary>Подключает SQLite.</summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(DbSettings.ConnectionString);
        }

        /// <summary>Регистрирует в модели все сущности, реализующие IDomainObject.</summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            string dalName = typeof(IDomainObject).Assembly.GetName().Name!;

            // смотрим только сборки, которые подключают DataAccessLayer (в них и лежат наши модели)
            var entityTypes = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && a.GetReferencedAssemblies().Any(r => r.Name == dalName))
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IDomainObject).IsAssignableFrom(t));

            foreach (var type in entityTypes)
            {
                modelBuilder.Entity(type).ToTable(type.Name); //123
            }
        }
    }
}
