namespace Nous.Adapters.WebApi.Modules.Auth;

/// <summary>Registro del módulo Auth. Dueño: @ChrisOnfroy (CS-1). Solo el dueño edita este archivo.</summary>
public static class AuthModule
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        // Aquí se registran los casos de uso y los adaptadores del módulo, por ejemplo:
        // services.AddScoped<IProgramRepository, EfProgramRepository>();
        return services;
    }
}
