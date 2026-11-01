namespace EsportsCore.Services
{
    /// <summary>
    /// Контракт расчёта прогнозов матчей и турнирной сетки.
    /// </summary>
    public interface ITournamentService
    {
        TourMatch PredictMatch(EsportsCore.Models.Team? a, EsportsCore.Models.Team? b);
        TourBracketRes CalculateBracket(List<EsportsCore.Models.Team> teams8);
    }
}
