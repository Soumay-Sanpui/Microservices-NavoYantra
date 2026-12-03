using Shared.Attributes;

namespace Shared.Contracts.Blogs;

[EventRoutingKey("blog.deleted")]
public sealed class BlogDeletedEvent
{
    public Guid BlogId { get; init; }
    public string UserId { get; init; } = string.Empty;
    public DateTime DeletedAt { get; init; }
}
