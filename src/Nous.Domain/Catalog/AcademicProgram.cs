using Nous.Domain.Common;

namespace Nous.Adapters.Persistence;

public class AcademicProgram : Entity
{

    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Level { get; private set; }
    public string Modality { get; private set; }
    public int? DurationSemesters { get; private set; }
    public int? TuitionCop { get; private set; }
    public Guid UniversityId { get; private set; }
}
