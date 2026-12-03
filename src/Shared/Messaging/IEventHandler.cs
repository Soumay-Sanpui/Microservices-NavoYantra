namespace Shared.Messaging;

public interface IEventHandler
{
    Task HandleAsync(string routingKey, string payload, CancellationToken cancellationToken);
}
