namespace EsportsCore.Services
{
    /// <summary>
    /// Интерфейс сравнения двух команд по статистике на выбранной карте
    /// </summary>
    public interface ITeamComparisonService
    {
        /// <summary>
        /// Сравнивает винрейты двух команд на карте и определяет более сильную команду
        /// </summary>
        CompareResult Compare(string teamAName, string teamBName, string mapName);
    }
}
