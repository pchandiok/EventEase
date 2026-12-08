using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    public List<Event> Events { get; } = new();

    public void AddEvent(Event evt)
    {
        Events.Add(evt);
    }

    public Event? GetEventById(int id)
    {
        return Events.FirstOrDefault(x => x.Id == id);
    }

    public void MarkAttendance(int id)
    {
        var evt = Events.FirstOrDefault(e => e.Id == id);

        if (evt != null)
        {
            evt.IsAttending = true;
        }
    }
}