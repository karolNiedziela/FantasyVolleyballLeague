namespace FantasyVolleyballLeague.Importer.Records
{
    /// <param name="Name">For the reader of the file only; a name that does not match the player is a warning.</param>
    internal sealed record NationalityFile(string Gender, int ExternalId, string? Name, string Nationality);
}
