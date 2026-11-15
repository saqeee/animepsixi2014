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

        /// <summary>Первая команда, заполняется только при успешном сравнении</summary>
        public Team? TeamA { get; set; }

        /// <summary>Вторая команда, заполняется только при успешном сравнении</summary>
        public Team? TeamB { get; set; }

        /// <summary>Статистика первой команды на карте, заполняется только при успешном сравнении</summary>
        public MapStat? StatA { get; set; }

        /// <summary>Статистика второй команды на карте, заполняется только при успешном сравнении</summary>
        public MapStat? StatB { get; set; }

        /// <summary>Название победителя</summary>
        public string WinnerName { get; set; } = string.Empty;

        /// <summary>Разница винрейтов</summary>
        public double WinRateDiff { get; set; }
    }
}
