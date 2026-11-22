namespace EsportsCore.Services
{
    /// <summary>
    /// Контракт расчета прогнозов матчей и турнирной сетки
    /// </summary>
    public interface ITournamentService
    {
        /// <summary>
        /// Прогнозирует матч двух команд по их среднему винрейту
        /// </summary>
        TourMatch PredictMatch(EsportsCore.Models.Team? a, EsportsCore.Models.Team? b);
        /// <summary>
        /// Строит прогноз всей турнирной сетки
        /// </summary>
        TourBracketRes CalculateBracket(List<EsportsCore.Models.Team> teams8);
    }
}
