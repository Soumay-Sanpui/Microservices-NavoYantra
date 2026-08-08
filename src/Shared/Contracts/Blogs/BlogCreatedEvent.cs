using Shared.Attributes;

namespace Shared.Contracts.Blogs;

[EventRoutingKey("blog.created")]
public sealed class BlogCreatedEvent
{
    public Guid BlogId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string UserId { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}