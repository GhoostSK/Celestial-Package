namespace Celestial.SharedKernel.Common;

/// <summary>
///     Base class for all domain entities and requests.
///     Supports event messages for Before/After processing.
/// </summary>
public abstract class BaseEntity
{
    public List<EventMessageBase> BeforeNextEvents { get; set; } = new();
    public List<EventMessageBase> AfterNextEvents { get; set; } = new();

    public void AddBeforeEvent(EventMessageBase @event)
    {
        BeforeNextEvents.Add(@event);
    }

    public void AddAfterEvent(EventMessageBase @event)
    {
        AfterNextEvents.Add(@event);
    }
}