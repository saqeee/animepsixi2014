using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;
using DataAccessLayer;

namespace EsportsCore.Services
{
    /// <summary>
    /// CRUD над командами и их статистикой по картам
    /// </summary>
    public class DataService : IDataService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Team> teams;
        private readonly IRepository<MapStat> stats;

        private static readonly string[] Maps = { "Mirage", "Inferno", "Nuke", "Anubis", "Ancient", "Dust2", "Vertigo" };

        /// <summary>
        /// Создает сервис и получает необходимые репозитории из Unit of Work.
        /// </summary>
        /// <param name="unitOfWork">Единица работы, предоставляющая общие репозитории.</param>
        public DataService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
            teams = unitOfWork.GetRepository<Team>();
            stats = unitOfWork.GetRepository<MapStat>();
        }

        /// <summary>
        /// Возвращает все команды
        /// </summary>
        /// <returns>Список команд из БД в каждой уже подставлена статистика по картам</returns>
        public List<Team> GetAllTeams()
        {
            var allStats = stats.ReadAll();
            var result = teams.ReadAll().ToList(); // ЛЕКЦИЯ: ReadAll() возвращает IEnumerable, а метод отдаёт List
            foreach (var team in result) AttachStats(team, allStats);
            return result;
        }

        /// <summary>
        /// Ищет команду по названию
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <returns>Команда со статистикой или null если не найдена или название пустое</returns>
        public Team? GetTeam(string teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName)) return null;

            string name = teamName.Trim();
            var team = teams.ReadAll().FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (team != null) AttachStats(team, stats.ReadAll());
            return team;
        }

        /// <summary>
        /// кладет в Team.MapStats строки статистики из БД у которых TeamId равен Id команды
        /// </summary>
        private static void AttachStats(Team team, IEnumerable<MapStat> allStats)
        {
            team.MapStats.Clear();

            foreach (var stat in allStats.Where(s => s.TeamId == team.Id))
            {
                team.SetMapStat(stat);
            }
        }

        /// <summary>
        /// Возвращает пул карт
        /// </summary>
        /// <returns>Список названий карт</returns>
        public List<string> GetMaps()
        {
            return new List<string>(Maps);
        }

        /// <summary>
        /// Добавляет команду
        /// </summary>
        /// <param name="name">Название команды</param>
        /// <param name="logo">Путь к логотипу</param>
        /// <param name="error">Текст ошибки если добавить не удалось</param>
        /// <returns>true если команда добавлена иначе false</returns>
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

            ExecuteInTransaction(() =>
                teams.Create(new Team { Name = name, Logo = (logo ?? string.Empty).Trim() }));
            return true;
        }

        /// <summary>
        /// Меняет название и логотип команды
        /// </summary>
        /// <param name="oldName">Текущее название команды</param>
        /// <param name="newName">Новое название команды</param>
        /// <param name="logo">Новый путь к логотипу</param>
        /// <param name="error">Текст ошибки если сохранить не удалось</param>
        /// <returns>true если изменения сохранены иначе false.</returns>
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
            if (existingTeam != null && existingTeam.Id != team.Id)
            {
                error = $"Команда {newName} уже существует";
                return false;
            }

            team.Name = newName;
            team.Logo = (logo ?? string.Empty).Trim();
            ExecuteInTransaction(() => teams.Update(team));
            return true;
        }

        /// <summary>
        /// Добавляет статистику команды по карте или заменяет уже существующую
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="stat">Статистика по карте</param>
        /// <param name="error">Текст ошибки если сохранить не удалось</param>
        /// <returns>true если статистика сохранена иначе false.</returns>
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

            // если статистика по этой карте уже есть обновляем ту же запись иначе добавляем новую
            stat.TeamId = team.Id;
            var existing = team.GetMapStat(stat.MapName);
            ExecuteInTransaction(() =>
            {
                if (existing == null)
                {
                    stats.Create(stat);
                }
                else
                {
                    stat.Id = existing.Id;
                    stats.Update(stat);
                }
            });
            return true;
        }

        /// <summary>
        /// Удаляет команду вместе со всей её статистикой
        /// </summary>
        /// <param name="name">Название команды</param>
        /// <param name="error">Текст ошибки если удалить не удалось</param>
        /// <returns>true если команда удалена иначе false</returns>
        public bool DeleteTeam(string name, out string error)
        {
            error = string.Empty;

            var team = GetTeam(name);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            // Удаление статистики и команды фиксируется одной транзакцией.
            ExecuteInTransaction(() =>
            {
                foreach (var stat in stats.ReadAll().Where(s => s.TeamId == team.Id))
                {
                    stats.Delete(stat);
                }

                teams.Delete(team);
            });
            return true;
        }

        /// <summary>
        /// Удаляет статистику команды по карте
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="mapName">Название карты</param>
        /// <param name="error">Текст ошибки если удалить не удалось</param>
        /// <returns>true если статистика удалена иначе false.</returns>
        public bool DeleteMapStat(string teamName, string mapName, out string error)
        {
            error = string.Empty;

            var team = GetTeam(teamName);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            var stat = team.GetMapStat(mapName);
            if (stat == null)
            {
                error = $"У команды {team.Name} нет статистики по карте {mapName}.";
                return false;
            }

            ExecuteInTransaction(() => stats.Delete(stat));
            return true;
        }

        /// <summary>
        /// Выполняет одну логическую операцию в транзакции.
        /// При ошибке все изменения этой операции отменяются.
        /// </summary>
        private void ExecuteInTransaction(Action action)
        {
            unitOfWork.BeginTransaction();
            try
            {
                action();
                unitOfWork.Commit();
            }
            catch
            {
                unitOfWork.Rollback();
                throw;
            }
        }
    }
}
