using Nous.Domain.Common;

namespace Nous.Adapters.Persistence;

public class Career : Entity
{
    public string name { get; set; }
    public string slug { get; set; }
    public string knowledgeArea { get; set; }
    public string riasecCodes { get; set; }
    public string description { get; set; }
    public string graduateProfile { get; set; }
    public string jobField { get; set; }
}
