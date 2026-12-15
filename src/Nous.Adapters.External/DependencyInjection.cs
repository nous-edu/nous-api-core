using Microsoft.Extensions.DependencyInjection;
using Nous.Adapters.External.Common;
using Nous.Application.Ports.Out;

namespace Nous.Adapters.External;

public static class DependencyInjection
{
    public static IServiceCollection AddExternalAdapters(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
