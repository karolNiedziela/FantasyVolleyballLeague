namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed record OfficialsResponse
    {
        public string? FirstReferee { get; init; }

        public string? SecondReferee { get; init; }

        public string? Commissioner { get; init; }
    }
}
