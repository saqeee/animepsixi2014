using System.Windows;
using EsportsViewModels;

namespace EsportsWpf.Services
{
    /// <summary>Подтверждение действий через окно вопроса</summary>
    public sealed class WpfConfirmationService : IConfirmationService
    {
        /// <summary>Показывает вопрос с выбором Да или Нет</summary>
        public bool Confirm(string message, string title)
        {
            return MessageBox.Show(
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
