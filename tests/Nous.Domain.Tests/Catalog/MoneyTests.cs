using Nous.Domain.Catalog;
using Nous.Domain.Common;

namespace Nous.Domain.Tests.Catalog;

public class MoneyTests
{
    [Fact]
    public void Acepta_pesos_enteros()
    {
        Assert.Equal(7850000m, new Money(7850000).Amount);
    }

    [Fact]
    public void Rechaza_valores_negativos()
    {
        var ex = Assert.Throws<DomainException>(() => new Money(-1));
        Assert.Equal("money_negative", ex.Code);
    }

    [Fact]
    public void Rechaza_decimales()
    {
        var ex = Assert.Throws<DomainException>(() => new Money(1000.5m));
        Assert.Equal("money_with_decimals", ex.Code);
    }

    [Fact]
    public void Dos_valores_iguales_son_iguales()
    {
        Assert.Equal(new Money(100), new Money(100));
    }
}
