using Shared.Attributes;

namespace Shared.Contracts.Blogs;

[EventRoutingKey("blog.updated")]
public sealed class BlogUpdatedEvent
{
    public Guid BlogId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string UserId { get; init; } = string.Empty;
    public DateTime UpdatedAt { get; init; }
}
