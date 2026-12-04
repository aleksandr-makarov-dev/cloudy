using Microsoft.Extensions.DependencyInjection;

namespace Cloudy.Application;

public static class DependencyInjection
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddMediator(options => { options.ServiceLifetime = ServiceLifetime.Scoped; });

        services.AddSingleton(TimeProvider.System);
    }
}