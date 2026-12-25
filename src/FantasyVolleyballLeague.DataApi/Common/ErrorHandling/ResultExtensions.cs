using System.Diagnostics;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Common.ErrorHandling
{
    internal static class ResultExtensions
    {
        public static Results<Ok<T>, ProblemHttpResult> ToOk<T>(this Result<T> result)
            where T : notnull
        {
            return result switch
            {
                T value => TypedResults.Ok(value),
                Error error => error.ToProblem(),
                null => throw Uninitialized()
            };
        }

        /// <summary>The variant of <see cref="ToOk{T}"/> for a page, which adds the paging <c>links</c>.</summary>
        public static Results<PagedOk<T>, ProblemHttpResult> ToPagedOk<T>(this Result<PagedResponse<T>> result)
        {
            return result switch
            {
                PagedResponse<T> page => PagedResults.Ok(page),
                Error error => error.ToProblem(),
                null => throw Uninitialized()
            };
        }

        // A union is a struct, so default(Result<T>) holds neither case.
        private static UnreachableException Uninitialized()
        {
            return new UnreachableException("The result is neither a success nor an error.");
        }
    }
}
