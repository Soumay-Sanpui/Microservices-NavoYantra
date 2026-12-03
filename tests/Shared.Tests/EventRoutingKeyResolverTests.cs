using Shared.Contracts.Blogs;
using Shared.Messaging;

namespace Shared.Tests;

public class EventRoutingKeyResolverTests
{
    [Fact]
    public void Resolve_ReturnsKeyForCreatedEvent()
    {
        Assert.Equal("blog.created", EventRoutingKeyResolver.Resolve<BlogCreatedEvent>());
    }

    [Fact]
    public void Resolve_ReturnsKeyForUpdatedEvent()
    {
        Assert.Equal("blog.updated", EventRoutingKeyResolver.Resolve<BlogUpdatedEvent>());
    }

    [Fact]
    public void Resolve_ReturnsKeyForDeletedEvent()
    {
        Assert.Equal("blog.deleted", EventRoutingKeyResolver.Resolve<BlogDeletedEvent>());
    }

    [Fact]
    public void Resolve_ThrowsWhenAttributeIsMissing()
    {
        Assert.Throws<InvalidOperationException>(() => EventRoutingKeyResolver.Resolve<EventWithoutKey>());
    }

    private sealed class EventWithoutKey
    {
    }
}
