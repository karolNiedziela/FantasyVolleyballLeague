using FantasyVolleyballLeague.Shared.Constants;

namespace FantasyVolleyballLeague.VolleyballData.Domain.Lookups
{
    /// <summary>
    /// An award a player can win. The leagues that give it are in <see cref="LeagueAward"/>.
    /// </summary>
    internal sealed class Award
    {
        /// <summary>
        /// The fastest ace of the match, given only for a serve of at least 100 km/h.
        /// </summary>
        public static readonly Award RedBullSuperAce = new(1, AwardCodes.RedBullSuperAce,"Red Bull Super As");

        public int Id { get; private set; }

        /// <summary>
        /// The value the API uses for this award. Part of the public contract, so it never changes.
        /// </summary>
        public string Code { get; private set; } = string.Empty;

        public string Name { get; private set; } = string.Empty;

        private Award() { }

        private Award(int id, string code, string name)
        {
            Id = id;
            Code = code;
            Name = name;
        }

        public static IReadOnlyCollection<Award> All => [RedBullSuperAce];

        public static Award? FromCode(string code)
        {
            return All.FirstOrDefault(award => string.Equals(award.Code, code, StringComparison.Ordinal));
        }
    }
}
