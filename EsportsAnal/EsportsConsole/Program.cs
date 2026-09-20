using System;
using EsportsCore.Services;

class Program
{
    static void Main(string[] args)
    {
        var dataService = new DataService();
        var comparisonService = new ComparisonService(dataService);

        Console.WriteLine("=== ESPORTS ANALYTICS ТЕСТ ===\n");

        // Тест 1: Сравнение на Mirage
        Console.WriteLine("--- Сравнение на Mirage ---");
        var result1 = comparisonService.Compare("Spirit", "MOUZ", "Mirage");
        Console.WriteLine(result1.Message);
        if (result1.Success)
        {
            Console.WriteLine($"  {result1.TeamA.Name}: {result1.StatA.WinRate}% ({result1.StatA.MatchesPlayed} матчей)");
            Console.WriteLine($"  {result1.TeamB.Name}: {result1.StatB.WinRate}% ({result1.StatB.MatchesPlayed} матчей)");
        }

        Console.WriteLine("\n--- Сравнение на Inferno ---");
        var result2 = comparisonService.Compare("Spirit", "MOUZ", "Inferno");
        Console.WriteLine(result2.Message);
        if (result2.Success)
        {
            Console.WriteLine($"  {result2.TeamA.Name}: {result2.StatA.WinRate}% ({result2.StatA.MatchesPlayed} матчей)");
            Console.WriteLine($"  {result2.TeamB.Name}: {result2.StatB.WinRate}% ({result2.StatB.MatchesPlayed} матчей)");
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