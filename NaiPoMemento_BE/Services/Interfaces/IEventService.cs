using Models.DTOs.Request.Event;
using Models.DTOs.Response.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<AllEventResponse>> GetAllEventsAsync();
        Task<AllEventResponse> GetEventByIdAsync(string id);
        Task<IEnumerable<AllEventResponse>> GetEventsByUserIdAsync(string userId);
        Task<AllEventResponse> CreateEventAsync(CreateEventRequest createEventRequest);
        Task UpdateEventAsync(string id, UpdateEventRequest updateEventRequest);
        Task UpdateEventStatusAsync(string id, UpdateEventStatusRequest request);
        Task DeleteEventAsync(string id);
    }
}
