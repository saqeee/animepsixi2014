using System.Collections.Generic;

namespace Shared.DTO
{
    /// <summary>
    /// Данные одного матча турнирной сетки
    /// </summary>
    public class TournamentMatchDTO
    {
        /// <summary>
        /// Название первой команды
        /// </summary>
        public string? TeamAName { get; set; }

        /// <summary>
        /// Название второй команды
        /// </summary>
        public string? TeamBName { get; set; }

        /// <summary>
        /// Доступные варианты первой команды
        /// </summary>
        public List<string> TeamAOptions { get; set; } = new List<string>();

        /// <summary>
        /// Доступные варианты второй команды
        /// </summary>
        public List<string> TeamBOptions { get; set; } = new List<string>();

        /// <summary>
        /// Вероятность победы первой команды
        /// </summary>
        public double ProbabilityA { get; set; }

        /// <summary>
        /// Вероятность победы второй команды
        /// </summary>
        public double ProbabilityB { get; set; }

        /// <summary>
        /// Показывает был ли рассчитан матч
        /// </summary>
        public bool HasPrediction { get; set; }

        /// <summary>
        /// Показывает является ли первая команда победителем
        /// </summary>
        public bool TeamAIsWinner { get; set; }

        /// <summary>
        /// Название победителя матча
        /// </summary>
        public string? WinnerName { get; set; }
    }
}