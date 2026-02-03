using AutoMapper;
using Microsoft.AspNetCore.Http;
using Models.Constants;
using Models.DTOs.Request.Event;
using Models.DTOs.Response.Event;
using Models.Entities;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implement
{
    public class EventService : IEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AllEventResponse> CreateEventAsync(CreateEventRequest createEventRequest)
        {
            var userId = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
            if (userId == null)
            {
                throw new Exception("User not login.");
            }

            var eventEntity = _mapper.Map<Event>(createEventRequest);
            eventEntity.UserId = userId;
            eventEntity.Status = (int)EventStatusEnum.Scheduled;

            await _unitOfWork.EventRepo.AddAsync(eventEntity);
            await _unitOfWork.SaveChangesAsync();
            var response = _mapper.Map<AllEventResponse>(eventEntity);
            return response;
        }

        public async Task DeleteEventAsync(string id)
        {
            var existingEvent = await _unitOfWork.EventRepo.GetByIdAsync(id);
            if (existingEvent == null)
            {
                throw new Exception("Event not found.");
            }

            _unitOfWork.EventRepo.Delete(existingEvent.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AllEventResponse>> GetAllEventsAsync()
        {
            var events = await _unitOfWork.EventRepo.GetAllAsync();
            var response = _mapper.Map<IEnumerable<AllEventResponse>>(events);
            return response;
        }

        public async Task<AllEventResponse> GetEventByIdAsync(string id)
        {
            var eventEntity = await _unitOfWork.EventRepo.GetByIdAsync(id);
            if (eventEntity == null)
            {
                throw new Exception("Event not found.");
            }
            var response = _mapper.Map<AllEventResponse>(eventEntity);
            return response;
        }

        public async Task<IEnumerable<AllEventResponse>> GetEventsByUserIdAsync(string userId)
        {
            var user = await _unitOfWork.UserRepo.GetByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            var events = await _unitOfWork.EventRepo.GetEventsByUserIdAsync(userId);
            var response = _mapper.Map<IEnumerable<AllEventResponse>>(events);
            return response;
        }

        public async Task UpdateEventAsync(string id, UpdateEventRequest updateEventRequest)
        {
            var existingEvent = await _unitOfWork.EventRepo.GetByIdAsync(id);
            if (existingEvent == null)
            {
                throw new Exception("Event not found.");
            }

            _mapper.Map(updateEventRequest, existingEvent);
            _unitOfWork.EventRepo.Update(existingEvent);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateEventStatusAsync(string id, UpdateEventStatusRequest request)
        {
            var existingEvent = await _unitOfWork.EventRepo.GetByIdAsync(id);
            if (existingEvent == null)
            {
                throw new Exception("Event not found.");
            }

            _mapper.Map(request, existingEvent);
            _unitOfWork.EventRepo.Update(existingEvent);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
