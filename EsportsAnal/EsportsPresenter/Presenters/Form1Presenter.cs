using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using EsportsCore.Services;
using Shared;
using Shared.DTO;

namespace EsportsPresenter.Presenters
{
    /// <summary>
    /// Управляет взаимодействием представления и сервисов сравнения команд
    /// </summary>
    public class Form1Presenter : IDisposable
    {
        private readonly IForm1View _view;
        private readonly IAppServices _services;

        /// <summary>
        /// Создает Presenter и связывает события представления с сервисами
        /// </summary>
        /// <param name="view">Представление сравнения команд</param>
        /// <param name="services">Сервисы приложения</param>
        public Form1Presenter(IForm1View view, IAppServices services)
        {
            _view = view;
            _services = services;
            _services.TeamEditor.DataChanged += OnModelDataChanged;

            _view.TeamASelectionChangedEvent += UpdateTeamALogo;
            _view.TeamBSelectionChangedEvent += UpdateTeamBLogo;
            _view.CompareRequestedEvent += CompareTeams;

            LoadInitialData();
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
                case TeamDataChangeType.TeamDeleted:
                    LoadInitialData();
                    break;

                case TeamDataChangeType.MapStatSaved:
                case TeamDataChangeType.MapStatDeleted:
                    _view.ShowComparisonResult(new ComparisonDTO
                    {
                        Success = false,
                        Message = "Статистика изменилась. Выполните сравнение повторно."
                    });
                    break;
            }
        }
        private void LoadInitialData()
        {
            var teams = _services.TeamQuery.GetAllTeams()
                .Select(team => new TeamDTO(team.Name, team.Logo))
                .ToList();

            _view.ShowTeams(teams);
            _view.ShowMaps(_services.TeamQuery.GetMaps());
        }

        private void UpdateTeamALogo(string? teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                return;

            var team = _services.TeamQuery.GetTeam(teamName);
            _view.ShowTeamALogo(team?.Logo);
        }

        private void UpdateTeamBLogo(string? teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                return;

            var team = _services.TeamQuery.GetTeam(teamName);
            _view.ShowTeamBLogo(team?.Logo);
        }

        private void CompareTeams(string teamAName, string teamBName, string mapName)
        {
            var result = _services.Comparison.Compare(
                teamAName,
                teamBName,
                mapName);

            var resultDTO = new ComparisonDTO
            {
                Success = result.Success,
                Message = result.Message,
                TeamAName = result.TeamA?.Name ?? teamAName,
                TeamBName = result.TeamB?.Name ?? teamBName,
                WinnerName = result.WinnerName,
                WinRateDiff = result.WinRateDiff
            };

            if (result.StatA != null)
            {
                resultDTO.StatA = new MapStatDTO
                {
                    MapName = result.StatA.MapName,
                    WinRate = result.StatA.WinRate,
                    MatchesPlayed = result.StatA.MatchesPlayed,
                    RoundsWon = result.StatA.RoundsWon,
                    RoundsLost = result.StatA.RoundsLost
                };
            }

            if (result.StatB != null)
            {
                resultDTO.StatB = new MapStatDTO
                {
                    MapName = result.StatB.MapName,
                    WinRate = result.StatB.WinRate,
                    MatchesPlayed = result.StatB.MatchesPlayed,
                    RoundsWon = result.StatB.RoundsWon,
                    RoundsLost = result.StatB.RoundsLost
                };
            }

            _view.ShowComparisonResult(resultDTO);
        }

        /// <summary>
        /// Освобождает подписки на события представления и модели
        /// </summary>
        public void Dispose()
        {
            _services.TeamEditor.DataChanged -= OnModelDataChanged;

            _view.TeamASelectionChangedEvent -= UpdateTeamALogo;
            _view.TeamBSelectionChangedEvent -= UpdateTeamBLogo;
            _view.CompareRequestedEvent -= CompareTeams;
        }
    }
}

