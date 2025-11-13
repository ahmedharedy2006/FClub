using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Event
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<EventService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public EventService(
            IEventRepository eventRepository,
            ICurrentUserService currentUserService,
            ILogger<EventService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _eventRepository = eventRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }

        public async Task<List<EventDto>> GetLocalizedEventsAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized events for language: {Language}", currentLang);

                var result = await _eventRepository.GetLocalizedEventsAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized events for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<EventDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized events for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized events");
                return new List<EventDto>();
            }
        }
        
              public async Task<EventDto?> GetEventByIdForAdminAsync(int id)
        {
            try
            {


                if (id <= 0)
                {
                    _logger.LogWarning("Invalid event ID: {EventId}", id);
                    return null;
                }

                var result = await _eventRepository.GetEventByIdAsync(id);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized event {EventId}  {Message}",
                        id, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized event {EventId} ", id );
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized event by ID");
                return null;
            }
        }
        public async Task<EventDto?> GetEventByIdAsync(int id)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized event by ID: {EventId} for language: {Language}", id, currentLang);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid event ID: {EventId}", id);
                    return null;
                }

                var result = await _eventRepository.GetLocalizedEventByIdAsync(id, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized event {EventId} for language {Language}: {Message}",
                        id, currentLang, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized event {EventId} for language {Language}", id, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized event by ID");
                return null;
            }
        }

        public async Task<List<EventDto>> GetEventsByTypeAsync(EventType eventType)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized events by type: {EventType} for language: {Language}",
                    eventType, currentLang);

                var result = await _eventRepository.GetLocalizedEventsByTypeAsync(eventType, currentLang);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("No localized events found for type: {EventType} and language: {Language}",
                        eventType, currentLang);
                    return new List<EventDto>();
                }

                _logger.LogDebug("Successfully retrieved {Count} localized events of type {EventType} for language {Language}",
                    result.Data.Count, eventType, currentLang);

                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized events by type: {EventType}", eventType);
                return new List<EventDto>();
            }
        }
        public async Task<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>> GetEventsByTypeAsync(
    EventType eventType,
    int pageNumber = 1,
    int pageSize = 9)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized events by type: {EventType} for language: {Language}, Page: {Page}, Size: {Size}",
                    eventType, currentLang, pageNumber, pageSize);

                // التحقق من صحة المدخلات
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 12;
                if (pageSize > 100) pageSize = 100; // حد أقصى للحماية

                var result = await _eventRepository.GetLocalizedEventsByTypeAsync(
                    eventType, currentLang, pageNumber, pageSize);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("No localized events found for type: {EventType} and language: {Language}",
                        eventType, currentLang);
                    return new FClub.Domain.DTOS.Filter.PagedResultN<EventDto>
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        
                    };
                }

                _logger.LogDebug("Successfully retrieved {Count} localized events of type {EventType} for language {Language} (Page {Page})",
                    result.Data.Items.Count(), eventType, currentLang, pageNumber);

                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized events by type: {EventType}", eventType);
                return new FClub.Domain.DTOS.Filter.PagedResultN<EventDto>
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }
        public async Task<List<EventDto>> GetUpcomingEventsAsync(int daysAhead = 30)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized upcoming events for language: {Language}, days ahead: {DaysAhead}",
                    currentLang, daysAhead);

                var result = await _eventRepository.GetLocalizedUpcomingEventsAsync(currentLang, daysAhead);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized upcoming events for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<EventDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized upcoming events for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized upcoming events");
                return new List<EventDto>();
            }
        }

        public async Task<List<EventDto>> GetAllEventsForAdminAsync()
        {
            try
            {
                _logger.LogDebug("Getting all events for admin (with all translations)");

                var result = await _eventRepository.GetAllEventsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve events for admin: {Message}", result.Message);
                    return new List<EventDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} events for admin", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving events for admin");
                return new List<EventDto>();
            }
        }
        public async Task<PagedResult<EventDto>> GetAllEventsForAdminAsync(int pageNumber = 1, int pageSize = 10, string? filter = null)
        {
            try
            {
                _logger.LogDebug("Getting all events for admin (with all translations)");

                var result = await _eventRepository.GetAllEventsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve events for admin: {Message}", result.Message);
                    return new PagedResult<EventDto>
                    {
                        Items = Enumerable.Empty<EventDto>(),
                        TotalCount = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }

                var data = result.Data.AsQueryable();

                // تطبيق الفلتر إن وُجد
                if (!string.IsNullOrEmpty(filter) && Enum.TryParse<EventType>(filter, true, out var eventType))
                {
                    data = data.Where(e => e.EventType == eventType);
                }

                var totalCount = data.Count();

                // تطبيق الـ Paging
                var pagedData = data
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                _logger.LogInformation("Successfully retrieved {Count} events (page {PageNumber})", pagedData.Count, pageNumber);

                return new PagedResult<EventDto>
                {
                    Items = pagedData,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving events for admin");
                return new PagedResult<EventDto>
                {
                    Items = Enumerable.Empty<EventDto>(),
                    TotalCount = 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }

        public async Task<RequestResponse<int>> CreateEventAsync(CreateEventDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new event");

                // 1. التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateEvent: Create DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["EventDataRequired"]);
                }

                // 2. التحقق من البيانات المطلوبة
                if (createDto.Translations == null || !createDto.Translations.Any())
                {
                    _logger.LogWarning("CreateEvent: Event translations are required");
                    return RequestResponse<int>.BadRequest(_localizer["EventTranslationsRequired"]);
                }

                //// 3. التحقق من تاريخ البداية والنهاية
                //if (createDto.StartDate >= createDto.EndDate)
                //{
                //    _logger.LogWarning("CreateEvent: Start date must be before end date");
                //    return RequestResponse<int>.BadRequest(_localizer["EventStartDateMustBeBeforeEndDate"]);
                //}

                // 4. استدعاء Repository لإنشاء الحدث
                var result = await _eventRepository.CreateEventAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateEvent: Failed to create event - {Message}", result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                // 5. الحصول على الكيان الكامل بعد الإنشاء
                _logger.LogInformation("CreateEvent: Successfully created event {EventId}", result.Data.Id);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["EventCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateEvent: Unexpected error creating event");
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedEventCreationError"]);
            }
        }

   
        public async Task<RequestResponse<bool>> UpdateEventAsync(int eventId, UpdateEventDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating event {EventId}", eventId);

                // 1. التحقق من صحة المدخلات
                if (eventId <= 0)
                {
                    _logger.LogWarning("UpdateEvent: Invalid event ID {EventId}", eventId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidEventId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateEvent: Update DTO is null for event {EventId}", eventId);
                    return RequestResponse<bool>.BadRequest(_localizer["EventDataRequired"]);
                }

                // 2. التحقق من تاريخ البداية والنهاية
                //if (updateDto.StartDate >= updateDto.EndDate)
                //{
                //    _logger.LogWarning("UpdateEvent: Start date must be before end date for event {EventId}", eventId);
                //    return RequestResponse<bool>.BadRequest(_localizer["EventStartDateMustBeBeforeEndDate"]);
                //}

                // 3. استدعاء Repository للتحديث
                var result = await _eventRepository.UpdateEventAsync(eventId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateEvent: Failed to update event {EventId} - {Message}", eventId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                // 4. الحصول على الكيان المحدث
                _logger.LogInformation("UpdateEvent: Successfully updated event {EventId}", eventId);

                return RequestResponse<bool>.Ok(
                    result.IsSuccess,
                    _localizer["EventUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateEvent: Unexpected error updating event {EventId}", eventId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedEventUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteEventAsync(int eventId)
        {
            try
            {
                _logger.LogDebug("Deleting event {EventId}", eventId);

                // 1. التحقق من صحة المدخلات
                if (eventId <= 0)
                {
                    _logger.LogWarning("DeleteEvent: Invalid event ID {EventId}", eventId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidEventId"]);
                }

                // 2. استدعاء Repository للحذف
                var result = await _eventRepository.DeleteEventAsync(eventId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteEvent: Failed to delete event {EventId} - {Message}", eventId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteEvent: Successfully deleted event {EventId}", eventId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["EventDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteEvent: Unexpected error deleting event {EventId}", eventId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedEventDeletionError"]);
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToEventAsync(int eventId, List<CreateMediaDto> mediaDtos)
        {
            try
            {
                _logger.LogDebug("Adding multiple media to event {EventId}", eventId);

                if (eventId <= 0)
                {
                    _logger.LogWarning("AddMultipleMediaToEvent: Invalid event ID {EventId}", eventId);
                    return RequestResponse<List<MediaDto>>.BadRequest("معرف الفعالية غير صالح");
                }

                if (mediaDtos == null || !mediaDtos.Any())
                {
                    _logger.LogWarning("AddMultipleMediaToEvent: No media data provided");
                    return RequestResponse<List<MediaDto>>.BadRequest("لم يتم تقديم بيانات الوسائط");
                }

                // التحقق من وجود الفعالية
                if (!await _eventRepository.ExistsAsync(s=>s.Id==eventId))
                {
                    _logger.LogWarning("AddMultipleMediaToEvent: Event {EventId} not found", eventId);
                    return RequestResponse<List<MediaDto>>.NotFound("الفعالية غير موجودة");
                }

                var mediaList = await _eventRepository.AddMediaToEventAlbumAsync(eventId, mediaDtos);

                var result = _mapper.Map<List<MediaDto>>(mediaList);

                _logger.LogInformation("AddMultipleMediaToEvent: Successfully added {Count} media items to event {EventId}",
                    mediaList.Count, eventId);

                return RequestResponse<List<MediaDto>>.Success(
                    result,
                    $"تم إضافة {mediaList.Count} صورة بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddMultipleMediaToEvent: Unexpected error adding media to event {EventId}", eventId);
                return RequestResponse<List<MediaDto>>.InternalServerError("حدث خطأ غير متوقع أثناء إضافة الصور");
            }
        }

        public async Task<RequestResponse<bool>> DeleteMediaFromEventAsync(int mediaId)
        {
            try
            {
                _logger.LogDebug("Deleting media {MediaId} from event", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("DeleteMediaFromEvent: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest("معرف الوسائط غير صالح");
                }

                var success = await _eventRepository.DeleteMediaFromEventAsync(mediaId);

                if (!success)
                {
                    _logger.LogWarning("DeleteMediaFromEvent: Media {MediaId} not found", mediaId);
                    return RequestResponse<bool>.NotFound("الوسائط غير موجودة");
                }

                _logger.LogInformation("DeleteMediaFromEvent: Successfully deleted media {MediaId}", mediaId);
                return RequestResponse<bool>.Success(true, "تم حذف الوسائط بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteMediaFromEvent: Unexpected error deleting media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError("حدث خطأ غير متوقع أثناء حذف الوسائط");
            }
        }
        public async Task<RequestResponse<List<MediaDto>>> GetEventMediaAsync(int eventId)
        {
            try
            {
                _logger.LogDebug("Getting media for event {EventId}", eventId);

                if (eventId <= 0)
                {
                    _logger.LogWarning("GetEventMedia: Invalid event ID {EventId}", eventId);
                    return RequestResponse<List<MediaDto>>.BadRequest("معرف الفعالية غير صالح");
                }

                // التحقق من وجود الفعالية أولاً
                if (!await _eventRepository.ExistsAsync(s=>s.Id==eventId))
                {
                    _logger.LogWarning("GetEventMedia: Event {EventId} not found", eventId);
                    return RequestResponse<List<MediaDto>>.NotFound("الفعالية غير موجودة");
                }

                var mediaItems = await _eventRepository.GetEventMediaAsync(eventId);

                _logger.LogInformation("GetEventMedia: Successfully retrieved {Count} media items for event {EventId}",
                    mediaItems.Count, eventId);

                return RequestResponse<List<MediaDto>>.Success(
                    mediaItems,
                    $"تم جلب {mediaItems.Count} صورة بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetEventMedia: Unexpected error getting media for event {EventId}", eventId);
                return RequestResponse<List<MediaDto>>.InternalServerError("حدث خطأ غير متوقع أثناء جلب صور الفعالية");
            }
        }


        public async Task<FClub.Domain.Common.RequestResponse<EventDto>> GetPreviousEventAsync(int currentEventId, EventType eventType)
        {
            try
            {
              

                // التحقق من صحة المدخلات
                if (currentEventId <= 0)
                {
                    _logger.LogWarning("Invalid current event ID: {CurrentEventId}", currentEventId);
                    return FClub.Domain.Common.RequestResponse<EventDto>.BadRequest("Invalid current event ID");
                }

                var result = await _eventRepository.GetPreviousEventAsync(currentEventId, eventType);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("No previous event found for current event ID: {CurrentEventId}", currentEventId);
                    return result; // إرجاع النتيجة كما هي (قد تكون NotFound)
                }

                _logger.LogDebug("Successfully retrieved previous event with ID: {PreviousEventId}", result.Data?.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving previous event for current event ID: {CurrentEventId}", currentEventId);
                return FClub.Domain.Common.RequestResponse<EventDto>.InternalServerError($"Error retrieving previous event: {ex.Message}");
            }
        }

        public async Task<FClub.Domain.Common.RequestResponse<EventDto>> GetNextEventAsync(int currentEventId, EventType eventType)
        {
            try
            {
            

                // التحقق من صحة المدخلات
                if (currentEventId <= 0)
                {
                    _logger.LogWarning("Invalid current event ID: {CurrentEventId}", currentEventId);
                    return FClub.Domain.Common.RequestResponse<EventDto>.BadRequest("Invalid current event ID");
                }

                var result = await _eventRepository.GetNextEventAsync(currentEventId, eventType);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("No next event found for current event ID: {CurrentEventId}", currentEventId);
                    return result; // إرجاع النتيجة كما هي (قد تكون NotFound)
                }

                _logger.LogDebug("Successfully retrieved next event with ID: {NextEventId}", result.Data?.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving next event for current event ID: {CurrentEventId}", currentEventId);
                return FClub.Domain.Common.RequestResponse<EventDto>.InternalServerError($"Error retrieving next event: {ex.Message}");
            }
        }

        public async Task<FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>> SearchEventsAsync(EventSearchModel searchModel)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Searching events with parameters - Type: {EventType}, SearchTerm: {SearchTerm}, Year: {Year}, Page: {Page}, Size: {Size}, Language: {Language}",
                    searchModel.EventType, searchModel.SearchTerm, searchModel.Year, searchModel.PageNumber, searchModel.PageSize, currentLang);

                // التحقق من صحة المدخلات
                if (searchModel.PageNumber < 1) searchModel.PageNumber = 1;
                if (searchModel.PageSize < 1) searchModel.PageSize = 9;
                if (searchModel.PageSize > 100) searchModel.PageSize = 100;

                var result = await _eventRepository.SearchEventsAsync(searchModel);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("No events found for search criteria");
                    return FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.Success(
                        new FClub.Domain.DTOS.Filter.PagedResultN<EventDto>
                        {
                            Items = new List<EventDto>(),
                            TotalCount = 0,
                            PageNumber = searchModel.PageNumber,
                            PageSize = searchModel.PageSize
                        },
                        "No events found for the search criteria");
                }

                _logger.LogDebug("Successfully found {Count} events for search criteria", result.Data.Items.Count());
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching events");
                return FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.InternalServerError($"Error searching events: {ex.Message}");
            }
        }

        

             public async Task<FClub.Domain.Common.RequestResponse<List<EventDto>>> GetLatestEventsAsync( int count = 6)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

               
                // الحصول على أحداث من نفس النوع (أحدث الأحداث)
                var relatedEvents = await _eventRepository.GetLatestEventsAsync(
                     currentLang, count);

                if (!relatedEvents.IsSuccess||relatedEvents.Data==null)
                    return FClub.Domain.Common.RequestResponse<List<EventDto>>.Success(
                        new List<EventDto> () ,
                        "No related events found");

             


                return FClub.Domain.Common.RequestResponse<List<EventDto>>.Success(relatedEvents.Data, "Related events retrieved successfully");
            }
            catch (Exception ex)
            {
                return FClub.Domain.Common.RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving related events: {ex.Message}");
            }
        }
        public async Task<FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>> GetRelatedEventsAsync(int eventId, int count = 3)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                // الحصول على الحدث الحالي لمعرفة نوعه
                var currentEventResult = await GetEventByIdAsync(eventId);
                if (currentEventResult==null)
                    return  FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.NotFound("Current event not found");

                var currentEvent = currentEventResult;

                // الحصول على أحداث من نفس النوع (أحدث الأحداث)
                var relatedEvents = await _eventRepository.GetLocalizedEventsByTypeAsync(
                    currentEvent.EventType, currentLang, 1, count);

                if (!relatedEvents.IsSuccess)
                    return FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.Success(
                        new FClub.Domain.DTOS.Filter.PagedResultN<EventDto> { Items = new List<EventDto>() },
                        "No related events found");

                // استبعاد الحدث الحالي من النتائج
                var filteredEvents = relatedEvents.Data.Items
                    .Where(e => e.Id != eventId)
                    .Take(count - 1)
                    .ToList();

                var pagedResult = new FClub.Domain.DTOS.Filter.PagedResultN<EventDto>
                {
                    Items = filteredEvents,
                    TotalCount = filteredEvents.Count,
                    PageNumber = 1,
                    PageSize = count
                };

                return FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.Success(pagedResult, "Related events retrieved successfully");
            }
            catch (Exception ex)
            {
                return FClub.Domain.Common.RequestResponse<FClub.Domain.DTOS.Filter.PagedResultN<EventDto>>.InternalServerError($"Error retrieving related events: {ex.Message}");
            }
        }
    }
}
