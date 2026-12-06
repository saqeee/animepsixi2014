using System;
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Models;
using EsportsCore.Services;
using Shared;
using Shared.DTO;

namespace EsportsPresenter.Presenters
{
    /// <summary>
    /// Управляет взаимодействием представл и сервисов команд
    /// </summary>
    public class TeamsPresenter : IDisposable
    {
        private readonly ITeamsView _view;
        private readonly IAppServices _services;
        /// <summary>
        /// Создает презентер
        /// </summary>
        /// <param name="view">Представлекние для управления командами</param>
        /// <param name="services">Сервисы приложения</param>
        public TeamsPresenter(ITeamsView view, IAppServices services)
        {

            _view = view;
            _services = services;
            _services.TeamEditor.DataChanged += OnModelDataChanged;

            _view.AddTeamEvent += AddTeam;
            _view.UpdateTeamEvent += UpdateTeam;
            _view.DeleteTeamEvent += DeleteTeam;
            _view.TeamSelectionChangedEvent += ShowTeam;
            _view.SaveMapStatEvent += SaveMapStat;
            _view.DeleteMapStatEvent += DeleteMapStat;

            LoadMaps();
            RefreshTeams(null);

        }

        /// <summary>
        /// Обрабатывает уведомления об изменении данных команд
        /// </summary>
        private void OnModelDataChanged(object? sender, TeamDataChangedEventArgs e)
        {
            switch (e.ChangeType)
            {
                case TeamDataChangeType.TeamAdded:
                case TeamDataChangeType.TeamUpdated:
                    RefreshTeams(e.TeamName);
                    break;

                case TeamDataChangeType.TeamDeleted:
                    RefreshTeams(null);
                    break;

                case TeamDataChangeType.MapStatSaved:
                case TeamDataChangeType.MapStatDeleted:
                    ShowTeam(e.TeamName);
                    break;
            }
        }

        private void LoadMaps()
        {
            _view.ShowMaps(_services.TeamQuery.GetMaps());
        }

        private void ShowTeam(string? teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName))
            {
                _view.ShowSelectedTeam(null, new List<MapStatDTO>());
                return;
            }

            var team = _services.TeamQuery.GetTeam(teamName);

            if (team == null)
            {
                _view.ShowSelectedTeam(null, new List<MapStatDTO>());
                return;
            }

            var stats = team.MapStats.Values
                .OrderBy(stat => stat.MapName)
                .Select(stat => new MapStatDTO
                {
                    MapName = stat.MapName,
                    WinRate = stat.WinRate,
                    MatchesPlayed = stat.MatchesPlayed,
                    RoundsWon = stat.RoundsWon,
                    RoundsLost = stat.RoundsLost
                })
                .ToList();

            var teamDTO = new TeamDTO(team.Name, team.Logo);

            _view.ShowSelectedTeam(teamDTO, stats);
        }

        private void RefreshTeams(string? selectedTeamName)
        {
            var teams = _services.TeamQuery.GetAllTeams()
                .Select(team => new TeamDTO(team.Name, team.Logo))
                .ToList();
            _view.ShowTeams(teams, selectedTeamName);
            ShowTeam(selectedTeamName);
        }

        private void AddTeam(TeamDTO team)
        {
            if (!_services.TeamEditor.AddTeam(team.Name, team.Logo, out string error))
            {
                _view.ShowMessage(error, true);
                return;
            }

            _view.ShowMessage($"Команда {team.Name} добавлена. Теперь можно внести статистику по картам.", false);
        }

        private void UpdateTeam(string oldName, TeamDTO team)
        {
            if (!_services.TeamEditor.UpdateTeam(oldName, team.Name, team.Logo, out string error))
            {
                _view.ShowMessage(error, true);
                return;
            }

            _view.ShowMessage("Изменения сохранены", false);
        }

        private void DeleteTeam(string teamName)
        {
            if (!_services.TeamEditor.DeleteTeam(teamName, out string error))
            {
                _view.ShowMessage(error, true);
                return;
            }

            _view.ShowMessage($"Команда {teamName} удалена.", false);
        }

        private void SaveMapStat(string teamName, MapStatDTO statDTO)
        {
            var stat = new MapStat
            {
                MapName = statDTO.MapName,
                WinRate = statDTO.WinRate,
                MatchesPlayed = statDTO.MatchesPlayed,
                RoundsWon = statDTO.RoundsWon,
                RoundsLost = statDTO.RoundsLost
            };

            if (!_services.TeamEditor.SaveMapStat(teamName, stat, out string error))
            {
                _view.ShowMessage(error, true);
                return;
            }

            _view.ShowMessage($"Статистика по карте {stat.MapName} сохранена.", false);
        }

        private void DeleteMapStat(string teamName, string mapName)
        {
            if (!_services.TeamEditor.DeleteMapStat(teamName, mapName, out string error))
            {
                _view.ShowMessage(error, true);
                return;
            }

            _view.ShowMessage($"Статистика по карте {mapName} удалена.", false);
        }

        /// <summary>
        /// Освобождает подписки на события представления и модели
        /// </summary>
        public void Dispose()
        {
            _services.TeamEditor.DataChanged -= OnModelDataChanged;

            _view.AddTeamEvent -= AddTeam;
            _view.UpdateTeamEvent -= UpdateTeam;
            _view.DeleteTeamEvent -= DeleteTeam;
            _view.TeamSelectionChangedEvent -= ShowTeam;
            _view.SaveMapStatEvent -= SaveMapStat;
            _view.DeleteMapStatEvent -= DeleteMapStat;
        }
    }
}
