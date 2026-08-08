using RabbitMQ.Client;

namespace BlogService.Messaging.Abstractions;

public interface IRabbitMqConnection
{
    Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default);
    bool IsConnected { get; }
}