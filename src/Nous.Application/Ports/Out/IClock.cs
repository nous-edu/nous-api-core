namespace Nous.Application.Ports.Out;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
