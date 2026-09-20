using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    public class BracketMatch
    {
        public Team TeamA { get; set; }
        public Team TeamB { get; set; }
        public Team Winner { get; set; }
        public double ProbabilityA { get; set; }
        public double ProbabilityB { get; set; }
    }

    public class TournamentBracketResult
    {
        public List<BracketMatch> QuarterFinals { get; set; } = new List<BracketMatch>();
        public List<BracketMatch> SemiFinals { get; set; } = new List<BracketMatch>();
        public BracketMatch GrandFinal { get; set; }
    }

    public class TournamentService
    {
        private readonly DataService _dataService;

        public TournamentService(DataService dataService)
        {
            _dataService = dataService;
        }

        public BracketMatch PredictMatch(Team a, Team b)
        {
            if (a == null && b == null) return new BracketMatch();
            if (a == null) return new BracketMatch { TeamB = b, Winner = b, ProbabilityB = 100 };
            if (b == null) return new BracketMatch { TeamA = a, Winner = a, ProbabilityA = 100 };

            // Средний винрейт по всем картам
            double avgA = a.MapStats.Values.Count > 0 ? a.MapStats.Values.Average(m => m.WinRate) : 50;
            double avgB = b.MapStats.Values.Count > 0 ? b.MapStats.Values.Average(m => m.WinRate) : 50;

            double probA = (avgA / (avgA + avgB)) * 100;
            double probB = 100 - probA;

            return new BracketMatch
            {
                TeamA = a,
                TeamB = b,
                Winner = probA >= probB ? a : b,
                ProbabilityA = probA,
                ProbabilityB = probB
            };
        }

        public TournamentBracketResult CalculateBracket(List<Team> teams8)
        {
            var result = new TournamentBracketResult();

            // 1/4 Финала (4 матча)
            for (int i = 0; i < 4; i++)
            {
                Team t1 = teams8.Count > i * 2 ? teams8[i * 2] : null;
                Team t2 = teams8.Count > i * 2 + 1 ? teams8[i * 2 + 1] : null;
                result.QuarterFinals.Add(PredictMatch(t1, t2));
            }

            // 1/2 Финала (2 матча)
            var qfWinners = result.QuarterFinals.Select(m => m.Winner).ToList();
            result.SemiFinals.Add(PredictMatch(qfWinners[0], qfWinners[1]));
            result.SemiFinals.Add(PredictMatch(qfWinners[2], qfWinners[3]));

            // Гранд-Финал (1 матч)
            var sfWinners = result.SemiFinals.Select(m => m.Winner).ToList();
            result.GrandFinal = PredictMatch(sfWinners[0], sfWinners[1]);

            return result;
        }
    }
}