using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTO
{
    /// <summary>
    /// Обьект передачи данных, чисто информация о команде
    /// </summary>
    public class TeamDTO
    {
        /// <summary>
        /// имя команды
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Ава команды
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// конструктор для добавления
        /// </summary>
        /// <param name="name">имя</param>
        /// <param name="logo">ава</param>
        public TeamDTO(string name, string logo)
        {
            Name = name;
            Logo = logo;
        }
    }
}
