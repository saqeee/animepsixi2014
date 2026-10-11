using System;
using System.Collections.Generic;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Один прогнозируемый матч турнира
    /// </summary>
    public class TourMatch
    {
        public Team? TeamA { get; set; }

        public Team? TeamB { get; set; }

        public Team? Winner { get; set; }

        public double ProbabilityA { get; set; }

        public double ProbabilityB { get; set; }
    }

    /// <summary>
    /// Прогноз всей турнирной сетки на 8 команд
    /// </summary>
    public class TourBracketRes
    {
        public List<TourMatch> QuarterFinals { get; set; } = new List<TourMatch>();

        public List<TourMatch> SemiFinals { get; set; } = new List<TourMatch>();

        public TourMatch GrandFinal { get; set; } = new TourMatch();
    }

    /// <summary>
    /// Считает прогнозы матчей и турнирной сетки
    /// </summary>
    public class TournamentService
    {
        /// <summary>
        /// Насколько резко разница винрейтов превращается в разницу шансов
        /// </summary>
        private const double WinRateScale = 10.0;

        /// <summary>
        /// Прогнозирует матч двух команд по их среднему винрейту.
        /// </summary>
        /// <param name="a">Первая команда (может быть null).</param>
        /// <param name="b">Вторая команда (может быть null).</param>
        /// <returns>Прогноз: победитель и вероятность победы каждой команды в процентах.</returns>
        public TourMatch PredictMatch(Team? a, Team? b)
        {
            if (a == null && b == null) return new TourMatch();
            if (a == null) return new TourMatch { TeamB = b, Winner = b, ProbabilityB = 100 };
            if (b == null) return new TourMatch { TeamA = a, Winner = a, ProbabilityA = 100 };

            double diff = a.GetAverageWinRate() - b.GetAverageWinRate();

            // одинаковый винрейт дает 50/50, большая разница почти 100/0
            double probA = 100.0 / (1.0 + Math.Exp(-diff / WinRateScale));
            double probB = 100.0 - probA;

            return new TourMatch
            {
                TeamA = a,
                TeamB = b,
                Winner = probA >= probB ? a : b,
                ProbabilityA = probA,
                ProbabilityB = probB
            };
        }

        /// <summary>
        /// Строит прогноз всей турнирной сетки.
        /// </summary>
        /// <param name="teams8">Список из 8 команд в порядке сетки: пары берутся подряд (1-2, 3-4 и т.д.).</param>
        /// <returns>Прогнозы четвертьфиналов, полуфиналов и финала.</returns>
        public TourBracketRes CalculateBracket(List<Team> teams8)
        {
            var result = new TourBracketRes();

            for (int i = 0; i < 4; i++)
            {
                result.QuarterFinals.Add(PredictMatch(TeamAt(teams8, i * 2), TeamAt(teams8, i * 2 + 1)));
            }

            for (int i = 0; i < 2; i++)
            {
                result.SemiFinals.Add(PredictMatch(
                    result.QuarterFinals[i * 2].Winner,
                    result.QuarterFinals[i * 2 + 1].Winner));
            }

            result.GrandFinal = PredictMatch(result.SemiFinals[0].Winner, result.SemiFinals[1].Winner);

            return result;
        }

        /// <summary>
        /// Безопасно берет команду из списка по номеру
        /// </summary>
        private static Team? TeamAt(List<Team> teams, int index)
        {
            return index < teams.Count ? teams[index] : null;
        }
    }
}
