using EsportsCore.Models;
using System;

namespace EsportsCore.Services
{
    /// <summary>Изменение команд и их статистики по картам</summary>
    public interface ITeamEditorService
    {
        /// <summary>
        /// Возникает после успешного изменения данных команды или статистики
        /// </summary>
        event EventHandler<TeamDataChangedEventArgs>? DataChanged;

        /// <summary>Добавляет команду</summary>
        /// <param name="name">Название команды</param>
        /// <param name="logo">Путь к логотипу</param>
        /// <param name="error">Текст ошибки, если добавить не удалось</param>

        bool AddTeam(string name, string logo, out string error);

        /// <summary>Меняет название и логотип команды</summary>
        /// <param name="oldName">Текущее название</param>
        /// <param name="newName">Новое название</param>
        /// <param name="logo">Новый путь к логотипу</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось</param>
        bool UpdateTeam(string oldName, string newName, string logo, out string error);

        /// <summary>Удаляет команду и всю ее статистику</summary>
        /// <param name="name">Название команды</param>
        /// <param name="error">Текст ошибки, если удалить не удалось</param>
        bool DeleteTeam(string name, out string error);

        /// <summary>Добавляет статистику команды по карте или заменяет старую</summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="stat">Статистика по карте</param>
        /// <param name="error">Текст ошибки, если сохранить не удалось</param>
        bool SaveMapStat(string teamName, MapStat stat, out string error);

        /// <summary>Удаляет статистику команды по карте</summary>
        /// <param name="teamName">Название команды</param>
        /// <param name="mapName">Название карты</param>
        /// <param name="error">Текст ошибки, если удалить не удалось</param>
        bool DeleteMapStat(string teamName, string mapName, out string error);
    }
}
