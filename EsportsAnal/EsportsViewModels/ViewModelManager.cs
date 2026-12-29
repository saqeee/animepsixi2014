using EsportsCore.Services;

namespace EsportsViewModels
{
    /// <summary>Создает модели окон и управляет их событиями</summary>
    public sealed class ViewModelManager : IDisposable
    {
        private readonly IAppServices _services;
        private readonly IConfirmationService _confirmation;
        private readonly List<ViewModel> _viewModels = new();
        private TournamentViewModel? _mainViewModel;

        /// <summary>Возникает после готовности модели</summary>
        public event Action<ViewModel>? ViewModelReady;

        /// <summary>Возникает при запросе закрытия окна</summary>
        public event Action<ViewModel>? ViewModelCloseRequested;

        /// <summary>Создает менеджер моделей представления</summary>
        public ViewModelManager(IAppServices services, IConfirmationService confirmation)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _confirmation = confirmation ?? throw new ArgumentNullException(nameof(confirmation));
        }

        /// <summary>Запускает главную модель турнирной сетки</summary>
        public void Start()
        {
            if (_mainViewModel != null)
                return;

            _mainViewModel = new TournamentViewModel(_services);
            _mainViewModel.ComparisonRequested += OpenComparison;
            _mainViewModel.TeamsRequested += OpenTeams;
            Register(_mainViewModel);
        }

        /// <summary>Освобождает модель после закрытия окна</summary>
        public void NotifyViewClosed(ViewModel viewModel)
        {
            if (!_viewModels.Remove(viewModel))
                return;

            viewModel.Ready -= OnViewModelReady;
            viewModel.CloseRequested -= OnViewModelCloseRequested;

            if (ReferenceEquals(viewModel, _mainViewModel))
            {
                _mainViewModel.ComparisonRequested -= OpenComparison;
                _mainViewModel.TeamsRequested -= OpenTeams;
                _mainViewModel = null;
            }

            viewModel.Dispose();
        }

        /// <summary>Освобождает все модели и подписки</summary>
        public void Dispose()
        {
            foreach (var viewModel in _viewModels.ToList())
            {
                viewModel.Ready -= OnViewModelReady;
                viewModel.CloseRequested -= OnViewModelCloseRequested;
                viewModel.Dispose();
            }

            _viewModels.Clear();
            if (_mainViewModel != null)
            {
                _mainViewModel.ComparisonRequested -= OpenComparison;
                _mainViewModel.TeamsRequested -= OpenTeams;
                _mainViewModel = null;
            }

            ViewModelReady = null;
            ViewModelCloseRequested = null;
        }

        private void OpenComparison()
        {
            Register(new ComparisonViewModel(_services));
        }

        private void OpenTeams()
        {
            Register(new TeamsViewModel(_services, _confirmation));
        }

        private void Register(ViewModel viewModel)
        {
            _viewModels.Add(viewModel);
            viewModel.Ready += OnViewModelReady;
            viewModel.CloseRequested += OnViewModelCloseRequested;
            viewModel.Initialize();
        }

        private void OnViewModelReady(ViewModel viewModel)
        {
            ViewModelReady?.Invoke(viewModel);
        }

        private void OnViewModelCloseRequested(ViewModel viewModel)
        {
            ViewModelCloseRequested?.Invoke(viewModel);
        }
    }
}
