using System.Reflection;
using NetArchTest.Rules;

namespace Nous.ArchitectureTests;

/// <summary>Verifica la regla de dependencias: Adaptadores -> Aplicación -> Dominio.</summary>
public class DependencyRulesTests
{
    private static readonly Assembly Domain = typeof(Nous.Domain.Common.Entity).Assembly;
    private static readonly Assembly Application = typeof(Nous.Application.Ports.Out.IClock).Assembly;

    [Fact]
    public void El_dominio_no_depende_de_nadie()
    {
        var result = Types.InAssembly(Domain).ShouldNot()
            .HaveDependencyOnAny("Nous.Application", "Nous.Adapters", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, Fallas(result));
    }

    [Fact]
    public void La_aplicacion_solo_depende_del_dominio()
    {
        var result = Types.InAssembly(Application).ShouldNot()
            .HaveDependencyOnAny("Nous.Adapters", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql")
            .GetResult();

        Assert.True(result.IsSuccessful, Fallas(result));
    }

    private static string Fallas(TestResult result) =>
        "Rompen la regla: " + string.Join(", ", result.FailingTypeNames ?? []);
}
