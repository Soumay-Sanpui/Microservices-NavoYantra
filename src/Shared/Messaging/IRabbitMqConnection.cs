using RabbitMQ.Client;

namespace Shared.Messaging;

public interface IRabbitMqConnection
{
    bool IsConnected { get; }
    Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default);
}
