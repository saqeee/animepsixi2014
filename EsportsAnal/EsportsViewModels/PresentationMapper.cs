using EsportsCore.Models;
using EsportsCore.Services;
using Shared.DTO;

namespace EsportsViewModels
{
    /// <summary>Преобразует доменные данные в данные представления</summary>
    public static class PresentationMapper
    {
        /// <summary>Создает данные команды для представления</summary>
        public static TeamDTO ToDto(Team team)
        {
            ArgumentNullException.ThrowIfNull(team);
            return new TeamDTO(team.Name, team.Logo);
        }

        /// <summary>Создает данные статистики для представления</summary>
        public static MapStatDTO ToDto(MapStat stat)
        {
            ArgumentNullException.ThrowIfNull(stat);
            return new MapStatDTO
            {
                MapName = stat.MapName,
                WinRate = stat.WinRate,
                MatchesPlayed = stat.MatchesPlayed,
                RoundsWon = stat.RoundsWon,
                RoundsLost = stat.RoundsLost
            };
        }

        /// <summary>Создает статистику карты для сохранения</summary>
        public static MapStat ToModel(MapStatDTO dto)
        {
            ArgumentNullException.ThrowIfNull(dto);
            return new MapStat
            {
                MapName = dto.MapName,
                WinRate = dto.WinRate,
                MatchesPlayed = dto.MatchesPlayed,
                RoundsWon = dto.RoundsWon,
                RoundsLost = dto.RoundsLost
            };
        }

        /// <summary>Создает результат сравнения для представления</summary>
        public static ComparisonDTO ToDto(CompareResult result)
        {
            ArgumentNullException.ThrowIfNull(result);
            return new ComparisonDTO
            {
                Success = result.Success,
                Message = result.Message,
                TeamAName = result.TeamA?.Name ?? string.Empty,
                TeamBName = result.TeamB?.Name ?? string.Empty,
                WinnerName = result.WinnerName,
                WinRateDiff = result.WinRateDiff,
                StatA = result.StatA == null ? null : ToDto(result.StatA),
                StatB = result.StatB == null ? null : ToDto(result.StatB)
            };
        }

        /// <summary>Создает данные матча для представления</summary>
        public static TournamentMatchDTO ToDto(TourMatch match)
        {
            ArgumentNullException.ThrowIfNull(match);
            bool predicted = match.Winner != null &&
                !string.IsNullOrEmpty(match.TeamA?.Name) &&
                !string.IsNullOrEmpty(match.TeamB?.Name) &&
                match.TeamA.Name != match.TeamB.Name;
            return new TournamentMatchDTO
            {
                TeamAName = match.TeamA?.Name,
                TeamBName = match.TeamB?.Name,
                ProbabilityA = match.ProbabilityA,
                ProbabilityB = match.ProbabilityB,
                HasPrediction = predicted,
                TeamAIsWinner = predicted && match.Winner?.Name == match.TeamA?.Name,
                WinnerName = match.Winner?.Name
            };
        }
    }
}
