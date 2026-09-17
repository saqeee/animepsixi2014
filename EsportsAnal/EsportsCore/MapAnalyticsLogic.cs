namespace EsportsCore
{
    public class MapAnalyticsLogic
    {
        private List<TeamMapStats> _stats = new List<TeamMapStats>();
        private int _nextId = 1;

        // 1. Создать запись
        public int AddStat(string teamName, string mapName, double winRate, int mapsPlayed, string status)
        {
            var stat = new TeamMapStats
            {
                Id = _nextId++,
                TeamName = teamName,
                MapName = mapName,
                Wrate = winRate,
                MapCount = mapsPlayed,
            };
            _stats.Add(stat);
            return stat.Id;
        }

        // 2. Получить все записи
        public List<TeamMapStats> GetAllStats()
        {
            return _stats;
        }

        // 3. Обновить запись
        bool updated = false;
        public bool UpdateStat(int id, double newWinRate, int newMapsPlayed)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            stat.Wrate = newWinRate;
            stat.MapCount = newMapsPlayed;
            return true;
        }
        // 4. Удалить запись
        public bool DeleteStat(int id)
        {
            var stat = _stats.FirstOrDefault(s => s.Id == id);
            if (stat == null) return false;

            _stats.Remove(stat);
            return true;
        }
    }
}