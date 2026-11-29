namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed record VenueResponse
    {
        public string? Name { get; init; }

        public string? City { get; init; }
    }
}
