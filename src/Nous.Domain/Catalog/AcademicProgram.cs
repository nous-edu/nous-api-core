using Nous.Domain.Common;

namespace Nous.Domain.Catalog;

/// <summary>
/// Programa que una universidad ofrece de una carrera.
/// No se llama "Program" para no chocar con Program.cs.
/// </summary>
public class AcademicProgram : Entity
{
    public Guid UniversityId { get; private set; }
    public Guid CareerId { get; private set; }
    public string Title { get; private set; } = null!;
    public ProgramLevel Level { get; private set; }
    public Modality Modality { get; private set; }
    public Schedule Schedule { get; private set; }
    public string City { get; private set; } = null!;
    public int DurationSemesters { get; private set; }
    public Money? CostPerSemester { get; private set; }
    public string? SniesCode { get; private set; }
    public string? AdmissionRequirements { get; private set; }
    public string? CurriculumUrl { get; private set; }
    public bool IsPublished { get; private set; }

    private AcademicProgram() { } // Para EF Core

    public AcademicProgram(
        Guid universityId,
        Guid careerId,
        string title,
        ProgramLevel level,
        Modality modality,
        Schedule schedule,
        string city,
        int durationSemesters,
        Money? costPerSemester,
        string? sniesCode = null,
        string? admissionRequirements = null,
        string? curriculumUrl = null)
    {
        if (universityId == Guid.Empty)
            throw new DomainException("program_university_required", "El programa debe pertenecer a una universidad");

        UniversityId = universityId;
        Update(careerId, title, level, modality, schedule, city, durationSemesters, costPerSemester,
            sniesCode, admissionRequirements, curriculumUrl);
    }

    public void Update(
        Guid careerId,
        string title,
        ProgramLevel level,
        Modality modality,
        Schedule schedule,
        string city,
        int durationSemesters,
        Money? costPerSemester,
        string? sniesCode = null,
        string? admissionRequirements = null,
        string? curriculumUrl = null)
    {
        if (careerId == Guid.Empty)
            throw new DomainException("program_career_required", "El programa debe estar asociado a una carrera");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("program_title_required", "El programa necesita un título");
        if (string.IsNullOrWhiteSpace(city))
            throw new DomainException("program_city_required", "El programa necesita una ciudad");
        if (durationSemesters < 0)
            throw new DomainException("program_duration_invalid", "La duración no puede ser negativa");

        // Un programa publicado no puede quedar incompleto
        if (IsPublished)
            EnsureComplete(costPerSemester, durationSemesters);

        CareerId = careerId;
        Title = title.Trim();
        Level = level;
        Modality = modality;
        Schedule = schedule;
        City = city.Trim();
        DurationSemesters = durationSemesters;
        CostPerSemester = costPerSemester;
        SniesCode = Optional(sniesCode);
        AdmissionRequirements = Optional(admissionRequirements);
        CurriculumUrl = Optional(curriculumUrl);
    }

    public void Publish()
    {
        EnsureComplete(CostPerSemester, DurationSemesters);
        IsPublished = true;
    }

    public void Unpublish() => IsPublished = false;

    private static void EnsureComplete(Money? cost, int durationSemesters)
    {
        if (cost is null || durationSemesters <= 0)
            throw new DomainException("program_incomplete", "Un programa necesita costo y duración para publicarse");
    }

    private static string? Optional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
