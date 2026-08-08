using System.Collections.Concurrent;
using System.Reflection;
using Shared.Attributes;

namespace BlogService.Messaging.Services;

public static class EventRoutingKeyResolver
{
    private static readonly ConcurrentDictionary<Type, string> Cache = new();

    public static string Resolve<T>() where T : class
    {
        return Cache.GetOrAdd(typeof(T), ResolveRoutingKey);
    }

    private static string ResolveRoutingKey(Type eventType)
    {
        var attribute = eventType.GetCustomAttribute<EventRoutingKeyAttribute>();

        if (attribute is null)
        {
            throw new InvalidOperationException(
                $"Routing key is not configured for event '{eventType.Name}'.");
        }

        return attribute.RoutingKey;
    }
}