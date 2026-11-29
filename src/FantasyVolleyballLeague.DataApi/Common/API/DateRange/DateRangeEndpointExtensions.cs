namespace FantasyVolleyballLeague.DataApi.Common.API.DateRange
{
    internal static class DateRangeEndpointExtensions
    {
        /// <summary>
        /// Documents <c>dateFrom</c> and <c>dateTo</c> (inclusive UTC days, <c>yyyy-MM-dd</c>) and answers 400
        /// when <c>dateFrom</c> is later than <c>dateTo</c>.
        /// </summary>
        public static RouteHandlerBuilder WithDateRange(this RouteHandlerBuilder builder, string subject)
        {
            builder.AddEndpointFilter<DateRangeValidationFilter>();
            builder.WithParameterDescription(
                DateRangeQueryParameters.DateFrom,
                $"First day (UTC, yyyy-MM-dd, inclusive) of the {subject}. Items without a date are not returned.");
            builder.WithParameterDescription(
                DateRangeQueryParameters.DateTo,
                $"Last day (UTC, yyyy-MM-dd, inclusive) of the {subject}. Must not be earlier than dateFrom.");

            return builder.ProducesValidationProblemOnce();
        }
    }
}
