namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards
{
    internal sealed record PlsSuperAcePage(IReadOnlyList<PlsSuperAceRow> Rows, int PageCount);
}
