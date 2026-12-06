using System;
using System.Collections.Generic;
using System.Text;
using Shared.DTO;

namespace Shared.DTO
{
    /// <summary>
    /// Результат сравнения двух команд для отображения в представлении
    /// </summary>
    public class ComparisonDTO
    {
        /// <summary>
        /// Показывает успешно ли выполнено сравнение
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Сообщение о результате сравнения или ошибке
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Название первой команды
        /// </summary>
        public string TeamAName { get; set; } = string.Empty;

        /// <summary>
        /// Название второй команды
        /// </summary>
        public string TeamBName { get; set; } = string.Empty;

        /// <summary>
        /// Название победителя
        /// </summary>
        public string WinnerName { get; set; } = string.Empty;

        /// <summary>
        /// Разница винрейтов команд
        /// </summary>
        public double WinRateDiff { get; set; }

        /// <summary>
        /// Статистика первой команды
        /// </summary>
        public MapStatDTO? StatA { get; set; }

        /// <summary>
        /// Статистика второй команды
        /// </summary>
        public MapStatDTO? StatB { get; set; }
    }
}
