namespace EsportsConsole
{
    /// <summary>Контракт консольного приложения: запуск и работа до выхода из меню</summary>
    public interface IProgram
    {
        /// <summary>Запускает приложение и работает, пока пользователь не выберет выход</summary>
        void Run();
    }
}
