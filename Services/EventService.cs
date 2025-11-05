using CourseraProj.Models;

namespace CourseraProj.Services;

public class EventService
{
    private List<Event> _events;

    public EventService()
    {
        // Initialize with mock data
        _events = new List<Event>
        {
            new Event 
            { 
                Id = 1, 
                Name = "Tech Conference 2025",
                Date = new DateTime(2025, 12, 15),
                Location = "Silicon Valley Convention Center",
                Description = "Annual technology conference featuring the latest innovations"
            },
            new Event 
            { 
                Id = 2, 
                Name = "New Year's Celebration",
                Date = new DateTime(2025, 12, 31),
                Location = "Times Square",
                Description = "Welcome 2026 with an amazing celebration"
            },
            new Event 
            { 
                Id = 3, 
                Name = "Winter Code Camp",
                Date = new DateTime(2026, 1, 15),
                Location = "Mountain View Campus",
                Description = "Intensive coding workshop for developers"
            }
        };
    }

    public List<Event> GetAllEvents() => _events;

    public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public void AddEvent(Event newEvent)
    {
        newEvent.Id = _events.Max(e => e.Id) + 1;
        _events.Add(newEvent);
    }
}