using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using DataAccessLayer;
using EsportsCore.Abstractions;
using EsportsCore.Models;
using EsportsCore.Services;
using EsportsCore;
using Ninject;

class Program
{
    private static ITeamQueryService teamQuery = null!;
    private static ITeamEditorService teamEditor = null!;
    private static ITeamComparisonService comparison = null!;
    private static ITournamentService tournament = null!;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        using IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule(DataAccessFactory.CreateUnitOfWork));
        ninjectKernel.Get<DatabaseSeeder>().SeedIfEmpty();

        teamQuery = ninjectKernel.Get<ITeamQueryService>();
        teamEditor = ninjectKernel.Get<ITeamEditorService>();
        comparison = ninjectKernel.Get<ITeamComparisonService>();
        tournament = ninjectKernel.Get<ITournamentService>();

        while (true)
        {
            ShowMenu();
            var choice = ReadLine();

            Console.WriteLine();
            switch (choice)
            {
                case "1": ShowTournamentBracket(); break;
                case "2": CompareTwoTeams(); break;
                case "3": ShowTeams(); break;
                case "4": AddTeam(); break;
                case "5": EditTeam(); break;
                case "6": DeleteTeam(); break;
                case "0": PrintColor("До новой встречи! 👋", ConsoleColor.Cyan); return;
                default: PrintColor("Неизвестный пункт меню, попробуйте снова.\n", ConsoleColor.Yellow); break;
            }
        }
    }

    private static void ShowMenu()
    {
        PrintColor("=== ESPORTS ANALYTICS ===", ConsoleColor.Cyan);
        Console.WriteLine("1. Турнирная сетка (8 команд)");
        Console.WriteLine("2. Сравнить две команды на карте");
        Console.WriteLine("3. Список команд (просмотр)");
        Console.WriteLine("4. Добавить команду");
        Console.WriteLine("5. Изменить команду");
        Console.WriteLine("6. Удалить команду");
        Console.WriteLine("0. Выход");
        Console.Write("Выбор: ");
    }


    private static string ReadLine() => (Console.ReadLine() ?? string.Empty).Trim();

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            var text = ReadLine().Replace(',', '.');

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                return value;

            PrintColor($"Введите число от {min} до {max}.", ConsoleColor.Yellow);
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadLine(), out int value) && value >= min && value <= max)
                return value;

            PrintColor($"Введите целое число от {min} до {max}.", ConsoleColor.Yellow);
        }
    }

    private static void PrintResult(bool ok, string error, string successText)
    {
        if (ok)
            PrintColor($"✓ {successText}\n", ConsoleColor.Green);
        else
            PrintColor($"✗ Ошибка: {error}\n", ConsoleColor.Red);
    }

    private static void PrintColor(string text, ConsoleColor color)
    {
        var prevColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = prevColor;
    }


    private static void ShowTournamentBracket()
    {
        var teams = teamQuery.GetAllTeams();

        if (teams.Count < 8)
        {
            PrintColor($"Нужно минимум 8 команд, а в базе только {teams.Count}.\n", ConsoleColor.Yellow);
            return;
        }

        var bracket = tournament.CalculateBracket(teams.Take(8).ToList());

        PrintColor("--- 1/4 ФИНАЛА ---", ConsoleColor.DarkYellow);
        bracket.QuarterFinals.ForEach(PrintMatch);

        PrintColor("\n--- 1/2 ФИНАЛА ---", ConsoleColor.DarkYellow);
        bracket.SemiFinals.ForEach(PrintMatch);

        PrintColor("\n--- ФИНАЛ ---", ConsoleColor.DarkYellow);
        PrintMatch(bracket.GrandFinal);

        string championName = bracket.GrandFinal.Winner?.Name.ToUpper() ?? "—";
        PrintColor($"\n🏆 ЧЕМПИОН: {championName}\n", ConsoleColor.Magenta);
    }

    private static void PrintMatch(TourMatch match)
    {
        string nameA = match.TeamA?.Name ?? "?";
        string nameB = match.TeamB?.Name ?? "?";
        string winner = match.Winner?.Name ?? "?";

        Console.WriteLine($"  {nameA} ({match.ProbabilityA:F0}%) vs {nameB} ({match.ProbabilityB:F0}%) -> победитель: {winner}");
    }

    private static void CompareTwoTeams()
    {
        Console.WriteLine("Доступные команды: " + string.Join(", ", teamQuery.GetAllTeams().Select(t => t.Name)));

        Console.Write("Команда A: ");
        string teamA = ReadLine();

        Console.Write("Команда B: ");
        string teamB = ReadLine();

        if (teamA.Equals(teamB, StringComparison.OrdinalIgnoreCase))
        {
            PrintColor("Выберите две разные команды для сравнения.\n", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine("Доступные карты: " + string.Join(", ", teamQuery.GetMaps()));
        Console.Write("Карта: ");
        string map = ReadLine();

        var result = comparison.Compare(teamA, teamB, map);

        Console.WriteLine($"\n{result.Message}");

        if (!result.Success || result.TeamA == null || result.TeamB == null
            || result.StatA == null || result.StatB == null)
        {
            Console.WriteLine();
            return;
        }

        Console.WriteLine($"  {result.TeamA.Name}: {result.StatA.WinRate}% ({result.StatA.MatchesPlayed} матчей, {result.StatA.RoundsWon}-{result.StatA.RoundsLost})");
        Console.WriteLine($"  {result.TeamB.Name}: {result.StatB.WinRate}% ({result.StatB.MatchesPlayed} матчей, {result.StatB.RoundsWon}-{result.StatB.RoundsLost})");

        Console.WriteLine();
    }

    private static void ShowTeams()
    {
        var teams = teamQuery.GetAllTeams();

        if (teams.Count == 0)
        {
            PrintColor("Команд пока нет.\n", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine("Команды:");
        for (int i = 0; i < teams.Count; i++)
        {
            var t = teams[i];
            Console.WriteLine($"  {i + 1}. {t.Name} (карт со статистикой: {t.MapStats.Count}, средний винрейт: {t.GetAverageWinRate():F1}%)");
        }

        Console.Write("\nНазвание команды для подробной статистики (Enter - назад): ");
        string name = ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine();
            return;
        }

        var team = teamQuery.GetTeam(name);
        if (team == null)
        {
            PrintColor("Команда не найдена.\n", ConsoleColor.Yellow);
            return;
        }

        PrintTeam(team);
    }

    private static void PrintTeam(Team team)
    {
        Console.WriteLine($"\nКоманда: {team.Name}");
        Console.WriteLine($"Логотип: {(string.IsNullOrWhiteSpace(team.Logo) ? "не задан" : team.Logo)}");

        if (team.MapStats.Count == 0)
        {
            Console.WriteLine("Статистики по картам пока нет.");
        }
        else
        {
            foreach (var stat in team.MapStats.Values.OrderBy(s => s.MapName))
            {
                Console.WriteLine($"  {stat.MapName}: {stat.WinRate}% ({stat.MatchesPlayed} матчей, раунды {stat.RoundsWon}-{stat.RoundsLost})");
            }
        }

        Console.WriteLine();
    }

    private static void AddTeam()
    {
        Console.Write("Название новой команды: ");
        string name = ReadLine();

        Console.Write("Путь к логотипу (Enter - без логотипа): ");
        string logo = ReadLine();

        bool ok = teamEditor.AddTeam(name, logo, out string error);
        PrintResult(ok, error, "Команда добавлена. Статистику по картам можно добавить через пункт 5.");
    }

    private static void EditTeam()
    {
        Console.Write("Название команды для изменения: ");
        var team = teamQuery.GetTeam(ReadLine());

        if (team == null)
        {
            PrintColor("Команда не найдена.\n", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine("1. Изменить название и логотип");
        Console.WriteLine("2. Добавить или изменить статистику по карте");
        Console.WriteLine("3. Удалить статистику по карте");
        Console.Write("Выбор: ");

        switch (ReadLine())
        {
            case "1": EditTeamInfo(team); break;
            case "2": SaveMapStat(team); break;
            case "3": DeleteMapStat(team); break;
            default: PrintColor("Неизвестный пункт, возвращаемся в меню.\n", ConsoleColor.Yellow); break;
        }
    }

    private static void EditTeamInfo(Team team)
    {
        Console.Write($"Новое название (Enter - оставить {team.Name}): ");
        string newName = ReadLine();
        if (string.IsNullOrWhiteSpace(newName)) newName = team.Name;

        Console.Write("Новый путь к логотипу (Enter - оставить прежний): ");
        string newLogo = ReadLine();
        if (string.IsNullOrWhiteSpace(newLogo)) newLogo = team.Logo;

        bool ok = teamEditor.UpdateTeam(team.Name, newName, newLogo, out string error);
        PrintResult(ok, error, "Команда изменена.");
    }

    private static void SaveMapStat(Team team)
    {
        Console.WriteLine("Доступные карты: " + string.Join(", ", teamQuery.GetMaps()));
        Console.Write("Карта: ");
        string map = ReadLine();

        var stat = new MapStat
        {
            MapName = map,
            WinRate = ReadDouble("Win Rate, % (0-100): ", 0, 100),
            MatchesPlayed = ReadInt("Сыграно матчей: ", 0, 100000),
            RoundsWon = ReadInt("Раундов выиграно: ", 0, 1000000),
            RoundsLost = ReadInt("Раундов проиграно: ", 0, 1000000)
        };

        bool ok = teamEditor.SaveMapStat(team.Name, stat, out string error);
        PrintResult(ok, error, "Статистика сохранена.");
    }

    private static void DeleteMapStat(Team team)
    {
        Console.Write("Карта, статистику по которой удалить: ");
        string map = ReadLine();

        bool ok = teamEditor.DeleteMapStat(team.Name, map, out string error);
        PrintResult(ok, error, "Статистика по карте удалена.");
    }

    private static void DeleteTeam()
    {
        Console.Write("Название команды для удаления: ");
        var team = teamQuery.GetTeam(ReadLine());

        if (team == null)
        {
            PrintColor("Команда не найдена.\n", ConsoleColor.Yellow);
            return;
        }

        Console.Write($"Удалить команду {team.Name}? (y/n): ");
        if (ReadLine().Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            bool ok = teamEditor.DeleteTeam(team.Name, out string error);
            PrintResult(ok, error, "Команда удалена.");
        }
        else
        {
            PrintColor("Удаление отменено.\n", ConsoleColor.Yellow);
        }
    }
}
