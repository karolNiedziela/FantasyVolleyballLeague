namespace FantasyVolleyballLeague.DataApi.Common.API.Sorting
{
    internal static class SortQueryableExtensions
    {
        public static IQueryable<T> ApplySort<TQuery, T>(this IQueryable<T> source, TQuery query)
            where TQuery : ISortableQuery<T>
        {
            return TQuery.SortMap.Parse(query.Sort).Apply(source);
        }
    }
}
