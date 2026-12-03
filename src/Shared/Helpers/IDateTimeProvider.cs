namespace Shared.Helpers;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
