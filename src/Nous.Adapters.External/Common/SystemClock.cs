using Nous.Application.Ports.Out;

namespace Nous.Adapters.External.Common;

public class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
