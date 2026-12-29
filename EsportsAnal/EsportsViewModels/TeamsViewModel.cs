using System.ComponentModel;
using System.Globalization;
using EsportsCore.Services;
using Shared.DTO;

namespace EsportsViewModels
{
    /// <summary>Управляет командами и их статистикой</summary>
    public sealed class TeamsViewModel : ViewModel
    {
        private readonly IAppServices _services;
        private readonly IConfirmationService _confirmation;
        private readonly EventHandler<TeamDataChangedEventArgs> _dataChangedHandler;
        private bool _isUpdating;
        private bool _subscribed;
        private TeamDTO? _selectedTeam;
        private string _teamName = string.Empty;
        private string _teamLogo = string.Empty;
        private MapStatDTO? _selectedStat;
        private string? _selectedMap;
        private string _winRateText = "0";
        private string _matchesText = "0";
        private string _roundsWonText = "0";
        private string _roundsLostText = "0";
        private string _statusMessage = string.Empty;
        private bool _isError;

        /// <summary>Список команд</summary>
        public BindingList<TeamDTO> Teams { get; } = new();

        /// <summary>Выбранная команда</summary>
        public TeamDTO? SelectedTeam
        {
            get => _selectedTeam;
            set
            {
                if (SetField(ref _selectedTeam, value) && !_isUpdating)
                    LoadSelectedTeam();
            }
        }

        /// <summary>Название команды для ввода</summary>
        public string TeamName
        {
            get => _teamName;
            set => SetField(ref _teamName, value ?? string.Empty);
        }

        /// <summary>Путь к логотипу команды</summary>
        public string TeamLogo
        {
            get => _teamLogo;
            set => SetField(ref _teamLogo, value ?? string.Empty);
        }

        /// <summary>Статистика выбранной команды</summary>
        public BindingList<MapStatDTO> SelectedTeamStats { get; } = new();

        /// <summary>Список доступных карт</summary>
        public BindingList<string> AvailableMaps { get; } = new();

        /// <summary>Выбранная карта</summary>
        public string? SelectedMap
        {
            get => _selectedMap;
            set => SetField(ref _selectedMap, value);
        }

        /// <summary>Выбранная строка статистики</summary>
        public MapStatDTO? SelectedStat
        {
            get => _selectedStat;
            set
            {
                if (SetField(ref _selectedStat, value) && !_isUpdating)
                    FillFieldsFromStat(value);
            }
        }

        /// <summary>Текст процента побед</summary>
        public string WinRateText
        {
            get => _winRateText;
            set => SetField(ref _winRateText, value ?? string.Empty);
        }

        /// <summary>Текст количества матчей</summary>
        public string MatchesText
        {
            get => _matchesText;
            set => SetField(ref _matchesText, value ?? string.Empty);
        }

        /// <summary>Текст количества выигранных раундов</summary>
        public string RoundsWonText
        {
            get => _roundsWonText;
            set => SetField(ref _roundsWonText, value ?? string.Empty);
        }

        /// <summary>Текст количества проигранных раундов</summary>
        public string RoundsLostText
        {
            get => _roundsLostText;
            set => SetField(ref _roundsLostText, value ?? string.Empty);
        }

        /// <summary>Текст состояния управления командами</summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value ?? string.Empty);
        }

        /// <summary>Показывает признак ошибки</summary>
        public bool IsError
        {
            get => _isError;
            set => SetField(ref _isError, value);
        }

        /// <summary>Добавляет команду</summary>
        public RelayCommand AddTeamCommand { get; }

        /// <summary>Сохраняет изменения команды</summary>
        public RelayCommand UpdateTeamCommand { get; }

        /// <summary>Удаляет команду</summary>
        public RelayCommand DeleteTeamCommand { get; }

        /// <summary>Очищает выбор команды</summary>
        public RelayCommand ClearSelectionCommand { get; }

        /// <summary>Сохраняет статистику карты</summary>
        public RelayCommand SaveMapStatCommand { get; }

        /// <summary>Удаляет статистику карты</summary>
        public RelayCommand DeleteMapStatCommand { get; }

        /// <summary>Закрывает окно</summary>
        public RelayCommand CloseCommand { get; }

        /// <summary>Создает модель управления командами</summary>
        public TeamsViewModel(IAppServices services, IConfirmationService confirmation)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _confirmation = confirmation ?? throw new ArgumentNullException(nameof(confirmation));
            _dataChangedHandler = (_, e) => HandleDataChanged(e);

            AddTeamCommand = new RelayCommand(AddTeam);
            UpdateTeamCommand = new RelayCommand(UpdateTeam);
            DeleteTeamCommand = new RelayCommand(DeleteTeam);
            ClearSelectionCommand = new RelayCommand(ClearSelection);
            SaveMapStatCommand = new RelayCommand(SaveMapStat);
            DeleteMapStatCommand = new RelayCommand(DeleteMapStat);
            CloseCommand = new RelayCommand(RequestClose);
        }

        /// <summary>Загружает карты и команды</summary>
        public override void Initialize()
        {
            if (!_subscribed)
            {
                _services.TeamEditor.DataChanged += _dataChangedHandler;
                _subscribed = true;
            }

            try
            {
                var maps = _services.TeamQuery.GetMaps();
                _isUpdating = true;
                try
                {
                    AvailableMaps.Clear();
                    foreach (var map in maps)
                        AvailableMaps.Add(map);

                    SelectedMap = maps.Count > 0 ? maps[0] : null;
                }
                finally
                {
                    _isUpdating = false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                IsError = true;
            }

            try
            {
                ReloadTeams(null);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                IsError = true;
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

            base.Dispose();
        }

        private void HandleDataChanged(TeamDataChangedEventArgs e)
        {
            try
            {
                switch (e.ChangeType)
                {
                    case TeamDataChangeType.TeamAdded:
                    case TeamDataChangeType.TeamUpdated:
                        ReloadTeams(e.TeamName);
                        break;

                    case TeamDataChangeType.TeamDeleted:
                        ReloadTeams(null);
                        break;

                    case TeamDataChangeType.MapStatSaved:
                    case TeamDataChangeType.MapStatDeleted:
                        LoadSelectedTeam();
                        break;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                IsError = true;
            }
        }

        private void ReloadTeams(string? selectedTeamName)
        {
            var teams = _services.TeamQuery.GetAllTeams()
                .Select(PresentationMapper.ToDto)
                .ToList();

            _isUpdating = true;
            try
            {
                Teams.Clear();
                foreach (var team in teams)
                    Teams.Add(team);

                SelectedTeam = string.IsNullOrEmpty(selectedTeamName)
                    ? null
                    : teams.FirstOrDefault(team => team.Name == selectedTeamName);
            }
            finally
            {
                _isUpdating = false;
            }

            LoadSelectedTeam();
        }

        private void LoadSelectedTeam()
        {
            string? previousMap = SelectedMap;
            _isUpdating = true;
            try
            {
                SelectedTeamStats.Clear();
                SelectedStat = null;
                SelectedMap = !string.IsNullOrEmpty(previousMap) && AvailableMaps.Contains(previousMap)
                    ? previousMap
                    : AvailableMaps.Count > 0 ? AvailableMaps[0] : null;
                WinRateText = "0";
                MatchesText = "0";
                RoundsWonText = "0";
                RoundsLostText = "0";

                if (SelectedTeam == null)
                {
                    TeamName = string.Empty;
                    TeamLogo = string.Empty;
                    return;
                }

                var team = _services.TeamQuery.GetTeam(SelectedTeam.Name);
                if (team == null)
                {
                    TeamName = string.Empty;
                    TeamLogo = string.Empty;
                    return;
                }

                TeamName = team.Name;
                TeamLogo = team.Logo;

                var stats = team.MapStats.Values
                    .OrderBy(stat => stat.MapName)
                    .Select(PresentationMapper.ToDto)
                    .ToList();

                foreach (var stat in stats)
                    SelectedTeamStats.Add(stat);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                IsError = true;
            }
            finally
            {
                _isUpdating = false;
                OnPropertyChanged(nameof(SelectedStat));
            }
        }

        private void FillFieldsFromStat(MapStatDTO? stat)
        {
            if (stat == null)
                return;

            SelectedMap = stat.MapName;
            WinRateText = stat.WinRate.ToString(CultureInfo.CurrentCulture);
            MatchesText = stat.MatchesPlayed.ToString(CultureInfo.CurrentCulture);
            RoundsWonText = stat.RoundsWon.ToString(CultureInfo.CurrentCulture);
            RoundsLostText = stat.RoundsLost.ToString(CultureInfo.CurrentCulture);
        }

        private void AddTeam()
        {
            try
            {
                if (_services.TeamEditor.AddTeam(TeamName, TeamLogo, out string error))
                {
                    IsError = false;
                    StatusMessage = $"Команда {TeamName} добавлена. Теперь можно внести статистику по картам.";
                }
                else
                {
                    IsError = true;
                    StatusMessage = error;
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
            }
        }

        private void UpdateTeam()
        {
            try
            {
                if (SelectedTeam == null)
                {
                    IsError = true;
                    StatusMessage = "Сначала выберите команду в списке.";
                    return;
                }

                if (_services.TeamEditor.UpdateTeam(
                    SelectedTeam.Name,
                    TeamName,
                    TeamLogo,
                    out string error))
                {
                    IsError = false;
                    StatusMessage = "Изменения сохранены";
                }
                else
                {
                    IsError = true;
                    StatusMessage = error;
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
            }
        }

        private void DeleteTeam()
        {
            try
            {
                if (SelectedTeam == null)
                {
                    IsError = true;
                    StatusMessage = "Сначала выберите команду в списке.";
                    return;
                }

                string teamName = SelectedTeam.Name;
                bool confirmed = _confirmation.Confirm(
                    $"Удалить команду {teamName} вместе со всей статистикой?",
                    "Подтверждение");

                if (!confirmed)
                    return;

                if (_services.TeamEditor.DeleteTeam(teamName, out string error))
                {
                    IsError = false;
                    StatusMessage = $"Команда {teamName} удалена.";
                }
                else
                {
                    IsError = true;
                    StatusMessage = error;
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
            }
        }

        private void ClearSelection()
        {
            _isUpdating = true;
            try
            {
                SelectedTeam = null;
                SelectedStat = null;
                SelectedTeamStats.Clear();
                TeamName = string.Empty;
                TeamLogo = string.Empty;
                SelectedMap = null;
                WinRateText = "0";
                MatchesText = "0";
                RoundsWonText = "0";
                RoundsLostText = "0";
                IsError = false;
                StatusMessage = string.Empty;
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void SaveMapStat()
        {
            try
            {
                if (SelectedTeam == null)
                {
                    IsError = true;
                    StatusMessage = "Сначала выберите команду в списке.";
                    return;
                }

                if (string.IsNullOrEmpty(SelectedMap))
                {
                    IsError = true;
                    StatusMessage = "Выберите карту.";
                    return;
                }

                if (!double.TryParse(
                    WinRateText,
                    NumberStyles.Float,
                    CultureInfo.CurrentCulture,
                    out double winRate) ||
                    double.IsNaN(winRate) ||
                    double.IsInfinity(winRate) ||
                    winRate < 0 || winRate > 100)
                {
                    IsError = true;
                    StatusMessage = "Процент побед должен быть числом от 0 до 100.";
                    return;
                }

                if (!int.TryParse(
                    MatchesText,
                    NumberStyles.Integer,
                    CultureInfo.CurrentCulture,
                    out int matches) || matches < 0)
                {
                    IsError = true;
                    StatusMessage = "Количество матчей должно быть неотрицательным целым числом.";
                    return;
                }

                if (!int.TryParse(
                    RoundsWonText,
                    NumberStyles.Integer,
                    CultureInfo.CurrentCulture,
                    out int roundsWon) || roundsWon < 0)
                {
                    IsError = true;
                    StatusMessage = "Количество выигранных раундов должно быть неотрицательным целым числом.";
                    return;
                }

                if (!int.TryParse(
                    RoundsLostText,
                    NumberStyles.Integer,
                    CultureInfo.CurrentCulture,
                    out int roundsLost) || roundsLost < 0)
                {
                    IsError = true;
                    StatusMessage = "Количество проигранных раундов должно быть неотрицательным целым числом.";
                    return;
                }

                var stat = PresentationMapper.ToModel(new MapStatDTO
                {
                    MapName = SelectedMap,
                    WinRate = winRate,
                    MatchesPlayed = matches,
                    RoundsWon = roundsWon,
                    RoundsLost = roundsLost
                });

                string map = SelectedMap;
                if (_services.TeamEditor.SaveMapStat(SelectedTeam.Name, stat, out string error))
                {
                    IsError = false;
                    StatusMessage = $"Статистика по карте {map} сохранена.";
                }
                else
                {
                    IsError = true;
                    StatusMessage = error;
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
            }
        }

        private void DeleteMapStat()
        {
            try
            {
                if (SelectedTeam == null)
                {
                    IsError = true;
                    StatusMessage = "Сначала выберите команду в списке.";
                    return;
                }

                if (string.IsNullOrEmpty(SelectedMap))
                {
                    IsError = true;
                    StatusMessage = "Выберите карту.";
                    return;
                }

                string map = SelectedMap;
                if (_services.TeamEditor.DeleteMapStat(SelectedTeam.Name, map, out string error))
                {
                    IsError = false;
                    StatusMessage = $"Статистика по карте {map} удалена.";
                }
                else
                {
                    IsError = true;
                    StatusMessage = error;
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
            }
        }
    }
}
