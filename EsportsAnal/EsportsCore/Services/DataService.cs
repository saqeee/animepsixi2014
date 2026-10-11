using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;
using DataAccessLayer; // ПР2: репозитории

namespace EsportsCore.Services
{
    /// <summary>
    /// Бизнес-логика работы с данными: CRUD над командами и их статистикой по картам.
    /// ПР2: данные хранятся в БД и доступны через IRepository, а не в списке в памяти.
    /// </summary>
    public class DataService
    {
        // ПР2: список List<Team> заменён репозиториями. Сценарий работы с БД выбирается этими строками:
        // EntityRepository - Entity Framework, DapperRepository - Dapper (поменять оба типа в обеих строках).
        /// <summary>Хранилище команд.</summary>
        private readonly IRepository<Team> teams = new EntityRepository<Team>();
        // private readonly IRepository<Team> teams = new DapperRepository<Team>();

        /// <summary>Хранилище статистики по картам.</summary>
        private readonly IRepository<MapStat> stats = new EntityRepository<MapStat>();
        // private readonly IRepository<MapStat> stats = new DapperRepository<MapStat>();

        /// <summary>Пул карт: статистику можно хранить только по этим картам.</summary>
        private static readonly string[] Maps = { "Mirage", "Inferno", "Nuke", "Anubis", "Ancient", "Dust2", "Vertigo" };

        /// <summary>
        /// Создаёт сервис и подключается к БД.
        /// Если база пустая, заполняет её стартовыми командами и статистикой.
        /// </summary>
        public DataService()
        {
            // ПР2: стартовые данные кладём в БД только если она пустая
            if (teams.ReadAll().Count == 0) LoadData();
        }

        /// <summary>
        /// Заполняет список команд стартовыми данными.
        /// </summary>
        private void LoadData()
        {
            // ПР2: собираем стартовые команды во временный список, потом сохраняем в БД
            var seed = new List<Team>();

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            seed.Add(new Team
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

            // ПР2: сохраняем в БД: сначала команду (БД выдаёт ей Id), потом её статистику с этим Id
            foreach (var team in seed)
            {
                teams.Add(team);
                foreach (var stat in team.MapStats.Values)
                {
                    stat.TeamId = team.Id;
                    stats.Add(stat);
                }
            }
        }

        /// <summary>
        /// Возвращает все команды.
        /// </summary>
        /// <returns>Список команд из БД, в каждой уже подставлена статистика по картам.</returns>
        public List<Team> GetAllTeams()
        {
            // ПР2: читаем из БД; статистику по картам подставляем в каждую команду
            var allStats = stats.ReadAll();
            var result = teams.ReadAll();
            foreach (var team in result) AttachStats(team, allStats);
            return result;
        }

        /// <summary>
        /// Ищет команду по названию (регистр не важен).
        /// </summary>
        /// <param name="teamName">Название команды.</param>
        /// <returns>Команда со статистикой или null, если не найдена или название пустое.</returns>
        public Team? GetTeam(string teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName)) return null;

            string name = teamName.Trim();
            // ПР2: ищем среди команд из БД
            var team = teams.ReadAll().FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (team != null) AttachStats(team, stats.ReadAll());
            return team;
        }

        /// <summary>
        /// ПР2: кладёт в Team.MapStats строки статистики из БД, у которых TeamId равен Id команды.
        /// </summary>
        private static void AttachStats(Team team, List<MapStat> allStats)
        {
            foreach (var stat in allStats.Where(s => s.TeamId == team.Id))
            {
                team.SetMapStat(stat);
            }
        }

        /// <summary>
        /// Возвращает пул карт.
        /// </summary>
        /// <returns>Список названий карт.</returns>
        public List<string> GetMaps()
        {
            return new List<string>(Maps);
        }

        /// <summary>
        /// Добавляет команду.
        /// </summary>
        /// <param name="name">Название команды.</param>
        /// <param name="logo">Путь к логотипу (может быть пустым).</param>
        /// <param name="error">Текст ошибки, если добавить не удалось.</param>
        /// <returns>true, если команда добавлена; иначе false.</returns>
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

            teams.Add(new Team { Name = name, Logo = (logo ?? string.Empty).Trim() }); // ПР2: было teams.Add в список
            return true;
        }

        /// <summary>
        /// Меняет название и логотип команды.
        /// </summary>
        /// <param name="oldName">Текущее название команды.</param>
        /// <param name="newName">Новое название команды.</param>
        /// <param name="logo">Новый путь к логотипу.</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось.</param>
        /// <returns>true, если изменения сохранены; иначе false.</returns>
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
            // ПР2: сравниваем по Id, потому что из БД каждый раз приходят новые объекты и сравнение ссылок не работает
            if (existingTeam != null && existingTeam.Id != team.Id)
            {
                error = $"Команда {newName} уже существует";
                return false;
            }

            team.Name = newName;
            team.Logo = (logo ?? string.Empty).Trim();
            teams.Update(team); // ПР2: сохраняем изменения в БД
            return true;
        }

        /// <summary>
        /// Добавляет статистику команды по карте или заменяет уже существующую.
        /// </summary>
        /// <param name="teamName">Название команды.</param>
        /// <param name="stat">Статистика по карте.</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось.</param>
        /// <returns>true, если статистика сохранена; иначе false.</returns>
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

            // ПР2: если статистика по этой карте уже есть - обновляем ту же запись, иначе добавляем новую
            stat.TeamId = team.Id;
            var existing = team.GetMapStat(stat.MapName);
            if (existing == null)
            {
                stats.Add(stat);
            }
            else
            {
                stat.Id = existing.Id;
                stats.Update(stat);
            }

            return true;
        }

        /// <summary>
        /// Удаляет команду вместе со всей её статистикой.
        /// </summary>
        /// <param name="name">Название команды.</param>
        /// <param name="error">Текст ошибки, если удалить не удалось.</param>
        /// <returns>true, если команда удалена; иначе false.</returns>
        public bool DeleteTeam(string name, out string error)
        {
            error = string.Empty;

            var team = GetTeam(name);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            // ПР2: сначала удаляем статистику команды, потом саму команду
            foreach (var stat in stats.ReadAll().Where(s => s.TeamId == team.Id))
            {
                stats.Delete(stat.Id);
            }

            teams.Delete(team.Id);
            return true;
        }

        /// <summary>
        /// Удаляет статистику команды по карте.
        /// </summary>
        /// <param name="teamName">Название команды.</param>
        /// <param name="mapName">Название карты.</param>
        /// <param name="error">Текст ошибки, если удалить не удалось.</param>
        /// <returns>true, если статистика удалена; иначе false.</returns>
        public bool DeleteMapStat(string teamName, string mapName, out string error)
        {
            error = string.Empty;

            var team = GetTeam(teamName);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            // ПР2: находим запись статистики и удаляем её из БД по Id
            var stat = team.GetMapStat(mapName);
            if (stat == null)
            {
                error = $"У команды {team.Name} нет статистики по карте {mapName}.";
                return false;
            }

            stats.Delete(stat.Id);
            return true;
        }
    }
}
