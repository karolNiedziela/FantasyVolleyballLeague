using System.Linq.Expressions;

namespace FantasyVolleyballLeague.DataApi.Common.Extensions
{
    internal static class QueryableFilterExtensions
    {
        /// <summary>
        /// Applies an optional filter: <paramref name="filter"/> builds the condition from the value, and without
        /// a value nothing is filtered.
        /// </summary>
        public static IQueryable<T> WhereIfProvided<T, TValue>(
            this IQueryable<T> source,
            TValue? value,
            Func<TValue, Expression<Func<T, bool>>> filter)
            where TValue : struct
        {
            if (!value.HasValue)
            {
                return source;
            }

            return source.Where(filter(value.Value));
        }
    }
}
