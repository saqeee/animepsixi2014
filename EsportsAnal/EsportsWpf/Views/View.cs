using System.Windows;
using EsportsViewModels;

namespace EsportsWpf.Views
{
    /// <summary>Базовое окно с моделью представления</summary>
    public class View : Window
    {
        /// <summary>Модель представления окна</summary>
        public ViewModel ViewModel { get; }

        /// <summary>Возникает после закрытия окна</summary>
        public event Action<View>? ViewClosed;

        /// <summary>Создает окно и связывает его с моделью</summary>
        protected View(ViewModel viewModel)
        {
            ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            DataContext = ViewModel;
        }

        /// <summary>Сообщает о закрытии окна</summary>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            ViewClosed?.Invoke(this);
        }
    }
}
