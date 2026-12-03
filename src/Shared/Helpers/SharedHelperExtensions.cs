using Microsoft.Extensions.DependencyInjection;

namespace Shared.Helpers;

public static class SharedHelperExtensions
{
    public static IServiceCollection AddSharedHelpers(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        return services;
    }
}
