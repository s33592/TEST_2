using TEST_2.Data;
using TEST_2.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TEST_2.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;

        public EventRepository(AppDbContext context)
        {
            _context = context;
        }   

        public async Task<EventDto?> GetEventById(int id)
        {
            var e = await _context.Events.AsNoTracking()
                                        .Include(e => e.Venue)
                                        .ThenInclude(v => v.VenueDetail)
                                        .Include(e => e.Registrations)
                                        .ThenInclude(r => r.Attendee)
                                        .Where(e => e.EventId == id)
                                        .FirstOrDefaultAsync();

            if (e == null)
                throw new ArgumentException($"Event with id {id} not found");

            return new EventDto
            {
                EventId = e.EventId,
                Name = e.Name,
                TicketPrice = e.TicketPrice,
                Status = e.Status,
                Venue = new VenueDto 
                {
                    
                }
            };


        }
    }
}
