using DataAccessLayer;
using EsportsCore.Models;

namespace EsportsCore.Services
{
    /// <summary>CRUD над командами и статистикой по картам</summary>
    public class DataService : ITeamQueryService, ITeamEditorService
    {
        /// <summary>
        /// Возникает после успешного изменения данных
        /// </summary>
        public event EventHandler<TeamDataChangedEventArgs>? DataChanged;

        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Team> teams;
        private readonly IRepository<MapStat> stats;

        /// <summary>
        /// Создает сервис и получает необходимые репозитории из Unit of Work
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
        /// <returns>Список команд из БД, в каждой уже подставлена статистика по картам</returns>
        public List<Team> GetAllTeams()
        {
            var allStats = stats.ReadAll();
            var result = teams.ReadAll().ToList();
            foreach (var team in result) AttachStats(team, allStats);
            return result;
        }

        /// <summary>
        /// Ищет команду по названию
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <returns>Команда со статистикой или null, если не найдена или название пустое</returns>
        public Team? GetTeam(string teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName)) return null;

            string name = teamName.Trim();
            var team = teams.ReadAll().FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (team != null) AttachStats(team, stats.ReadAll());
            return team;
        }

        /// <summary>
        /// кладет в Team.MapStats строки статистики из БД, у которых TeamId равен Id команды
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
            return MapCatalog.ToList();
        }

        /// <summary>
        /// Добавляет команду
        /// </summary>
        /// <param name="name">Название команды</param>
        /// <param name="logo">Путь к логотипу</param>
        /// <param name="error">Текст ошибки если добавить не удалось</param>
        /// <returns>true, если команда добавлена иначе false</returns>
        public bool AddTeam(string name, string logo, out string error)
        {
            error = string.Empty;

            if (!TeamValidator.TryNormalizeName(name, out name, out error))
            {
                return false;
            }

            if (GetTeam(name) != null)
            {
                error = $"Команда {name} уже существует";
                return false;
            }

            ExecuteInTransaction(() => teams.Create(new Team { Name = name, Logo = (logo ?? string.Empty).Trim() }));
            NotifyDataChanged(TeamDataChangeType.TeamAdded, name);
            return true;
        }

        /// <summary>
        /// Меняет название и логотип команды
        /// </summary>
        /// <param name="oldName">Текущее название команды</param>
        /// <param name="newName">Новое название команды</param>
        /// <param name="logo">Новый путь к логотипу</param>
        /// <param name="error">Текст ошибки если сохранить не удалось</param>
        /// <returns>true, если изменения сохранены иначе false</returns>
        public bool UpdateTeam(string oldName, string newName, string logo, out string error)
        {
            error = string.Empty;

            var team = GetTeam(oldName);
            if (team == null)
            {
                error = "Команда не найдена";
                return false;
            }

            if (!TeamValidator.TryNormalizeName(newName, out newName, out error))
            {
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
            NotifyDataChanged(TeamDataChangeType.TeamUpdated, team.Name);
            return true;
        }

        /// <summary>
        /// Добавляет статистику команды по карте или заменяет уже существующую
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="stat">Статистика по карте</param>
        /// <param name="error">Текст ошибки если сохранить не удалось</param>
        /// <returns>true, если статистика сохранена иначе false</returns>
        public bool SaveMapStat(string teamName, MapStat stat, out string error)
        {
            error = string.Empty;

            var team = GetTeam(teamName);
            if (team == null)
            {
                error = "Команда не найдена";
                return false;
            }

            if (!TeamValidator.TryValidateStat(stat, out error))
            {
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
            NotifyDataChanged(TeamDataChangeType.MapStatSaved, team.Name);
            return true;
        }

        /// <summary>
        /// Удаляет команду вместе со всей еe статистикой
        /// </summary>
        /// <param name="name">Название команды</param>
        /// <param name="error">Текст ошибки если удалить не удалось</param>
        /// <returns>true, если команда удалена иначе false</returns>
        public bool DeleteTeam(string name, out string error)
        {
            error = string.Empty;

            var team = GetTeam(name);
            if (team == null)
            {
                error = "Команда не найдена.";
                return false;
            }

            // Удаление статистики и команды фиксируется одной транзакцией
            ExecuteInTransaction(() =>
            {
                foreach (var stat in stats.ReadAll().Where(s => s.TeamId == team.Id))
                {
                    stats.Delete(stat);
                }

                teams.Delete(team);
            });
            NotifyDataChanged(TeamDataChangeType.TeamDeleted, team.Name);
            return true;
        }

        /// <summary>
        /// Удаляет статистику команды по карте
        /// </summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="mapName">Название карты</param>
        /// <param name="error">Текст ошибки, если удалить не удалось</param>
        /// <returns>true, если статистика удалена, иначе false</returns>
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
            NotifyDataChanged(TeamDataChangeType.MapStatDeleted, team.Name);
            return true;
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении данных
        /// </summary>
        private void NotifyDataChanged(TeamDataChangeType changeType, string teamName)
        {
            DataChanged?.Invoke(this, new TeamDataChangedEventArgs(changeType, teamName));
        }

        /// <summary>
        /// Выполняет одну логическую операцию в транзакции. При ошибке все изменения этой операции отменяются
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
                // Commit мог закрыть транзакцию сам, тогда откатывать уже нечего
                if (unitOfWork.IsInTransaction) unitOfWork.Rollback();
                throw;
            }
        }
    }
}
