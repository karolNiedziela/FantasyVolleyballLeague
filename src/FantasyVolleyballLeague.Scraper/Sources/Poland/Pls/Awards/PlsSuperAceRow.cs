using FantasyVolleyballLeague.Scraper.Models;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards
{
    /// <param name="Position">Place in the ranking of the season, counted across its pages.</param>
    internal sealed record PlsSuperAceRow(int Position, AceRecord Ace);
}
