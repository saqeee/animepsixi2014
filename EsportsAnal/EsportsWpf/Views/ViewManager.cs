using System.Windows;
using EsportsCore.Services;
using EsportsViewModels;

namespace EsportsWpf.Views
{
    /// <summary>Создает окна для готовых моделей</summary>
    public sealed class ViewManager : IDisposable
    {
        private readonly Dictionary<ViewModel, View> _views = new();
        private readonly ViewModelManager _viewModelManager;
        private bool _disposed;

        /// <summary>Создает менеджер окон и подписывается на модели</summary>
        public ViewManager(IAppServices services, IConfirmationService confirmation)
        {
            _viewModelManager = new ViewModelManager(services, confirmation);
            _viewModelManager.ViewModelReady += ShowView;
            _viewModelManager.ViewModelCloseRequested += CloseView;
        }

        /// <summary>Запускает создание главной модели</summary>
        public void Start()
        {
            _viewModelManager.Start();
        }

        /// <summary>Отписывается от событий и освобождает модели</summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _viewModelManager.ViewModelReady -= ShowView;
            _viewModelManager.ViewModelCloseRequested -= CloseView;
            _viewModelManager.Dispose();

            foreach (var view in _views.Values.ToList())
            {
                view.ViewClosed -= OnViewClosed;
            }

            _views.Clear();
        }

        /// <summary>Открывает окно для готовой модели</summary>
        public void ShowView(ViewModel viewModel)
        {
            if (_disposed || _views.ContainsKey(viewModel))
                return;

            var view = CreateView(viewModel);
            _views.Add(viewModel, view);
            view.ViewClosed += OnViewClosed;

            if (viewModel is TournamentViewModel)
            {
                Application.Current.MainWindow = view;
            }
            else if (Application.Current.MainWindow != null)
            {
                view.Owner = Application.Current.MainWindow;
            }

            view.Show();
        }

        private static View CreateView(ViewModel viewModel)
        {
            if (viewModel is TournamentViewModel tournamentViewModel)
            {
                var window = new TournamentWindow(tournamentViewModel);
                window.OpenComparisonButton.ActionCommand = tournamentViewModel.OpenComparisonCommand;
                window.OpenTeamsButton.ActionCommand = tournamentViewModel.OpenTeamsCommand;
                return window;
            }

            if (viewModel is ComparisonViewModel comparisonViewModel)
            {
                var window = new ComparisonWindow(comparisonViewModel);
                window.CalculateButton.ActionCommand = comparisonViewModel.CalculateCommand;
                return window;
            }

            if (viewModel is TeamsViewModel teamsViewModel)
            {
                var window = new TeamsWindow(teamsViewModel);
                window.AddTeamButton.ActionCommand = teamsViewModel.AddTeamCommand;
                window.UpdateTeamButton.ActionCommand = teamsViewModel.UpdateTeamCommand;
                window.DeleteTeamButton.ActionCommand = teamsViewModel.DeleteTeamCommand;
                window.ClearSelectionButton.ActionCommand = teamsViewModel.ClearSelectionCommand;
                window.SaveMapStatButton.ActionCommand = teamsViewModel.SaveMapStatCommand;
                window.DeleteMapStatButton.ActionCommand = teamsViewModel.DeleteMapStatCommand;
                window.CloseButton.ActionCommand = teamsViewModel.CloseCommand;
                return window;
            }

            throw new InvalidOperationException("Для этой модели окно не создано.");
        }

        private void CloseView(ViewModel viewModel)
        {
            if (_views.TryGetValue(viewModel, out var view))
                view.Close();
        }

        private void OnViewClosed(View view)
        {
            view.ViewClosed -= OnViewClosed;
            if (!_views.Remove(view.ViewModel))
                return;

            _viewModelManager.NotifyViewClosed(view.ViewModel);

            if (view.ViewModel is TournamentViewModel)
            {
                foreach (var childView in _views.Values.ToList())
                    childView.Close();

                Application.Current.Shutdown();
            }
        }
    }
}
