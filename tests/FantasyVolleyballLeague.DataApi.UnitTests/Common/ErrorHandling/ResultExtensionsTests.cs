using System.Diagnostics;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.ErrorHandling;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Common.ErrorHandling
{
    public sealed class ResultExtensionsTests
    {
        [Fact]
        public void ToOk_Should_Throw_When_TheResultIsUninitialized()
        {
            Should.Throw<UnreachableException>(() => default(Result<string>).ToOk());
        }

        [Fact]
        public void ToPagedOk_Should_Throw_When_TheResultIsUninitialized()
        {
            Should.Throw<UnreachableException>(() => default(Result<PagedResponse<string>>).ToPagedOk());
        }
    }
}
