using FantasyVolleyballLeague.DataApi.Common.API;
using FantasyVolleyballLeague.DataApi.Common.API.Lookups;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.Features.Matches
{
    internal static class MatchEndpointExtensions
    {
        public static RouteHandlerBuilder WithLeagueFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithParameterDescription(MatchQueryParameters.LeagueId, "Id of the league.");
        }

        public static RouteHandlerBuilder WithSeasonFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithParameterDescription(MatchQueryParameters.SeasonId, "Id of the season.");
        }

        public static RouteHandlerBuilder WithRoundFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithParameterDescription(MatchQueryParameters.RoundId, "Id of the round.");
        }

        public static RouteHandlerBuilder WithRosterFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithParameterDescription(
                MatchQueryParameters.RosterId,
                "Id of a roster: the matches it played at home or away.");
        }

        public static RouteHandlerBuilder WithStatusFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithCodeFilter(
                MatchQueryParameters.Status,
                "Status of the match.",
                MatchStatus.All.Select(status => status.Code));
        }

        public static RouteHandlerBuilder WithGenderFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithCodeFilter(
                MatchQueryParameters.Gender,
                "Gender of the league of the match.",
                LeagueGender.All.Select(gender => gender.Code));
        }

        public static RouteHandlerBuilder WithHasStatisticsFilter(this RouteHandlerBuilder builder)
        {
            return builder.WithParameterDescription(
                MatchQueryParameters.HasStatistics,
                "true: only matches with a lineup or statistics (statisticsLevel other than none); false: only matches without.");
        }
    }
}
