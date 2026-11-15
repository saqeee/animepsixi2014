namespace EsportsCore.Models
{
    /// <summary>Список карт, по которым ведется статистика</summary>
    public static class MapCatalog
    {
        private static readonly string[] Maps =
        {
            "Mirage", "Inferno", "Nuke", "Anubis", "Ancient", "Dust2", "Vertigo"
        };

        /// <summary>Все карты в порядке вывода</summary>
        public static IReadOnlyList<string> All => Maps;

        /// <summary>Копия списка карт</summary>
        public static List<string> ToList()
        {
            return new List<string>(Maps);
        }

        /// <summary>Есть ли карта в списке (без учета регистра)</summary>
        /// <param name="mapName">Название карты</param>
        public static bool Contains(string? mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName)) return false;

            return Maps.Contains(mapName.Trim(), StringComparer.OrdinalIgnoreCase);
        }
    }
}
