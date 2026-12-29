using System.ComponentModel;
using EsportsCore.Services;
using Shared.DTO;

namespace EsportsViewModels
{
    /// <summary>Управляет турнирной сеткой</summary>
    public sealed class TournamentViewModel : ViewModel
    {
        private readonly IAppServices _services;
        private readonly EventHandler<TeamDataChangedEventArgs> _dataChangedHandler;
        private readonly PropertyChangedEventHandler _matchPropertyChangedHandler;
        private bool _isUpdating;
        private bool _subscribed;
        private string? _championName = string.Empty;
        private string _statusMessage = string.Empty;

        /// <summary>Список команд для выбора</summary>
        public BindingList<TeamDTO> Teams { get; } = new();

        /// <summary>Матчи четвертьфинала</summary>
        public BindingList<TournamentMatchDTO> QuarterFinals { get; } = new();

        /// <summary>Матчи полуфинала</summary>
        public BindingList<TournamentMatchDTO> SemiFinals { get; } = new();

        /// <summary>Матч финала</summary>
        public TournamentMatchDTO GrandFinal { get; }

        /// <summary>Название чемпиона турнира</summary>
        public string? ChampionName
        {
            get => _championName;
            set => SetField(ref _championName, value);
        }

        /// <summary>Текст состояния турнирной сетки</summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value ?? string.Empty);
        }

        /// <summary>Открывает окно сравнения команд</summary>
        public RelayCommand OpenComparisonCommand { get; }

        /// <summary>Открывает окно управления командами</summary>
        public RelayCommand OpenTeamsCommand { get; }

        /// <summary>Запрашивает открытие сравнения команд</summary>
        public event Action? ComparisonRequested;

        /// <summary>Запрашивает открытие управления командами</summary>
        public event Action? TeamsRequested;

        /// <summary>Создает модель турнирной сетки</summary>
        public TournamentViewModel(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            GrandFinal = new TournamentMatchDTO();

            for (int i = 0; i < 4; i++)
                QuarterFinals.Add(new TournamentMatchDTO());

            for (int i = 0; i < 2; i++)
                SemiFinals.Add(new TournamentMatchDTO());

            OpenComparisonCommand = new RelayCommand(OnOpenComparison);
            OpenTeamsCommand = new RelayCommand(OnOpenTeams);

            _dataChangedHandler = (_, e) => HandleDataChanged(e.ChangeType);
            _matchPropertyChangedHandler = (_, e) => HandleMatchPropertyChanged(e.PropertyName);

            foreach (var match in QuarterFinals)
                match.PropertyChanged += _matchPropertyChangedHandler;

            foreach (var match in SemiFinals)
                match.PropertyChanged += _matchPropertyChangedHandler;

            GrandFinal.PropertyChanged += _matchPropertyChangedHandler;
        }

        /// <summary>Загружает команды и строит начальную сетку</summary>
        public override void Initialize()
        {
            try
            {
                if (!_subscribed)
                {
                    _services.TeamEditor.DataChanged += _dataChangedHandler;
                    _subscribed = true;
                }

                LoadTeams();
                ResetQuarterFinals();
                Recalculate();
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }

            NotifyReady();
        }

        /// <summary>Освобождает подписки модели</summary>
        public override void Dispose()
        {
            if (_subscribed)
            {
                _services.TeamEditor.DataChanged -= _dataChangedHandler;
                _subscribed = false;
            }

            foreach (var match in QuarterFinals)
                match.PropertyChanged -= _matchPropertyChangedHandler;

            foreach (var match in SemiFinals)
                match.PropertyChanged -= _matchPropertyChangedHandler;

            GrandFinal.PropertyChanged -= _matchPropertyChangedHandler;
            base.Dispose();
        }

        private void OnOpenComparison()
        {
            ComparisonRequested?.Invoke();
        }

        private void OnOpenTeams()
        {
            TeamsRequested?.Invoke();
        }

        private void HandleDataChanged(TeamDataChangeType changeType)
        {
            try
            {
                switch (changeType)
                {
                    case TeamDataChangeType.TeamAdded:
                    case TeamDataChangeType.TeamUpdated:
                    case TeamDataChangeType.TeamDeleted:
                        LoadTeams();
                        ResetQuarterFinals();
                        Recalculate();
                        break;

                    case TeamDataChangeType.MapStatSaved:
                    case TeamDataChangeType.MapStatDeleted:
                        Recalculate();
                        break;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void HandleMatchPropertyChanged(string? propertyName)
        {
            if (_isUpdating)
                return;

            if (propertyName != nameof(TournamentMatchDTO.TeamAName) &&
                propertyName != nameof(TournamentMatchDTO.TeamBName))
                return;

            try
            {
                Recalculate();
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void LoadTeams()
        {
            var teams = _services.TeamQuery.GetAllTeams();
            Teams.Clear();

            foreach (var team in teams)
                Teams.Add(PresentationMapper.ToDto(team));
        }

        private void ResetQuarterFinals()
        {
            var allNames = Teams.Select(team => team.Name).ToList();

            _isUpdating = true;
            try
            {
                for (int i = 0; i < 4; i++)
                {
                    var match = QuarterFinals[i];
                    string? teamA = i * 2 < allNames.Count ? allNames[i * 2] : null;
                    string? teamB = i * 2 + 1 < allNames.Count ? allNames[i * 2 + 1] : null;
                    UpdateMatch(match, teamA, teamB, allNames, allNames);
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void Recalculate()
        {
            if (_isUpdating)
                return;

            _isUpdating = true;
            try
            {
                var allNames = Teams.Select(team => team.Name).ToList();
                foreach (var match in QuarterFinals)
                {
                    string? teamA = !string.IsNullOrEmpty(match.TeamAName) &&
                        allNames.Contains(match.TeamAName) ? match.TeamAName : null;
                    string? teamB = !string.IsNullOrEmpty(match.TeamBName) &&
                        allNames.Contains(match.TeamBName) ? match.TeamBName : null;
                    UpdateMatch(match, teamA, teamB, allNames, allNames);
                }

                var sf1 = SemiFinals[0];
                var sf2 = SemiFinals[1];
                var sf1AOptions = GetPairOptions(QuarterFinals[0]);
                var sf1BOptions = GetPairOptions(QuarterFinals[1]);
                var sf2AOptions = GetPairOptions(QuarterFinals[2]);
                var sf2BOptions = GetPairOptions(QuarterFinals[3]);

                string? sf1A = ChooseTeam(sf1.TeamAName, QuarterFinals[0].WinnerName, sf1AOptions);
                string? sf1B = ChooseTeam(sf1.TeamBName, QuarterFinals[1].WinnerName, sf1BOptions);
                string? sf2A = ChooseTeam(sf2.TeamAName, QuarterFinals[2].WinnerName, sf2AOptions);
                string? sf2B = ChooseTeam(sf2.TeamBName, QuarterFinals[3].WinnerName, sf2BOptions);

                UpdateMatch(sf1, sf1A, sf1B, sf1AOptions, sf1BOptions);
                UpdateMatch(sf2, sf2A, sf2B, sf2AOptions, sf2BOptions);

                var finalAOptions = GetPairOptions(sf1);
                var finalBOptions = GetPairOptions(sf2);
                string? finalA = ChooseTeam(GrandFinal.TeamAName, sf1.WinnerName, finalAOptions);
                string? finalB = ChooseTeam(GrandFinal.TeamBName, sf2.WinnerName, finalBOptions);

                UpdateMatch(GrandFinal, finalA, finalB, finalAOptions, finalBOptions);
                ChampionName = GrandFinal.WinnerName;
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void UpdateMatch(
            TournamentMatchDTO match,
            string? teamAName,
            string? teamBName,
            List<string> teamAOptions,
            List<string> teamBOptions)
        {
            if (!match.TeamAOptions.SequenceEqual(teamAOptions))
                match.TeamAOptions = teamAOptions.ToList();

            if (!match.TeamBOptions.SequenceEqual(teamBOptions))
                match.TeamBOptions = teamBOptions.ToList();

            match.TeamAName = teamAName ?? string.Empty;
            match.TeamBName = teamBName ?? string.Empty;
            ApplyPrediction(match);
        }

        private void ApplyPrediction(TournamentMatchDTO match)
        {
            string? teamAName = match.TeamAName;
            string? teamBName = match.TeamBName;

            if (string.IsNullOrEmpty(teamAName) ||
                string.IsNullOrEmpty(teamBName) ||
                teamAName == teamBName)
            {
                ClearPrediction(match);
                return;
            }

            var teamA = _services.TeamQuery.GetTeam(teamAName);
            var teamB = _services.TeamQuery.GetTeam(teamBName);

            if (teamA == null || teamB == null)
            {
                ClearPrediction(match);
                return;
            }

            var prediction = _services.Tournament.PredictMatch(teamA, teamB);
            if (prediction.Winner == null)
            {
                ClearPrediction(match);
                return;
            }

            match.ProbabilityA = prediction.ProbabilityA;
            match.ProbabilityB = prediction.ProbabilityB;
            match.HasPrediction = true;
            match.TeamAIsWinner = prediction.Winner.Name == teamA.Name;
            match.WinnerName = prediction.Winner.Name;
        }

        private static void ClearPrediction(TournamentMatchDTO match)
        {
            match.ProbabilityA = 0;
            match.ProbabilityB = 0;
            match.HasPrediction = false;
            match.TeamAIsWinner = false;
            match.WinnerName = string.Empty;
        }

        private static List<string> GetPairOptions(TournamentMatchDTO match)
        {
            var options = new List<string>();

            if (!string.IsNullOrEmpty(match.TeamAName))
                options.Add(match.TeamAName);

            if (!string.IsNullOrEmpty(match.TeamBName) &&
                !options.Contains(match.TeamBName))
                options.Add(match.TeamBName);

            return options;
        }

        private static string? ChooseTeam(
            string? currentSelected,
            string? winnerName,
            List<string> options)
        {
            if (!string.IsNullOrEmpty(currentSelected) && options.Contains(currentSelected))
                return currentSelected;

            if (!string.IsNullOrEmpty(winnerName) && options.Contains(winnerName))
                return winnerName;

            return options.Count > 0 ? options[0] : null;
        }
    }
}
