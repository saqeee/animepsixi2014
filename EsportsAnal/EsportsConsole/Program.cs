using System;
using EsportsCore.Services;

class Program
{
    static void Main(string[] args)
    {
        var dataService = new DataService();
        var compareService = new LogicService(dataService);

        Console.WriteLine("=== ESPORTS ANALYTICS ТЕСТ ===\n");

        // Сравнение на Mirage
        Console.WriteLine("--- Сравнение на Mirage ---");
        var res1 = compareService.Compare("Spirit", "MOUZ", "Mirage");
        Console.WriteLine(res1.Message);

        if (res1.Flag)
        {
            Console.WriteLine($"  {res1.TeamA.Name}: {res1.StatA.WinRate}% ({res1.StatA.MatchesPlayed} матчей)");
            Console.WriteLine($"  {res1.TeamB.Name}: {res1.StatB.WinRate}% ({res1.StatB.MatchesPlayed} матчей)");
        }

        Console.WriteLine("\n--- Сравнение на Inferno ---");
        var res2 = compareService.Compare("Spirit", "MOUZ", "Inferno");
        Console.WriteLine(res2.Message);
        if (res2.Flag)
        {
            Console.WriteLine($"  {res2.TeamA.Name}: {res2.StatA.WinRate}% ({res2.StatA.MatchesPlayed} матчей)");
            Console.WriteLine($"  {res2.TeamB.Name}: {res2.StatB.WinRate}% ({res2.StatB.MatchesPlayed} матчей)");
        }

        Console.WriteLine("\n--- Список всех команд ---");
        foreach (var team in dataService.GetAllTeams())
        {
            Console.WriteLine($"  - {team.Name} ({team.MapStats.Count} карт в базе)");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}