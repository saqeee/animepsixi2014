using System.ComponentModel;
using EsportsCore.Services;
using Shared.DTO;

namespace EsportsViewModels
{
    /// <summary>Управляет сравнением двух команд</summary>
    public sealed class ComparisonViewModel : ViewModel
    {
        private readonly IAppServices _services;
        private readonly EventHandler<TeamDataChangedEventArgs> _dataChangedHandler;
        private bool _isUpdating;
        private bool _subscribed;
        private TeamDTO? _selectedTeamA;
        private TeamDTO? _selectedTeamB;
        private string? _selectedMap;
        private string? _teamALogoPath;
        private string? _teamBLogoPath;
        private ComparisonDTO _result;
        private string _statusMessage = string.Empty;

        /// <summary>Список команд для сравнения</summary>
        public BindingList<TeamDTO> Teams { get; } = new();

        /// <summary>Первая выбранная команда</summary>
        public TeamDTO? SelectedTeamA
        {
            get => _selectedTeamA;
            set
            {
                if (SetField(ref _selectedTeamA, value) && !_isUpdating)
                {
                    UpdateLogo(ref _teamALogoPath, value, nameof(TeamALogoPath));
                }
            }
        }

        /// <summary>Вторая выбранная команда</summary>
        public TeamDTO? SelectedTeamB
        {
            get => _selectedTeamB;
            set
            {
                if (SetField(ref _selectedTeamB, value) && !_isUpdating)
                {
                    UpdateLogo(ref _teamBLogoPath, value, nameof(TeamBLogoPath));
                }
            }
        }

        /// <summary>Список доступных карт</summary>
        public BindingList<string> Maps { get; } = new();

        /// <summary>Выбранная карта</summary>
        public string? SelectedMap
        {
            get => _selectedMap;
            set => SetField(ref _selectedMap, value);
        }

        /// <summary>Путь к логотипу первой команды</summary>
        public string? TeamALogoPath
        {
            get => _teamALogoPath;
            set => SetField(ref _teamALogoPath, value);
        }

        /// <summary>Путь к логотипу второй команды</summary>
        public string? TeamBLogoPath
        {
            get => _teamBLogoPath;
            set => SetField(ref _teamBLogoPath, value);
        }

        /// <summary>Текущий результат сравнения</summary>
        public ComparisonDTO Result
        {
            get => _result;
            set => SetField(ref _result, value ?? new ComparisonDTO());
        }

        /// <summary>Текст состояния сравнения</summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value ?? string.Empty);
        }

        /// <summary>Запускает сравнение выбранных команд</summary>
        public RelayCommand CalculateCommand { get; }

        /// <summary>Создает модель сравнения команд</summary>
        public ComparisonViewModel(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _result = new ComparisonDTO();
            CalculateCommand = new RelayCommand(Calculate);
            _dataChangedHandler = (_, e) => HandleDataChanged(e.ChangeType);
        }

        /// <summary>Загружает команды и карты</summary>
        public override void Initialize()
        {
            try
            {
                if (!_subscribed)
                {
                    _services.TeamEditor.DataChanged += _dataChangedHandler;
                    _subscribed = true;
                }

                ReloadTeams(null, null);
                ReloadMaps(null);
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

            base.Dispose();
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
                        string? nameA = SelectedTeamA?.Name;
                        string? nameB = SelectedTeamB?.Name;
                        string? map = SelectedMap;
                        ReloadTeams(nameA, nameB);
                        ReloadMaps(map);
                        break;

                    case TeamDataChangeType.MapStatSaved:
                    case TeamDataChangeType.MapStatDeleted:
                        Result = new ComparisonDTO
                        {
                            Success = false,
                            Message = "Статистика изменилась. Выполните сравнение повторно."
                        };
                        break;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void ReloadTeams(string? nameA, string? nameB)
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

                SelectedTeamA = FindTeam(teams, nameA) ?? (teams.Count > 0 ? teams[0] : null);
                SelectedTeamB = FindTeam(teams, nameB) ??
                    (teams.Count > 1 ? teams[1] : null);
            }
            finally
            {
                _isUpdating = false;
            }

            UpdateLogo(ref _teamALogoPath, SelectedTeamA, nameof(TeamALogoPath));
            UpdateLogo(ref _teamBLogoPath, SelectedTeamB, nameof(TeamBLogoPath));
        }

        private void ReloadMaps(string? selectedMap)
        {
            var maps = _services.TeamQuery.GetMaps();
            _isUpdating = true;
            try
            {
                Maps.Clear();
                foreach (var map in maps)
                    Maps.Add(map);

                SelectedMap = !string.IsNullOrEmpty(selectedMap) && maps.Contains(selectedMap)
                    ? selectedMap
                    : maps.Count > 0 ? maps[0] : null;
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private static TeamDTO? FindTeam(List<TeamDTO> teams, string? name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            return teams.FirstOrDefault(team => team.Name == name);
        }

        private void UpdateLogo(ref string? logoPath, TeamDTO? team, string propertyName)
        {
            string? path = null;
            if (team != null)
            {
                try
                {
                    var domainTeam = _services.TeamQuery.GetTeam(team.Name);
                    path = domainTeam?.Logo;
                }
                catch (Exception ex)
                {
                    StatusMessage = ex.Message;
                }
            }

            SetField(ref logoPath, path, propertyName);
        }

        private void Calculate()
        {
            StatusMessage = string.Empty;

            if (SelectedTeamA == null || SelectedTeamB == null || string.IsNullOrEmpty(SelectedMap))
            {
                StatusMessage = "Выберите обе команды и карту.";
                return;
            }

            if (SelectedTeamA.Name == SelectedTeamB.Name)
            {
                StatusMessage = "Выберите две разные команды.";
                return;
            }

            try
            {
                var result = _services.Comparison.Compare(
                    SelectedTeamA.Name,
                    SelectedTeamB.Name,
                    SelectedMap);

                var dto = PresentationMapper.ToDto(result);
                dto.TeamAName = string.IsNullOrEmpty(dto.TeamAName) ? SelectedTeamA.Name : dto.TeamAName;
                dto.TeamBName = string.IsNullOrEmpty(dto.TeamBName) ? SelectedTeamB.Name : dto.TeamBName;
                Result = dto;
                StatusMessage = string.Empty;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }
    }
}
