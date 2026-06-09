using Microsoft.AspNetCore.Mvc;
using TEST_2.DTOs;

namespace TEST_2.Services
{
    public interface IEventService
    {
        Task<ActionResult<EventDto>> GetEventById(int id); 
    }
}
