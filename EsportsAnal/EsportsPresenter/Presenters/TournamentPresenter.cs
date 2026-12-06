
using System.Collections.Generic;
using System.Linq;
using EsportsCore.Services;
using Shared;
using Shared.DTO;

namespace EsportsPresenter.Presenters
{
    /// <summary>
    /// Управляет турнирной сеткой и взаимодействием с представлением
    /// </summary>
    public class TournamentPresenter : IDisposable
    {
        private readonly ITournamentView _view;
        private readonly IAppServices _services;
        private readonly ITournamentNavigation _navigation;

        private List<string> _teamNames = new List<string>();

        /// <summary>
        /// Создает Presenter и связывает события представления с сервисами
        /// </summary>
        /// <param name="view">Представление турнирной сетки</param>
        /// <param name="services">Сервисы приложения</param>
        /// <param name="navigation">Навигация между окнами</param>
        public TournamentPresenter(
            ITournamentView view,
            IAppServices services,
            ITournamentNavigation navigation)
        {
            _view = view;
            _services = services;
            _navigation = navigation;

            _services.TeamEditor.DataChanged += OnModelDataChanged;

            _view.BracketSelectionChangedEvent += Recalculate;
            _view.ExtraStatisticsRequestedEvent += _navigation.OpenExtraStatistics;
            _view.TeamsManagementRequestedEvent += _navigation.OpenTeamsManagement;

            LoadInitialTeams();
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
                    LoadInitialTeams();
                    break;

                case TeamDataChangeType.MapStatSaved:
                case TeamDataChangeType.MapStatDeleted:
                    Recalculate(_view.GetCurrentSelection());
                    break;
            }
        }

        private void LoadInitialTeams()
        {
            _teamNames = _services.TeamQuery.GetAllTeams()
                .Select(team => team.Name)
                .ToList();

            _view.ShowInitialTeams(_teamNames);

            Recalculate(_view.GetCurrentSelection());
        }

        private void Recalculate(TournamentBracketDTO selection)
        {
            var result = new TournamentBracketDTO();

            // Четыре четвертьфинала
            for (int i = 0; i < 4; i++)
            {
                var selected = GetMatch(selection.QuarterFinals, i);

                result.QuarterFinals.Add(
                    CalculateMatch(
                        selected.TeamAName,
                        selected.TeamBName,
                        _teamNames,
                        _teamNames));
            }

            var qf1 = result.QuarterFinals[0];
            var qf2 = result.QuarterFinals[1];
            var qf3 = result.QuarterFinals[2];
            var qf4 = result.QuarterFinals[3];

            var selectedSf1 = GetMatch(selection.SemiFinals, 0);
            var selectedSf2 = GetMatch(selection.SemiFinals, 1);

            List<string> sf1AOptions = GetPairOptions(qf1);
            List<string> sf1BOptions = GetPairOptions(qf2);
            List<string> sf2AOptions = GetPairOptions(qf3);
            List<string> sf2BOptions = GetPairOptions(qf4);

            string? sf1A = ChooseTeam(
                selectedSf1.TeamAName, qf1.WinnerName, sf1AOptions);

            string? sf1B = ChooseTeam(
                selectedSf1.TeamBName, qf2.WinnerName, sf1BOptions);

            string? sf2A = ChooseTeam(
                selectedSf2.TeamAName, qf3.WinnerName, sf2AOptions);

            string? sf2B = ChooseTeam(
                selectedSf2.TeamBName, qf4.WinnerName, sf2BOptions);

            var sf1 = CalculateMatch(sf1A, sf1B, sf1AOptions, sf1BOptions);
            var sf2 = CalculateMatch(sf2A, sf2B, sf2AOptions, sf2BOptions);

            result.SemiFinals.Add(sf1);
            result.SemiFinals.Add(sf2);

            var selectedFinal = selection.GrandFinal;

            List<string> finalAOptions = GetPairOptions(sf1);
            List<string> finalBOptions = GetPairOptions(sf2);

            string? finalA = ChooseTeam(
                selectedFinal.TeamAName, sf1.WinnerName, finalAOptions);

            string? finalB = ChooseTeam(
                selectedFinal.TeamBName, sf2.WinnerName, finalBOptions);

            result.GrandFinal = CalculateMatch(
                finalA,
                finalB,
                finalAOptions,
                finalBOptions);

            result.ChampionName = result.GrandFinal.WinnerName;

            _view.ShowBracket(result);
        }

        private TournamentMatchDTO CalculateMatch(
            string? teamAName,
            string? teamBName,
            List<string> teamAOptions,
            List<string> teamBOptions)
        {
            var result = new TournamentMatchDTO
            {
                TeamAName = teamAName,
                TeamBName = teamBName,
                TeamAOptions = teamAOptions.ToList(),
                TeamBOptions = teamBOptions.ToList()
            };

            if (string.IsNullOrEmpty(teamAName) ||
                string.IsNullOrEmpty(teamBName) ||
                teamAName == teamBName)
            {
                return result;
            }

            var teamA = _services.TeamQuery.GetTeam(teamAName);
            var teamB = _services.TeamQuery.GetTeam(teamBName);

            var match = _services.Tournament.PredictMatch(teamA, teamB);

            result.HasPrediction = true;
            result.ProbabilityA = match.ProbabilityA;
            result.ProbabilityB = match.ProbabilityB;
            result.TeamAIsWinner = match.Winner == teamA;
            result.WinnerName = match.Winner?.Name;

            return result;
        }

        private static List<string> GetPairOptions(TournamentMatchDTO match)
        {
            var options = new List<string>();

            if (!string.IsNullOrEmpty(match.TeamAName))
                options.Add(match.TeamAName);

            if (!string.IsNullOrEmpty(match.TeamBName) &&
                !options.Contains(match.TeamBName))
            {
                options.Add(match.TeamBName);
            }

            return options;
        }

        private static string? ChooseTeam(
            string? currentSelected,
            string? winnerName,
            List<string> options)
        {
            if (!string.IsNullOrEmpty(currentSelected) &&
                options.Contains(currentSelected))
            {
                return currentSelected;
            }

            if (!string.IsNullOrEmpty(winnerName) &&
                options.Contains(winnerName))
            {
                return winnerName;
            }

            return options.Count > 0 ? options[0] : null;
        }

        private static TournamentMatchDTO GetMatch(
            List<TournamentMatchDTO> matches, int index)
        {
            if (index >= matches.Count)
                return new TournamentMatchDTO();

            return matches[index];
        }

        /// <summary>
        /// Освобождает подписки на события представления и модели
        /// </summary>
        public void Dispose()
        {
            _services.TeamEditor.DataChanged -= OnModelDataChanged;

            _view.BracketSelectionChangedEvent -= Recalculate;
            _view.ExtraStatisticsRequestedEvent -= _navigation.OpenExtraStatistics;
            _view.TeamsManagementRequestedEvent -= _navigation.OpenTeamsManagement;
        }
    }
}
