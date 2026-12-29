using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared.DTO
{
    /// <summary>Хранит данные команды для отображения</summary>
    public class TeamDTO : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _logo = string.Empty;

        /// <summary>Сообщает об изменении свойств команды</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Название команды</summary>
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        /// <summary>Путь к логотипу команды</summary>
        public string Logo
        {
            get => _logo;
            set => SetField(ref _logo, value);
        }

        /// <summary>Создает данные команды</summary>
        public TeamDTO(string name, string logo)
        {
            Name = name ?? string.Empty;
            Logo = logo ?? string.Empty;
        }

        private void SetField<TValue>(
            ref TValue field,
            TValue value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<TValue>.Default.Equals(field, value))
                return;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
