namespace Nous.Adapters.WebApi.Modules.Universities;

public static class UniversitiesModule
{

    public static IServiceCollection AddUniversitiesModule(this IServiceCollection services)
    {
        // Aquí se registran los casos de uso y los adaptadores del módulo, por ejemplo:
        // services.AddScoped<IProgramRepository, EfProgramRepository>();
        return services;
    }
}
