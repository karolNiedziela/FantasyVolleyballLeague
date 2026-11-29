using System.Collections.Frozen;

namespace FantasyVolleyballLeague.VolleyballData.Domain.Lookups
{
    /// <summary>
    /// The ISO 3166-1 countries: the country of a league and the sporting nationality of a player.
    /// <see cref="Id"/> is the ISO 3166-1 numeric code (616 for Poland). The list is in <c>Country.Data.cs</c>.
    /// </summary>
    internal sealed partial class Country
    {
        // The static fields are initialized in this order: Poland, then All (which lists Poland), then the indexes.
        public static readonly Country Poland = new(616, "pl", "Poland");

        public static IReadOnlyCollection<Country> All { get; } = CreateAll();

        private static readonly FrozenDictionary<int, Country> ById = All.ToFrozenDictionary(country => country.Id);

        private static readonly FrozenDictionary<string, Country> ByCode = All.ToFrozenDictionary(country => country.Code, StringComparer.Ordinal);

        public int Id { get; private set; }

        /// <summary>
        /// ISO 3166-1 alpha-2 code in lowercase, the value the API uses for this country. Never changes.
        /// </summary>
        public string Code { get; private set; } = string.Empty;

        public string Name { get; private set; } = string.Empty;

        private Country() { }

        private Country(int id, string code, string name)
        {
            Id = id;
            Code = code;
            Name = name;
        }

        public static Country? FromId(int id)
        {
            return ById.GetValueOrDefault(id);
        }

        public static Country? FromCode(string code)
        {
            return ByCode.GetValueOrDefault(code);
        }
    }
}
