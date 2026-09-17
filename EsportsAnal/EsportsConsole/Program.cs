using System;
using EsportsCore;

class Program
{
    static void Main(string[] args)
    {
        // Создаем экземпляр нашей логики из библиотеки EsportsCore
        MapAnalyticsLogic logic = new MapAnalyticsLogic();

        Console.WriteLine("=== ESPORTS ANALYTICS ТЕСТ ===");

        // 1. Тестируем CRUD (Добавляем статку команд по картам)
        logic.AddStat("Spirit", "Mirage", 85.0, 10, "Normal");
        logic.AddStat("MOUZ", "Mirage", 65.0, 8, "Normal");

        logic.AddStat("Spirit", "Inferno", 50.0, 6, "Normal");
        logic.AddStat("MOUZ", "Inferno", 90.0, 5, "Normal");

        Console.WriteLine("\n[INFO] Данные успешно добавлены в систему.");

        // 2. Выводим список всех записей (Чтение / Read)
        Console.WriteLine("\n--- Все текущие записи в базе ---");
        foreach (var stat in logic.GetAllStats())
        {
            Console.WriteLine($"Команда: {stat.TeamName} | Карта: {stat.MapName} | Винрейт: {stat.WinRate}% | Игр: {stat.MapsPlayed}");
        }

        // 3. Тестируем Бизнес-функцию (Сравнение команд на карте, как на HLTV)
        Console.WriteLine("\n--- Проверка Бизнес-логики (Сравнение на Mirage) ---");
        string comparisonMirage = logic.CompareTeamsOnMap("Mirage", "Spirit", "MOUZ");
        Console.WriteLine(comparisonMirage);

        Console.WriteLine("\n--- Проверка Бизнес-логики (Сравнение на Inferno) ---");
        string comparisonInferno = logic.CompareTeamsOnMap("Inferno", "Spirit", "MOUZ");
        Console.WriteLine(comparisonInferno);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}