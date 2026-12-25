namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures
{
    internal static class ResultAssertions
    {
        public static T ShouldBeSuccess<T>(this Result<T> result)
            where T : notnull
        {
            return result.Value.ShouldBeOfType<T>();
        }

        public static void ShouldBeError<T>(this Result<T> result, Error expected)
            where T : notnull
        {
            result.Value.ShouldBe(expected);
        }
    }
}
