using AuthService.Data;
using AuthService.Entities;
using Shared.Messaging;

namespace AuthService.Messaging;

public class BlogActivityEventHandler : IEventHandler
{
    private readonly ApplicationDbContext _dbContext;

    public BlogActivityEventHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(string routingKey, string payload, CancellationToken cancellationToken)
    {
        _dbContext.BlogActivities.Add(new BlogActivity
        {
            Id = Guid.NewGuid(),
            RoutingKey = routingKey,
            Payload = payload,
            ReceivedAt = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
