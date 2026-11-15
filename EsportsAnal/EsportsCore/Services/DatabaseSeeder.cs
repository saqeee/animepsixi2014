using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Abstractions;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>
    /// Заполняет пустую БД стартовыми командами и их статистикой по картам
    /// </summary>
    public class DatabaseSeeder
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Team> teams;
        private readonly IRepository<MapStat> stats;

        /// <summary>
        /// Создает заполнитель БД и получает репозитории из Unit of Work.
        /// </summary>
        /// <param name="unitOfWork">Общая единица работы для репозиториев.</param>
        public DatabaseSeeder(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
            teams = unitOfWork.GetRepository<Team>();
            stats = unitOfWork.GetRepository<MapStat>();
        }

        /// <summary>
        /// Добавляет стартовые данные, только если в БД нет ни одной команды
        /// </summary>
        public void SeedIfEmpty()
        {
            if (teams.ReadAll().Any()) return;
            LoadData();
        }

        /// <summary>
        /// Заполняет список команд стартовыми данными
        /// </summary>
        private void LoadData()
        {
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

            unitOfWork.BeginTransaction();
            try
            {
                foreach (var team in seed)
                {
                    teams.Create(team);
                    foreach (var stat in team.MapStats.Values)
                    {
                        stat.TeamId = team.Id;
                        stats.Create(stat);
                    }
                }

                unitOfWork.Commit();
            }
            catch
            {
                if (unitOfWork.IsInTransaction) unitOfWork.Rollback();
                throw;
            }
        }
    }
}
