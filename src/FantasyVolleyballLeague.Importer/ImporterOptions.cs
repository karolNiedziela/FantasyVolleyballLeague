namespace FantasyVolleyballLeague.Importer
{
    internal sealed class ImporterOptions
    {
        public const string SectionName = "Importer";

        public static readonly Dictionary<string, string> SwitchMappings = new(StringComparer.OrdinalIgnoreCase)
        {
            ["--force"] = $"{SectionName}:{nameof(Force)}",
        };

        public List<LeagueImportOptions> Leagues { get; set; } = [];

        /// <summary>
        /// Import matches again even when their files are not newer than the database, e.g. after a new field was added.
        /// </summary>
        public bool Force { get; set; }
    }
}
