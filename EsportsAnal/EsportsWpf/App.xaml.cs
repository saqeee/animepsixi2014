using System.Windows;
using EsportsBT;
using EsportsViewModels;
using EsportsWpf.Services;
using EsportsWpf.Views;

namespace EsportsWpf
{
    /// <summary>Точка входа оконного приложения</summary>
    public partial class App : Application
    {
        private MvvmCompositionRoot? _root;
        private ViewManager? _viewManager;

        /// <summary>Создает зависимости и запускает главное окно</summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                _root = new MvvmCompositionRoot();
                var confirmation = new WpfConfirmationService();
                _viewManager = new ViewManager(_root.Services, confirmation);
                _viewManager.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        /// <summary>Освобождает окна и контейнер зависимостей</summary>
        protected override void OnExit(ExitEventArgs e)
        {
            _viewManager?.Dispose();
            _root?.Dispose();
            _viewManager = null;
            _root = null;
            base.OnExit(e);
        }
    }
}
