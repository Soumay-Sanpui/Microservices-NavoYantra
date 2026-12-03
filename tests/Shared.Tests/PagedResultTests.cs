using Shared.Helpers;

namespace Shared.Tests;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_RoundsUp()
    {
        var result = new PagedResult<string>
        {
            Items = ["one", "two"],
            Page = 1,
            PageSize = 2,
            TotalCount = 5
        };

        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public void TotalPages_IsZeroWhenPageSizeIsZero()
    {
        var result = new PagedResult<string>
        {
            PageSize = 0,
            TotalCount = 4
        };

        Assert.Equal(0, result.TotalPages);
    }
}
