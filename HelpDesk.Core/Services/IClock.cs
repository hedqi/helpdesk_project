namespace Project.Services;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
