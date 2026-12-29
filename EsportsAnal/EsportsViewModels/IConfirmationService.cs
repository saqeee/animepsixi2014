namespace EsportsViewModels
{
    /// <summary>Сервис подтверждения действий пользователем</summary>
    public interface IConfirmationService
    {
        /// <summary>Показывает вопрос и возвращает согласие</summary>
        bool Confirm(string message, string title);
    }
}
