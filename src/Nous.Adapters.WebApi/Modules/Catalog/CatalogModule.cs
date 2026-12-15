namespace Nous.Adapters.WebApi.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services)
    {
        // Aquí se registran los casos de uso y los adaptadores del módulo, por ejemplo:
        // services.AddScoped<IProgramRepository, EfProgramRepository>();
        return services;
    }
}
