namespace FantasyVolleyballLeague.DataApi.Common.API.Sorting
{
    internal interface ISortableQuery<T>
    {
        static abstract SortMap<T> SortMap { get; }

        string? Sort { get; }
    }
}
