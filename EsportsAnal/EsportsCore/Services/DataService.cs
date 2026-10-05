using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Хранилище команд в памяти и CRUD-операции над ним:
    /// создание, чтение, изменение и удаление команд и их статистики по картам.
    /// Данные живут, пока работает программа.
    /// </summary>
    public class DataService
    {
        /// <summary>Все команды.</summary>
        private readonly List<Team> teams = new List<Team>();

        /// <summary>Пул карт: статистику можно хранить только по этим картам.</summary>
        private static readonly string[] Maps = { "Mirage", "Inferno", "Nuke", "Anubis", "Ancient", "Dust2", "Vertigo" };

        /// <summary>
        /// Создаёт сервис и сразу заполняет его стартовыми данными.
        /// </summary>
        public DataService()
        {
            LoadData();
        }

        /// <summary>
        /// Заполняет список команд стартовыми данными.
        /// </summary>
        private void LoadData()
        {
            teams.Add(new Team
            {
                Name = "Spirit",
                Logo = "Services/logo/spirit.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 85.0, MatchesPlayed = 10, RoundsWon = 162, RoundsLost = 98 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 50.0, MatchesPlayed = 6, RoundsWon = 88, RoundsLost = 88 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 72.0, MatchesPlayed = 8, RoundsWon = 130, RoundsLost = 78 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 78.0, MatchesPlayed = 9, RoundsWon = 140, RoundsLost = 82 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 68.0, MatchesPlayed = 7, RoundsWon = 110, RoundsLost = 90 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 60.0, MatchesPlayed = 5, RoundsWon = 78, RoundsLost = 68 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 55.0, MatchesPlayed = 4, RoundsWon = 60, RoundsLost = 58 }
                }
            });

            teams.Add(new Team
            {
                Name = "MOUZ",
                Logo = "Services/logo/mouz.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 65.0, MatchesPlayed = 8, RoundsWon = 120, RoundsLost = 100 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 90.0, MatchesPlayed = 5, RoundsWon = 95, RoundsLost = 40 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 80.0, MatchesPlayed = 7, RoundsWon = 125, RoundsLost = 60 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 55.0, MatchesPlayed = 6, RoundsWon = 85, RoundsLost = 80 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 70.0, MatchesPlayed = 5, RoundsWon = 90, RoundsLost = 65 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 45.0, MatchesPlayed = 4, RoundsWon = 55, RoundsLost = 72 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 60.0, MatchesPlayed = 3, RoundsWon = 50, RoundsLost = 42 }
                }
            });

            teams.Add(new Team
            {
                Name = "FaZe",
                Logo = "Services/logo/faze.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 70.0, MatchesPlayed = 12, RoundsWon = 155, RoundsLost = 110 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 75.0, MatchesPlayed = 8, RoundsWon = 120, RoundsLost = 70 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 60.0, MatchesPlayed = 6, RoundsWon = 95, RoundsLost = 80 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 65.0, MatchesPlayed = 7, RoundsWon = 105, RoundsLost = 78 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 80.0, MatchesPlayed = 5, RoundsWon = 88, RoundsLost = 45 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 50.0, MatchesPlayed = 4, RoundsWon = 62, RoundsLost = 62 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 58.0, MatchesPlayed = 3, RoundsWon = 48, RoundsLost = 40 }
                }
            });

            teams.Add(new Team
            {
                Name = "Vitality",
                Logo = "Services/logo/vitality.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 72.0, MatchesPlayed = 11, RoundsWon = 148, RoundsLost = 95 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 82.0, MatchesPlayed = 9, RoundsWon = 135, RoundsLost = 60 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 68.0, MatchesPlayed = 7, RoundsWon = 110, RoundsLost = 75 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 74.0, MatchesPlayed = 8, RoundsWon = 128, RoundsLost = 72 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 65.0, MatchesPlayed = 6, RoundsWon = 95, RoundsLost = 70 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 55.0, MatchesPlayed = 4, RoundsWon = 65, RoundsLost = 60 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 62.0, MatchesPlayed = 3, RoundsWon = 52, RoundsLost = 38 }
                }
            });

            teams.Add(new Team
            {
                Name = "NAVI",
                Logo = "Services/logo/navi.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 68.0, MatchesPlayed = 9, RoundsWon = 130, RoundsLost = 95 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 78.0, MatchesPlayed = 7, RoundsWon = 115, RoundsLost = 58 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 85.0, MatchesPlayed = 8, RoundsWon = 140, RoundsLost = 55 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 60.0, MatchesPlayed = 6, RoundsWon = 90, RoundsLost = 78 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 72.0, MatchesPlayed = 5, RoundsWon = 85, RoundsLost = 55 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 48.0, MatchesPlayed = 4, RoundsWon = 58, RoundsLost = 66 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 52.0, MatchesPlayed = 3, RoundsWon = 45, RoundsLost = 44 }
                }
            });

            teams.Add(new Team
            {
                Name = "G2",
                Logo = "Services/logo/g2.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 75.0, MatchesPlayed = 10, RoundsWon = 140, RoundsLost = 100 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 60.0, MatchesPlayed = 8, RoundsWon = 110, RoundsLost = 95 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 70.0, MatchesPlayed = 9, RoundsWon = 125, RoundsLost = 80 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 68.0, MatchesPlayed = 7, RoundsWon = 100, RoundsLost = 85 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 62.0, MatchesPlayed = 6, RoundsWon = 88, RoundsLost = 78 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 72.0, MatchesPlayed = 5, RoundsWon = 80, RoundsLost = 60 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 45.0, MatchesPlayed = 4, RoundsWon = 50, RoundsLost = 65 }
                }
            });

            teams.Add(new Team
            {
                Name = "FURIA",
                Logo = "Services/logo/furia.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 60.0, MatchesPlayed = 8, RoundsWon = 110, RoundsLost = 105 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 70.0, MatchesPlayed = 7, RoundsWon = 102, RoundsLost = 80 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 50.0, MatchesPlayed = 6, RoundsWon = 75, RoundsLost = 75 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 64.0, MatchesPlayed = 5, RoundsWon = 72, RoundsLost = 60 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 58.0, MatchesPlayed = 6, RoundsWon = 80, RoundsLost = 82 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 52.0, MatchesPlayed = 4, RoundsWon = 56, RoundsLost = 58 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 66.0, MatchesPlayed = 5, RoundsWon = 75, RoundsLost = 60 }
                }
            });

            teams.Add(new Team
            {
                Name = "Falcons",
                Logo = "Services/logo/falcons.png",
                MapStats = new Dictionary<string, MapStat>
                {
                    ["mirage"] = new MapStat { MapName = "Mirage", WinRate = 80.0, MatchesPlayed = 12, RoundsWon = 170, RoundsLost = 110 },
                    ["inferno"] = new MapStat { MapName = "Inferno", WinRate = 65.0, MatchesPlayed = 10, RoundsWon = 140, RoundsLost = 120 },
                    ["nuke"] = new MapStat { MapName = "Nuke", WinRate = 85.0, MatchesPlayed = 11, RoundsWon = 165, RoundsLost = 90 },
                    ["anubis"] = new MapStat { MapName = "Anubis", WinRate = 70.0, MatchesPlayed = 8, RoundsWon = 115, RoundsLost = 88 },
                    ["ancient"] = new MapStat { MapName = "Ancient", WinRate = 75.0, MatchesPlayed = 7, RoundsWon = 105, RoundsLost = 72 },
                    ["dust2"] = new MapStat { MapName = "Dust2", WinRate = 60.0, MatchesPlayed = 6, RoundsWon = 88, RoundsLost = 78 },
                    ["vertigo"] = new MapStat { MapName = "Vertigo", WinRate = 50.0, MatchesPlayed = 4, RoundsWon = 55, RoundsLost = 55 }
                }
            });
        }

        /// <summary>
        /// Возвращает все команды.
        /// </summary>
        public List<Team> GetAllTeams()
        {
            return new List<Team>(teams);
        }

        /// <summary>
        /// Ищет команду по названию.
        /// </summary>
        public Team? GetTeam(string teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName)) return null;

            string name = teamName.Trim();
            return teams.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Возвращает пул карт.
        /// </summary>
        /// <returns>Список названий карт.</returns>
        public List<string> GetMaps()
        {
            return new List<string>(Maps);
        }

        public bool AddTeam(string name, string logo, out string error)
        {
            error = string.Empty;
            name = (name ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(name))
            {
                error = "Название команды не может быть пустым";
                return false;
            }

            if (GetTeam(name) != null)
            {
                error = $"Команда {name} уже существует";
                return false;
            }

            teams.Add(new Team { Name = name, Logo = (logo ?? string.Empty).Trim() });
            return true;
        }
        public bool UpdateTeam(string oldName, string newName, string logo, out string error)
        {
            error = string.Empty;
            newName = (newName ?? string.Empty).Trim();

            var team = GetTeam(oldName);
            if (team == null)
            {
                error = "Команда не найдена";
                return false;
            }

            if (string.IsNullOrEmpty(newName))
            {
                error = "Название команды не может быть пустым";
                return false;
            }

            var existingTeam = GetTeam(newName);
            if (existingTeam != null && existingTeam != team)
            {
                error = $"Команда {newName} уже существует";
                return false;
            }

            //Обновляем имя и логотип
            team.Name = newName;
            team.Logo = (logo ?? string.Empty).Trim();
            return true;
        }

        public bool SaveMapStat(string teamName, MapStat stat, out string error)
        {
            error = string.Empty;

            var team = GetTeam(teamName);
            if (team == null)
            {
                error = "Команда не найдена";
                return false;
            }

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

            team.SetMapStat(stat);
            return true;
        }


        public bool DeleteTeam(string name, out string error)
        {
            error = string.Empty;

            var team = GetTeam(name);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            teams.Remove(team);
            return true;
        }

        public bool DeleteMapStat(string teamName, string mapName, out string error)
        {
            error = string.Empty;

            var team = GetTeam(teamName);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            if (!team.RemoveMapStat(mapName))
            {
                error = $"У команды {team.Name} нет статистики по карте {mapName}.";
                return false;
            }

            return true;
        }
    }
}
