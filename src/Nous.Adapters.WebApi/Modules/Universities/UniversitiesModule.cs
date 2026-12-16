using Nous.Adapters.Persistence.Repositories.Universities;
using Nous.Application.Ports.Out;

namespace Nous.Adapters.WebApi.Modules.Universities;

/// <summary>Registro del módulo Universities. Dueño: @juanjo2409 (CS-3). Solo el dueño edita este archivo.</summary>
public static class UniversitiesModule
{
    public static IServiceCollection AddUniversitiesModule(this IServiceCollection services)
    {
        // Adaptadores de salida
        services.AddScoped<IUniversityRepository, EfUniversityRepository>();

        return services;
    }
}
