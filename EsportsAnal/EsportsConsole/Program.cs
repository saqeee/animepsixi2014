using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Services;

class Program
{
    static void Main(string[] args)
    {
        var dataService = new DataService();
        var logicService = new LogicService(dataService);
        var tourService = new TourServiceW(dataService);

        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowTournamentBracket(dataService, tourService);
                    break;
                case "2":
                    CompareTwoTeams(dataService, logicService);
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню, попробуйте снова.\n");
                    break;
            }
        }

        Console.WriteLine("Пока");
    }


    static void ShowMenu()
    {
        Console.WriteLine("=== ESPORTS ANALYTICS ===");
        Console.WriteLine("1. Турнирная сетка (8 команд)");
        Console.WriteLine("2. Сравнить две команды на карте");
        Console.WriteLine("0. Выход");
        Console.Write("Выбор: ");
    }


    static void ShowTournamentBracket(DataService dataService, TourServiceW tourService)
    {
        var teams = dataService.GetAllTeams();

        if (teams.Count < 8)
        {
            Console.WriteLine($"Нужно минимум 8 команд, а в базе только {teams.Count}.\n");
            return;
        }

        var bracket = tourService.CalculateBracket(teams.Take(8).ToList());

        Console.WriteLine("\n--- 1/4 ФИНАЛА ---");
        PrintRound(bracket.QuarterFinals);

        Console.WriteLine("\n--- 1/2 ФИНАЛА ---");
        PrintRound(bracket.SemiFinals);

        Console.WriteLine("\n--- ФИНАЛ ---");
        PrintMatch(bracket.GrandFinal);

        string championName = bracket.GrandFinal?.Winner?.Name?.ToUpper() ?? "—";
        Console.WriteLine($"\n🏆 ЧЕМПИОН: {championName}\n");
    }

    static void PrintRound(List<TourMatch> matches)
    {
        foreach (var match in matches)
        {
            PrintMatch(match);
        }
    }

    static void PrintMatch(TourMatch match)
    {
        string nameA = match.TeamA?.Name ?? "?";
        string nameB = match.TeamB?.Name ?? "?";
        string winner = match.Winner?.Name ?? "?";

        Console.WriteLine($"  {nameA} ({match.ProbabilityA:F0}%) vs {nameB} ({match.ProbabilityB:F0}%)  ->  победитель: {winner}");
    }


    static void CompareTwoTeams(DataService dataService, LogicService logicService)
    {
        Console.WriteLine();
        Console.WriteLine("Доступные команды: " + string.Join(", ", dataService.GetAllTeams().Select(t => t.Name)));
        Console.Write("Команда A: ");
        string teamA = Console.ReadLine();

        Console.Write("Команда B: ");
        string teamB = Console.ReadLine();

        Console.WriteLine("Доступные карты: " + string.Join(", ", dataService.GetMaps()));
        Console.Write("Карта: ");
        string map = Console.ReadLine();

        var result = logicService.Compare(teamA, teamB, map);

        Console.WriteLine();
        Console.WriteLine(result.Message);

        if (result.Flag)
        {
            Console.WriteLine($"  {result.TeamA.Name}: {result.StatA.WinRate}% ({result.StatA.MatchesPlayed} матчей, {result.StatA.RoundsWon}-{result.StatA.RoundsLost})");
            Console.WriteLine($"  {result.TeamB.Name}: {result.StatB.WinRate}% ({result.StatB.MatchesPlayed} матчей, {result.StatB.RoundsWon}-{result.StatB.RoundsLost})");
        }

        Console.WriteLine();
    }
}