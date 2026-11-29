namespace FantasyVolleyballLeague.Importer.Import
{
    internal sealed record NationalityChanges(IReadOnlyList<NationalityChange> Changes, IReadOnlyList<string> Warnings);
}
