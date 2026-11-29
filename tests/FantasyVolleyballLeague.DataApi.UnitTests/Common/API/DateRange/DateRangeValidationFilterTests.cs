using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Common.API.DateRange
{
    public sealed class DateRangeValidationFilterTests
    {
        private static readonly object NextResult = new();

        [Theory]
        [InlineData("")]
        [InlineData("?dateFrom=2025-10-01")]
        [InlineData("?dateTo=2025-10-01")]
        [InlineData("?dateFrom=2025-10-01&dateTo=2025-10-01")]
        [InlineData("?dateFrom=2025-10-01&dateTo=2025-10-31")]
        [InlineData("?dateFrom=not-a-date&dateTo=2025-10-31")]
        public async Task InvokeAsync_Should_CallTheEndpoint_When_TheRangeIsValidOrIncomplete(string queryString)
        {
            var result = await Invoke(queryString);

            result.ShouldBeSameAs(NextResult);
        }

        [Fact]
        public async Task InvokeAsync_Should_ReturnAValidationProblem_When_DateFromIsLaterThanDateTo()
        {
            var result = await Invoke("?dateFrom=2025-11-01&dateTo=2025-10-31");

            var problem = result.ShouldBeOfType<ValidationProblem>();
            problem.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
            problem.ProblemDetails.Errors.Keys.ShouldBe(["dateFrom"]);
        }

        private static async Task<object?> Invoke(string queryString)
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Request.QueryString = new QueryString(queryString);
            var context = new DefaultEndpointFilterInvocationContext(httpContext);

            return await new DateRangeValidationFilter().InvokeAsync(context, _ => ValueTask.FromResult<object?>(NextResult));
        }
    }
}
