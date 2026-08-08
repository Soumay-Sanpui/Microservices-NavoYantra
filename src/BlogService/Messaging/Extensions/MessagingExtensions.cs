using BlogService.Messaging.Abstractions;
using BlogService.Messaging.Services;

namespace BlogService.Messaging.Extensions;

public static class MessagingExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
        return services;
    }
}