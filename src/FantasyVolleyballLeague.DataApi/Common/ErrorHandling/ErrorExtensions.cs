using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Common.ErrorHandling
{
    internal static class ErrorExtensions
    {
        /// <summary>
        /// The one place that maps an error to an HTTP status. Every error is a 404 today; add a kind to
        /// <see cref="Error"/> when the first other status is needed.
        /// </summary>
        public static ProblemHttpResult ToProblem(this Error error)
        {
            ArgumentNullException.ThrowIfNull(error);

            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }
    }
}
