using System.Linq.Expressions;

namespace FantasyVolleyballLeague.DataApi.Common.API.Sorting
{
    internal sealed class NullsLastSortKey<TSource, TKey> : ISortKey<TSource> where TKey : struct
    {
        private readonly Expression<Func<TSource, TKey?>> _keySelector;
        private readonly Expression<Func<TSource, bool>> _isNull;

        public NullsLastSortKey(Expression<Func<TSource, TKey?>> keySelector)
        {
            _keySelector = keySelector;
            _isNull = Expression.Lambda<Func<TSource, bool>>(
                Expression.Equal(keySelector.Body, Expression.Constant(null, typeof(TKey?))),
                keySelector.Parameters);
        }

        public IOrderedQueryable<TSource> OrderBy(IQueryable<TSource> source, bool ascending)
        {
            var nullsLast = source.OrderBy(_isNull);

            return ascending ? nullsLast.ThenBy(_keySelector) : nullsLast.ThenByDescending(_keySelector);
        }

        public IOrderedQueryable<TSource> ThenBy(IOrderedQueryable<TSource> source, bool ascending)
        {
            var nullsLast = source.ThenBy(_isNull);

            return ascending ? nullsLast.ThenBy(_keySelector) : nullsLast.ThenByDescending(_keySelector);
        }
    }
}
