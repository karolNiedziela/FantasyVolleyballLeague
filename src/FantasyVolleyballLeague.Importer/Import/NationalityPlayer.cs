namespace FantasyVolleyballLeague.Importer.Import
{
    internal sealed record NationalityPlayer(Guid Id, int GenderId, int? ExternalId, string FullName, int? NationalityId);
}
