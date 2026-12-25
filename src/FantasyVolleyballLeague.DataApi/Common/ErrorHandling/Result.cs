namespace FantasyVolleyballLeague.DataApi.Common.ErrorHandling
{
    /// <summary>
    /// The outcome of a handler that can fail in an expected way: the value or the <see cref="Error"/>.
    /// Unexpected failures stay exceptions and are handled by <see cref="GlobalExceptionHandler"/>.
    /// </summary>
    internal union Result<T>(T, Error);
}
