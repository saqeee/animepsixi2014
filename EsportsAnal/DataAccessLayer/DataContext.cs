using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Настройки подключения
    /// </summary>
    public static class DbSettings
    {
        /// <summary>Строка подключения к SQLite</summary>
        public static readonly string ConnectionString =
            "Data Source=" + Path.Combine(AppContext.BaseDirectory, "esports.db");
    }

    /// <summary>
    /// Берутся все классы реализующие IDomainObject
    /// </summary>
    public class DataContext : DbContext
    {
        /// <summary>Создает контекст и если БД или таблиц еще нет создает их</summary>
        public DataContext()
        {
            Database.EnsureCreated();
        }

        /// <summary>Подключает SQLite</summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(DbSettings.ConnectionString);
        }

        /// <summary>Регистрирует в модели все сущности реализующие IDomainObject</summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            string dalName = typeof(IDomainObject).Assembly.GetName().Name!;

            var entityTypes = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && a.GetReferencedAssemblies().Any(r => r.Name == dalName))
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IDomainObject).IsAssignableFrom(t));

            foreach (var type in entityTypes)
            {
                modelBuilder.Entity(type).ToTable(type.Name);
            }
        }
    }
}