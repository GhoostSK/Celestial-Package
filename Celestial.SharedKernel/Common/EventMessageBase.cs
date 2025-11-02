namespace Celestial.SharedKernel.Common;

/// <summary>
///     Base class for domain events (Before/After hooks).
/// </summary>
public abstract class EventMessageBase
{
    public string EventName => GetType().Name;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
}