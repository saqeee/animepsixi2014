using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EsportsViewModels
{
    /// <summary>Базовая модель представления</summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>Сообщает об изменении свойства</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Сообщает о готовности модели</summary>
        public event Action<ViewModel>? Ready;

        /// <summary>Сообщает о запросе закрытия</summary>
        public event Action<ViewModel>? CloseRequested;

        /// <summary>Подготавливает данные модели</summary>
        public abstract void Initialize();

        /// <summary>Обновляет поле и уведомляет об изменении</summary>
        protected bool SetField<TValue>(
            ref TValue field,
            TValue value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<TValue>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>Уведомляет об изменении свойства</summary>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>Сообщает о готовности модели</summary>
        protected void NotifyReady()
        {
            Ready?.Invoke(this);
        }

        /// <summary>Запрашивает закрытие окна</summary>
        protected void RequestClose()
        {
            CloseRequested?.Invoke(this);
        }

        /// <summary>Освобождает подписки модели</summary>
        public virtual void Dispose()
        {
        }
    }
}
