using Shared.Helpers;

namespace Shared.Tests;

public class GuardTests
{
    [Fact]
    public void NotNullOrWhiteSpace_ReturnsTrimmedValue()
    {
        var value = Guard.NotNullOrWhiteSpace("  title  ", "title");

        Assert.Equal("title", value);
    }

    [Fact]
    public void NotNullOrWhiteSpace_ThrowsWhenMissing()
    {
        Assert.Throws<ArgumentException>(() => Guard.NotNullOrWhiteSpace("   ", "title"));
    }
}
