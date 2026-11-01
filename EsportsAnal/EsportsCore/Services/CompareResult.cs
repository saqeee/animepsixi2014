using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Результат сравнения двух команд на одной карте
    /// </summary>
    public class CompareResult
    {
        /// <summary>True, если сравнение удалось</summary>
        public bool Success { get; set; }

        /// <summary>Текст результата или причина ошибки</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Первая команда</summary>
        public Team TeamA { get; set; } = null!;

        /// <summary>Вторая команд</summary>
        public Team TeamB { get; set; } = null!;

        /// <summary>Статистика первой команды на карте</summary>
        public MapStat StatA { get; set; } = null!;

        /// <summary>Статистика второй команды на карте</summary>
        public MapStat StatB { get; set; } = null!;

        /// <summary>Название победителя</summary>
        public string WinnerName { get; set; } = string.Empty;

        /// <summary>Разница винрейтов</summary>
        public double WinRateDiff { get; set; }
    }
}
