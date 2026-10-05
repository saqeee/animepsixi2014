using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    public class TourMatch
    {
        public Team TeamA { get; set; }
        public Team TeamB { get; set; }
        public Team Winner { get; set; }
        public double ProbabilityA { get; set; }
        public double ProbabilityB { get; set; }
    }

    public class TourBracketRes
    {
        public List<TourMatch> QuarterFinals { get; set; } = new List<TourMatch>();
        public List<TourMatch> SemiFinals { get; set; } = new List<TourMatch>();
        public TourMatch GrandFinal { get; set; }
    }

    public class TourServiceW
    {
        private readonly DataService dataService;

        public TourServiceW(DataService dataService)
        {
            this.dataService = dataService;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public TourMatch PredictMatch(Team a, Team b)
        {
            if (a == null && b == null) return new TourMatch();
            if (a == null) return new TourMatch { TeamB = b, Winner = b, ProbabilityB = 100 };
            if (b == null) return new TourMatch { TeamA = a, Winner = a, ProbabilityA = 100 };

            double avgA = a.MapStats.Values.Average(m => m.WinRate);
            double avgB = b.MapStats.Values.Average(m => m.WinRate);

            double probA = (avgA / (avgA + avgB)) * 100;
            double probB = 100 - probA;

            return new TourMatch
            {
                TeamA = a,
                TeamB = b,
                Winner = probA >= probB ? a : b,
                ProbabilityA = probA,
                ProbabilityB = probB
            };
        }

        public TourBracketRes CalculateBracket(List<Team> teams8)
        {
            var result = new TourBracketRes();

            Team t0 = teams8.Count > 0 ? teams8[0] : null;
            Team t1 = teams8.Count > 1 ? teams8[1] : null;
            Team t2 = teams8.Count > 2 ? teams8[2] : null;
            Team t3 = teams8.Count > 3 ? teams8[3] : null;
            Team t4 = teams8.Count > 4 ? teams8[4] : null;
            Team t5 = teams8.Count > 5 ? teams8[5] : null;
            Team t6 = teams8.Count > 6 ? teams8[6] : null;
            Team t7 = teams8.Count > 7 ? teams8[7] : null;

            result.QuarterFinals.Add(PredictMatch(t0, t1));
            result.QuarterFinals.Add(PredictMatch(t2, t3));
            result.QuarterFinals.Add(PredictMatch(t4, t5));
            result.QuarterFinals.Add(PredictMatch(t6, t7));

            Team qf1W = result.QuarterFinals[0].Winner;
            Team qf2W = result.QuarterFinals[1].Winner;
            Team qf3W = result.QuarterFinals[2].Winner;
            Team qf4W = result.QuarterFinals[3].Winner;

            result.SemiFinals.Add(PredictMatch(qf1W, qf2W));
            result.SemiFinals.Add(PredictMatch(qf3W, qf4W));

            Team sf1W = result.SemiFinals[0].Winner;
            Team sf2W = result.SemiFinals[1].Winner;

            result.GrandFinal = PredictMatch(sf1W, sf2W);

            return result;
        }
    }
}