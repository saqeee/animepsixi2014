using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>Проверки названия команды и ее статистики</summary>
    public static class TeamValidator
    {
        /// <summary>Убирает пробелы по краям и проверяет, что название не пустое</summary>
        /// <param name="raw">Название от пользователя</param>
        /// <param name="name">Название без пробелов по краям</param>
        /// <param name="error">Текст ошибки, если название неверное</param>
        public static bool TryNormalizeName(string? raw, out string name, out string error)
        {
            name = (raw ?? string.Empty).Trim();

            if (name.Length == 0)
            {
                error = "Название команды не может быть пустым";
                return false;
            }

            error = string.Empty;
            return true;
        }

        /// <summary>Проверяет WR (0..100) и что счетчики не отрицательные</summary>
        /// <param name="stat">Статистика по карте</param>
        /// <param name="error">Текст ошибки, если данные неверные</param>
        public static bool TryValidateStat(MapStat stat, out string error)
        {
            if (stat.WinRate < 0 || stat.WinRate > 100)
            {
                error = "WR должен быть от 0 до 100";
                return false;
            }

            if (stat.MatchesPlayed < 0 || stat.RoundsWon < 0 || stat.RoundsLost < 0)
            {
                error = "Количество матчей и раундов не может быть отрицательным";
                return false;
            }

            error = string.Empty;
            return true;
        }
    }
}
