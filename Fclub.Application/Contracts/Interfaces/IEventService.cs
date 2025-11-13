using FClub.Application.Common;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IEventService
    {
        Task<List<EventDto>> GetLocalizedEventsAsync();
        Task<EventDto?> GetEventByIdAsync(int id);
        Task<List<EventDto>> GetEventsByTypeAsync(EventType eventType);
        Task<List<EventDto>> GetUpcomingEventsAsync(int daysAhead = 30);
        Task<List<EventDto>> GetAllEventsForAdminAsync();
        Task<RequestResponse<int>> CreateEventAsync(CreateEventDto createDto);
        Task<RequestResponse<bool>> UpdateEventAsync(int eventId, UpdateEventDto updateDto);
        Task<RequestResponse<bool>> DeleteEventAsync(int eventId);
        Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToEventAsync(int eventId, List<CreateMediaDto> mediaDtos);
        Task<RequestResponse<bool>> DeleteMediaFromEventAsync(int mediaId);
        Task<EventDto?> GetEventByIdForAdminAsync(int id);
        Task<RequestResponse<List<MediaDto>>> GetEventMediaAsync(int eventId);
        Task<PagedResult<EventDto>> GetAllEventsForAdminAsync(int pageNumber = 1, int pageSize = 10, string? filter = null);
        Task<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>> GetEventsByTypeAsync(
    EventType eventType,
    int pageNumber = 1,
    int pageSize = 9);
        Task<FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>> SearchEventsAsync(EventSearchModel searchModel);
            Task<FClub.Domain.Common.RequestResponse<EventDto>> GetNextEventAsync(int currentEventId, EventType eventType);
        Task<FClub.Domain.Common.RequestResponse<EventDto>> GetPreviousEventAsync(int currentEventId, EventType eventType);
        Task<FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>> GetRelatedEventsAsync(int eventId, int count = 3);
        Task<FClub.Domain.Common.RequestResponse<List<EventDto>>> GetLatestEventsAsync(int count = 6);


    }
}
