
using System;
using DataAccessLayer;
using EsportsCore;
using EsportsCore.Services;
using EsportsPresenter.Presenters;
using Ninject;
using Shared;

namespace EsportsBT
{
    /// <summary>
    /// Собирает зависимости приложения и организует его запуск
    /// </summary>
    public static class AplliBT
    {
        /// <summary>
        /// Создает сервисы, все Presenter и запускает главное представление
        /// </summary>
        /// <typeparam name="TMainView">Тип главного представления</typeparam>
        /// <typeparam name="TComparisonView">Тип представления сравнения команд</typeparam>
        /// <typeparam name="TTeamsView">Тип представления управления командами</typeparam>
        /// <param name="createMainView">Создание главного представления</param>
        /// <param name="createComparisonView">Создание окна сравнения команд</param>
        /// <param name="showComparisonView">Открытие окна сравнения команд</param>
        /// <param name="createTeamsView">Создание окна управления командами</param>
        /// <param name="showTeamsView">Открытие окна управления командами</param>
        /// <param name="runApplication">Запуск главного представления</param>
        public static void Run<TMainView, TComparisonView, TTeamsView>(
            Func<TMainView> createMainView,
            Func<TComparisonView> createComparisonView,
            Action<TComparisonView> showComparisonView,
            Func<TTeamsView> createTeamsView,
            Action<TTeamsView> showTeamsView,
            Action<TMainView> runApplication)
            where TMainView : ITournamentView, IDisposable
            where TComparisonView : IForm1View, IDisposable
            where TTeamsView : ITeamsView, IDisposable
        {
            var configModule = new SimpleConfigModule(
                DataAccessFactory.CreateUnitOfWork);

            using IKernel ninjectKernel = new StandardKernel(configModule);

            ninjectKernel.Get<DatabaseSeeder>().SeedIfEmpty();

            IAppServices services = ninjectKernel.Get<IAppServices>();

            using TMainView view = createMainView();

            var navigation = new TournamentNavigation<TComparisonView, TTeamsView>(
                services,
                createComparisonView,
                showComparisonView,
                createTeamsView,
                showTeamsView);

            using var presenter = new TournamentPresenter(
                view,
                services,
                navigation);

            runApplication(view);
        }

        /// <summary>
        /// Реализует навигацию и создает Presenter дочерних окон
        /// </summary>
        private sealed class TournamentNavigation<TComparisonView, TTeamsView>
            : ITournamentNavigation
            where TComparisonView : IForm1View, IDisposable
            where TTeamsView : ITeamsView, IDisposable
        {
            private readonly IAppServices _services;
            private readonly Func<TComparisonView> _createComparisonView;
            private readonly Action<TComparisonView> _showComparisonView;
            private readonly Func<TTeamsView> _createTeamsView;
            private readonly Action<TTeamsView> _showTeamsView;

            /// <summary>
            /// Создает навигацию с фабриками дочерних представлений
            /// </summary>
            public TournamentNavigation(
                IAppServices services,
                Func<TComparisonView> createComparisonView,
                Action<TComparisonView> showComparisonView,
                Func<TTeamsView> createTeamsView,
                Action<TTeamsView> showTeamsView)
            {
                _services = services;
                _createComparisonView = createComparisonView;
                _showComparisonView = showComparisonView;
                _createTeamsView = createTeamsView;
                _showTeamsView = showTeamsView;
            }

            /// <summary>
            /// Открывает окно сравнения команд
            /// </summary>
            public void OpenExtraStatistics()
            {
                using TComparisonView view = _createComparisonView();
                using var presenter = new Form1Presenter(view, _services);

                _showComparisonView(view);
            }

            /// <summary>
            /// Открывает окно управления командами
            /// </summary>
            public void OpenTeamsManagement()
            {
                using TTeamsView view = _createTeamsView();
                using var presenter = new TeamsPresenter(view, _services);

                _showTeamsView(view);
            }
        }
    }
}
