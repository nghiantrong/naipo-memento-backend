using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.Request.Event;
using Services.Interfaces;

namespace NaiPoMemento_BE.Controllers
{
    [Route("api/event")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet("get-all-events")]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetEventById(string id)
        {
            var eventItem = await _eventService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return Ok(eventItem);
        }

        [HttpGet("get-by-userid/{userId}")]
        public async Task<IActionResult> GetEventsByUserId(string userId)
        {
            try
            {
                var events = await _eventService.GetEventsByUserIdAsync(userId);
                if (events == null)
                {
                    return NotFound();
                }
                return Ok(events);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("create-event")]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequest createEventRequest)
        {
            try
            {
                var createdEvent = await _eventService.CreateEventAsync(createEventRequest);
                return CreatedAtAction(nameof(GetEventById), new { id = createdEvent.Id }, createdEvent);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update-event/{id}")]
        public async Task<IActionResult> UpdateEvent(string id, [FromBody] UpdateEventRequest updateEventRequest)
        {
            try
            {
                await _eventService.UpdateEventAsync(id, updateEventRequest);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update-event-status/{id}")]
        public async Task<IActionResult> UpdateEventStatus(string id, [FromBody] UpdateEventStatusRequest request)
        {
            try
            {
                await _eventService.UpdateEventStatusAsync(id, request);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("delete-event/{id}")]
        public async Task<IActionResult> DeleteEvent(string id)
        {
            try
            {
                await _eventService.DeleteEventAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
