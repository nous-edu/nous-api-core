using Nous.Domain.Exceptions;

namespace Nous.Domain.Tests;

public class DomainExceptionTests
{
    [Fact]
    public void Guarda_el_codigo_y_el_mensaje()
    {
        var ex = new DomainException("program_incomplete", "Falta el costo");

        Assert.Equal("program_incomplete", ex.Code);
        Assert.Equal("Falta el costo", ex.Message);
    }
}
