using BlogService.Messaging.Abstractions;
using BlogService.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace BlogService.Messaging.Services;

public class RabbitMqConnection : IRabbitMqConnection
{
    private readonly ConnectionFactory _factory;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqOptions> options)
    {
        var rabbitMqOptions = options.Value;

        _factory = new ConnectionFactory
        {
            HostName = rabbitMqOptions.Host,
            UserName = rabbitMqOptions.UserName,
            Password = rabbitMqOptions.Password,
            Port = rabbitMqOptions.Port,

            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };
    }

    /*
      public bool IsConnected
      {
            get
            {
                if (_connection != null && _connection.IsOpen)
                    return true;
                return false;
            }
       }
     */
    public bool IsConnected => _connection is { IsOpen: true }; // same as ^

    public async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        // check 1
        if (IsConnected) return _connection!;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            // check 2 --> Double Check Locking.
            if (IsConnected) return _connection!;
            _connection = await _factory.CreateConnectionAsync(cancellationToken);
            return _connection;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null) await _connection.DisposeAsync();
        _lock.Dispose();
    }
}