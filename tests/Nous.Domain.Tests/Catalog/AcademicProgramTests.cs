using Nous.Domain.Catalog;
using Nous.Domain.Common;

namespace Nous.Domain.Tests.Catalog;

public class AcademicProgramTests
{
    private static AcademicProgram Create(int duration = 10, Money? cost = null, Guid? universityId = null) =>
        new(universityId ?? Guid.NewGuid(), Guid.NewGuid(), "Ingeniería de Sistemas",
            ProgramLevel.Profesional, Modality.Presencial, Schedule.Diurna, "Medellín", duration, cost);

    [Fact]
    public void Un_programa_nuevo_no_esta_publicado()
    {
        Assert.False(Create(cost: new Money(7850000)).IsPublished);
    }

    [Fact]
    public void Se_publica_si_tiene_costo_y_duracion()
    {
        var program = Create(cost: new Money(7850000));

        program.Publish();

        Assert.True(program.IsPublished);
    }

    [Fact]
    public void No_se_publica_sin_costo()
    {
        var program = Create(cost: null);

        var ex = Assert.Throws<DomainException>(program.Publish);
        Assert.Equal("program_incomplete", ex.Code);
    }

    [Fact]
    public void No_se_publica_sin_duracion()
    {
        var program = Create(duration: 0, cost: new Money(7850000));

        var ex = Assert.Throws<DomainException>(program.Publish);
        Assert.Equal("program_incomplete", ex.Code);
    }

    [Fact]
    public void Un_programa_publicado_no_puede_quedar_sin_costo()
    {
        var program = Create(cost: new Money(7850000));
        program.Publish();

        var ex = Assert.Throws<DomainException>(() => program.Update(program.CareerId, "Sistemas",
            ProgramLevel.Profesional, Modality.Virtual, Schedule.Nocturna, "Bogotá", 10, null));
        Assert.Equal("program_incomplete", ex.Code);
    }

    [Fact]
    public void Exige_universidad()
    {
        var ex = Assert.Throws<DomainException>(() => Create(universityId: Guid.Empty));
        Assert.Equal("program_university_required", ex.Code);
    }
}
