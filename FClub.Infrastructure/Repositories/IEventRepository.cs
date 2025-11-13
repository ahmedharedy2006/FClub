using FClub.Domain.Common;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface IEventRepository : IRepository<Event, int>
    {
        Task<RequestResponse<List<EventDto>>> GetAllEventsAsync();
        Task<RequestResponse<List<EventDto>>> GetLocalizedEventsAsync(string languageCode);
        Task<RequestResponse<EventDto>> GetLocalizedEventByIdAsync(int id, string languageCode);
        Task<RequestResponse<List<EventDto>>> GetEventsByTypeAsync(EventType eventType);
        Task<RequestResponse<List<EventDto>>> GetLocalizedEventsByTypeAsync(EventType eventType, string languageCode);
        Task<RequestResponse<EventDto>> GetEventByIdAsync(int id);
        Task<RequestResponse<EventDto>> CreateEventAsync(CreateEventDto createDto);
        Task<RequestResponse<EventDto>> UpdateEventAsync(int id, UpdateEventDto updateDto);
        Task<RequestResponse<bool>> DeleteEventAsync(int id);
        Task<RequestResponse<List<EventDto>>> GetUpcomingEventsAsync(int daysAhead = 30);
        Task<RequestResponse<List<EventDto>>> GetLocalizedUpcomingEventsAsync(string languageCode, int daysAhead = 30);
        Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToEventAsync(int eventId, List<CreateMediaDto> mediaDtos);
        Task<MediaAlbum?> GetEventAlbumAsync(int eventId);
        Task<RequestResponse<PagedResultN<EventDto>>> GetLocalizedEventsByTypeAsync(
                                                                                    EventType eventType,
                                                                                    string languageCode,
                                                                                    int pageNumber = 1,
                                                                                    int pageSize = 9);
       Task<MediaAlbum> CreateEventAlbumAsync(int eventId);
        Task<List<Media>> AddMediaToEventAlbumAsync(int eventId, List<CreateMediaDto> mediaDtos);
        Task<bool> DeleteMediaFromEventAsync(int mediaId);
        Task<List<MediaDto>> GetEventMediaAsync(int eventId);
        Task<RequestResponse<EventDto>> GetPreviousEventAsync(int currentEventId, EventType eventType);
        Task<RequestResponse<EventDto>> GetNextEventAsync(int currentEventId, EventType eventType);
        Task<RequestResponse<PagedResultN<EventDto>>> SearchEventsAsync(EventSearchModel searchModel);
        Task<RequestResponse<List<EventDto>>> GetLatestEventsAsync(string languageCode, int count = 6);

    }
}
