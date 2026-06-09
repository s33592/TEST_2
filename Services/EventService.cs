using TEST_2.Repositories;
using TEST_2.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace TEST_2.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;

        public EventService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<ActionResult<EventDto>> GetEventById(int id)
            {
                return await _eventRepository.GetEventById(id);
        }

    }
}
