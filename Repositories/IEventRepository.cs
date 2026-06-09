using Microsoft.AspNetCore.Mvc;
using TEST_2.DTOs;
namespace TEST_2.Repositories
{
    public interface IEventRepository
    {
        Task<EventDto?> GetEventById(int id);
    }
}
