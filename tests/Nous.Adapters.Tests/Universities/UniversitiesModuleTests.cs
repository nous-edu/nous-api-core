using Microsoft.Extensions.DependencyInjection;
using Nous.Adapters.Persistence.Repositories.Universities;
using Nous.Adapters.WebApi.Modules.Universities;
using Nous.Application.Ports.Out;

namespace Nous.Adapters.Tests.Universities;

public class UniversitiesModuleTests
{
    [Fact]
    public void Registra_el_repositorio_de_universidades_por_peticion()
    {
        var services = new ServiceCollection().AddUniversitiesModule();

        var descriptor = Assert.Single(services, s => s.ServiceType == typeof(IUniversityRepository));
        Assert.Equal(typeof(EfUniversityRepository), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }
}
