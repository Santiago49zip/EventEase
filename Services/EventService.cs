using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        public List<Event> GetEvents()
        {
            return new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Name = "Tech Conference 2026",
                    Date = new DateTime(2026, 6, 15),
                    Location = "Bogotá",
                    Description = "Evento sobre tecnología e innovación."
                },

                new Event
                {
                    Id = 2,
                    Name = "Music Festival",
                    Date = new DateTime(2026, 7, 10),
                    Location = "Medellín",
                    Description = "Festival con artistas nacionales e internacionales."
                },

                new Event
                {
                    Id = 3,
                    Name = "Startup Meetup",
                    Date = new DateTime(2026, 8, 5),
                    Location = "Cali",
                    Description = "Networking para emprendedores."
                }
            };
        }

        public Event? GetEventById(int id)
        {
            return GetEvents().FirstOrDefault(e => e.Id == id);
        }
    }
}