namespace EventEase.Services;

using EventEase.Models;

public class EventService
{
    private List<Event> events;

    public EventService()
    {
        events = new List<Event>();
    }

    public List<Event> GetAllEvents()
    {
       
        return events?.ToList() ?? new List<Event>();
    }

    public Event GetEventById(int id)
    {
        return events?.FirstOrDefault(e => e.Id == id);
    }

    public void AddEvent(Event newEvent)
    {
        int newId = events.Count > 0 ? events.Max(e => e.Id) + 1 : 1;
        newEvent.Id = newId;
        events.Add(newEvent);
    }

    public void EditEvent(Event updatedEvent)
    {
        var existingEvent = GetEventById(updatedEvent.Id);
        if (existingEvent != null)
        {
            existingEvent.Name = updatedEvent.Name;
            existingEvent.Date = updatedEvent.Date;
            existingEvent.Location = updatedEvent.Location;
        }
    }

    public void RemoveEvent(int id)
    {
        var eventToRemove = GetEventById(id);
        if (eventToRemove != null)
        {
            events.Remove(eventToRemove);
        }
    }
}