using System.Globalization;

namespace FantasyVolleyballLeague.DataApi.Common.API.DateRange
{
    internal sealed class DateRangeValidationFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var query = context.HttpContext.Request.Query;
            var hasFrom = DateOnly.TryParse(query[DateRangeQueryParameters.DateFrom], CultureInfo.InvariantCulture, out var dateFrom);
            var hasTo = DateOnly.TryParse(query[DateRangeQueryParameters.DateTo], CultureInfo.InvariantCulture, out var dateTo);

            if (hasFrom && hasTo && dateFrom > dateTo)
            {
                var errors = new Dictionary<string, string[]>
                {
                    [DateRangeQueryParameters.DateFrom] =
                    [
                        $"'{DateRangeQueryParameters.DateFrom}' must not be later than '{DateRangeQueryParameters.DateTo}'."
                    ]
                };

                return TypedResults.ValidationProblem(errors);
            }

            return await next(context);
        }
    }
}
