using Shared.Messaging;

namespace BlogService.Tests.Fakes;

public class FakeEventBus : IEventBus
{
    public List<object> Events { get; } = new();

    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class
    {
        Events.Add(@event);
        return Task.CompletedTask;
    }
}
