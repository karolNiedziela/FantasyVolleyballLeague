using System.Linq.Expressions;

namespace FantasyVolleyballLeague.DataApi.Common.API.Sorting
{
    internal sealed class SortParseResult<T>
    {
        private readonly IReadOnlyList<SortInstruction<T>> _instructions;
        private readonly Expression<Func<T, Guid>> _tieBreaker;

        private SortParseResult(
            IReadOnlyList<SortInstruction<T>> instructions,
            IReadOnlyDictionary<string, string[]> errors,
            Expression<Func<T, Guid>> tieBreaker)
        {
            _instructions = instructions;
            _tieBreaker = tieBreaker;
            Errors = errors;
        }

        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public bool IsValid => Errors.Count == 0;

        public static SortParseResult<T> Success(IReadOnlyList<SortInstruction<T>> instructions, Expression<Func<T, Guid>> tieBreaker)
        {
            return new SortParseResult<T>(instructions, new Dictionary<string, string[]>(), tieBreaker);
        }

        public static SortParseResult<T> Failure(string parameter, IEnumerable<string> messages, Expression<Func<T, Guid>> tieBreaker)
        {
            return new SortParseResult<T>([], new Dictionary<string, string[]> { [parameter] = messages.ToArray() }, tieBreaker);
        }

        public IQueryable<T> Apply(IQueryable<T> query)
        {
            if (!IsValid)
            {
                throw new InvalidOperationException("The sort query is invalid. Check IsValid before applying it.");
            }

            IOrderedQueryable<T>? ordered = null;
            foreach (var instruction in _instructions)
            {
                ordered = ordered is null
                    ? instruction.Key.OrderBy(query, instruction.Ascending)
                    : instruction.Key.ThenBy(ordered, instruction.Ascending);
            }

            return ordered is null ? query.OrderBy(_tieBreaker) : ordered.ThenBy(_tieBreaker);
        }
    }
}
