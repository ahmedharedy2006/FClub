using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class EventRepository : Repository<Event, int>, IEventRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EventRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<MediaAlbum> CreateEventAlbumAsync(int eventId)
        {
            var eventEntity = await _context.Events.FindAsync(eventId);
            if (eventEntity == null)
                throw new ArgumentException("Event not found");

            var album = new MediaAlbum
            {
                Title = $"ألبوم صور الفعالية {eventId}",
                Description = $"ألبوم الصور الخاص بفعالية {eventId}",
                Type = MediaType.Image,
                IsActive = true,
                DisplayOrder = 0,
                AlbumDate = DateTime.UtcNow,
                EventId = eventId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MediaAlbums.Add(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<List<Media>> AddMediaToEventAlbumAsync(int eventId, List<CreateMediaDto> mediaDtos)
        {
            var album = await GetEventAlbumAsync(eventId) ?? await CreateEventAlbumAsync(eventId);

            // الحصول على آخر ترتيب
            var lastDisplayOrder = await _context.Media
                .Where(m => m.MediaAlbumId == album.Id)
                .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;

            var mediaList = new List<Media>();
            var currentOrder = lastDisplayOrder + 1;

            foreach (var mediaDto in mediaDtos)
            {
                var media = _mapper.Map<Media>(mediaDto);
                media.MediaAlbumId = album.Id;
                media.DisplayOrder = currentOrder++;
                media.CreatedAt = DateTime.UtcNow;

                mediaList.Add(media);
            }

            await _context.Media.AddRangeAsync(mediaList);

            // تحديث صورة الغلاف إذا كانت فارغة
            if (string.IsNullOrEmpty(album.CoverImageUrl) && mediaList.Any())
            {
                album.CoverImageUrl = mediaList.First().Url;
                album.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return mediaList;
        }

        public async Task<bool> DeleteMediaFromEventAsync(int mediaId)
        {
            var media = await _context.Media.FindAsync(mediaId);
            if (media == null)
                return false;

            _context.Media.Remove(media);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<MediaAlbum> CreateEventAlbumAsync(int eventId, string title)
        {
            var album = new MediaAlbum
            {
                Title = title,
                Type = MediaType.Image,
                IsActive = true,
                DisplayOrder = 0,
                AlbumDate = DateTime.UtcNow,
                EventId = eventId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MediaAlbums.Add(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<List<Media>> AddMediaRangeAsync(List<Media> mediaList)
        {
            await _context.Media.AddRangeAsync(mediaList);
            await _context.SaveChangesAsync();
            return mediaList;
        }

        public async Task<int> GetLastDisplayOrderAsync(int albumId)
        {
            return await _context.Media
                .Where(m => m.MediaAlbumId == albumId)
                .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;
        }

        public async Task UpdateAlbumCoverAsync(int albumId, string coverImageUrl)
        {
            var album = await _context.MediaAlbums.FindAsync(albumId);
            if (album != null)
            {
                album.CoverImageUrl = coverImageUrl;
                album.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
      
        public async Task<bool> EventExistsAsync(int eventId)
        {
            return await _context.Events.AnyAsync(e => e.Id == eventId);
        }
        public async Task<RequestResponse<List<EventDto>>> GetAllEventsAsync()
        {
            try
            {
                var events = await _context.Events.AsNoTracking()

                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems) // وتضمين عناصر الوسائط
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
              
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations.Select(t => new EventTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            Location = t.Location,
                            AgeGroup = t.AgeGroup,
                            
                        }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<EventDto>>.Success(events, "Events retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving events: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<EventDto>>> GetLocalizedEventsAsync(string languageCode)
        {
            try
            {
                var events = await _context.Events.AsNoTracking()

                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                     
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                AgeGroup = t.AgeGroup,
                            }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<EventDto>>.Success(events, $"Localized events retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving localized events: {ex.Message}");
            }
        }
        public async Task<RequestResponse<EventDto>> GetLocalizedEventByIdAsync(int id, string languageCode)
        {
            try
            {
                var eventItem = await _context.Events.AsNoTracking()
                    .Where(e => e.Id == id)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                AgeGroup = t.AgeGroup,
                                Location = t.Location,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (eventItem == null)
                    return RequestResponse<EventDto>.NotFound("Event not found");

                if (!eventItem.Translations.Any())
                    return RequestResponse<EventDto>.NotFound($"No translation found for language {languageCode}");

                return RequestResponse<EventDto>.Success(eventItem, "Localized event retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error retrieving localized event: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<EventDto>>> GetEventsByTypeAsync(EventType eventType)
        {
            try
            {
                var events = await _context.Events.AsNoTracking()
                    .Where(e => e.EventType == eventType)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        Enddate=e.EndDate,
                        StartDate = e.StartDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations.Select(t => new EventTranslationDto
                        {
                          Title = t.Title,
                          Description = t.Description,
                          LanguageCode = t.LanguageCode,
                          Location = t.Location,
                          AgeGroup = t.AgeGroup,
                        }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                if (!events.Any())
                {
                    return RequestResponse<List<EventDto>>.Success(
                        new List<EventDto>(),
                        $"No events found for type {eventType}");
                }

                return RequestResponse<List<EventDto>>.Success(
                    events,
                    $"Events of type {eventType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving events by type: {ex.Message}");
            }
        }
        public async Task<List<MediaDto>> GetEventMediaAsync(int eventId)
        {
            try
            {
                var album = await GetEventAlbumAsync(eventId);
                if (album == null)
                    return new List<MediaDto>();

                var mediaItems = await _context.Media.AsNoTracking()
                    .Where(m => m.MediaAlbumId == album.Id)
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => new MediaDto
                    {
                        Id = m.Id,
                        Url = m.Url,
                        ThumbnailUrl = m.ThumbnailUrl,
                        CaptionAr = m.CaptionAr,
                        DisplayOrder = m.DisplayOrder,
                        Type = m.Type,
                        CreatedAt = m.CreatedAt,
                        UpdatedAt = m.UpdatedAt
                    })
                    .ToListAsync();

                return mediaItems;
            }
            catch (Exception ex)
            {
                return new List<MediaDto>();
            }
        }
        public async Task<RequestResponse<PagedResultN<EventDto>>> GetLocalizedEventsByTypeAsync(
    EventType eventType,
    string languageCode,
    int pageNumber = 1,
    int pageSize = 9)
        {
            try
            {
                var query = _context.Events.AsNoTracking()
                    .Where(e => e.EventType == eventType)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums)
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                      
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                AgeGroup = t.AgeGroup,
                                Location = t.Location,
                                
                            }).ToList(),
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any());

                // الحصول على العدد الإجمالي
                var totalCount = await query.CountAsync();

                // تطبيق التقسيم إلى صفحات
                var events = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (!events.Any())
                {
                    return RequestResponse<PagedResultN<EventDto>>.Success(
                        new PagedResultN<EventDto>
                        {
                            Items = new List<EventDto>(),
                            TotalCount = 0,
                            PageNumber = pageNumber,
                            PageSize = pageSize
                        },
                        $"No localized events found for type {eventType} with language {languageCode}");
                }

                var pagedResult = new PagedResultN<EventDto>
                {
                    Items = events,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return RequestResponse<PagedResultN<EventDto>>.Success(
                    pagedResult,
                    $"Localized events of type {eventType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<EventDto>>.InternalServerError($"Error retrieving localized events by type: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<EventDto>>> GetLocalizedEventsByTypeAsync(EventType eventType, string languageCode)
        {
            try
            {
                var events = await _context.Events
                                        .AsNoTracking()
                    .Where(e => e.EventType == eventType)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any())
                    .ToListAsync();

                if (!events.Any())
                {
                    return RequestResponse<List<EventDto>>.Success(
                        new List<EventDto>(),
                        $"No localized events found for type {eventType} with language {languageCode}");
                }

                return RequestResponse<List<EventDto>>.Success(
                    events,
                    $"Localized events of type {eventType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving localized events by type: {ex.Message}");
            }
        }
        public async Task<RequestResponse<EventDto>> GetEventByIdAsync(int id)
        {
            try
            {
                var eventItem = await _context.Events
                    .AsNoTracking()
                    .Where(e => e.Id == id)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums)
                        .ThenInclude(ma => ma.MediaItems)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations.Select(t => new EventTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            AgeGroup = t.AgeGroup,
                            Location = t.Location,
                        }).ToList(),
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (eventItem == null)
                    return RequestResponse<EventDto>.NotFound("Event not found");

                return RequestResponse<EventDto>.Success(eventItem, "Event retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error retrieving event: {ex.Message}");
            }
        }

        //public async Task<RequestResponse<EventDto>> CreateEventAsync(CreateEventDto createDto)
        //{
        //    try
        //    {
        //        // التحقق من التكرار بناءً على الترجمات
        //        var existingEvent = await _context.Events
        //            .AnyAsync(e => e.Translations.Any(t =>
        //                createDto.Translations.Any(ct =>
        //                    ct.LanguageCode == t.LanguageCode &&
        //                    ct.Title == t.Title)));

        //        if (existingEvent)
        //            return RequestResponse<EventDto>.Conflict("Event with similar translation already exists");

        //        var eventEntity = _mapper.Map<Event>(createDto);

        //        // إضافة الترجمات
        //        if (createDto.Translations != null)
        //        {
        //            eventEntity.Translations = createDto.Translations.Select(t => new EventTranslation
        //            {
        //                Title = t.Title,
        //                Description = t.Description,
        //                LanguageCode = t.LanguageCode
        //            }).ToList();
        //        }

        //        _context.Events.Add(eventEntity);
        //        await _context.SaveChangesAsync();

        //        var result = await _context.Events
        //            .Where(e => e.Id == eventEntity.Id)
        //            .Select(e => new EventDto
        //            {
        //                Id = e.Id,
        //                EventType = e.EventType,
        //                Location = e.Location,
        //                AgeGroup = e.AgeGroup,
        //                StartDate = e.StartDate,
        //                EventDuration = e.EventDuration,
        //                AttachmentPath = e.AttachmentPath,
        //                FileUploadDate = e.FileUploadDate,
        //                Translations = e.Translations.Select(t => new EventTranslationDto
        //                {
        //                    Title = t.Title,
        //                    Description = t.Description,
        //                    LanguageCode = t.LanguageCode
        //                }).ToList()
        //            })
        //            .FirstOrDefaultAsync();

        //        return RequestResponse<EventDto>.Success(result, "Event created successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return RequestResponse<EventDto>.InternalServerError($"Error creating event: {ex.Message}");
        //    }
        //}
        public async Task<RequestResponse<EventDto>> CreateEventAsync(CreateEventDto createDto)
        {
            try
            {
                // 🔹 إنشاء كيان الحدث من الـ DTO
                var eventEntity = _mapper.Map<Event>(createDto);

                // 🔹 إضافة الترجمات
                if (createDto.Translations != null)
                {
                    eventEntity.Translations = createDto.Translations.Select(t => new EventTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        Location = t.Location,
                        AgeGroup = t.AgeGroup,
                        
                    }).ToList();
                }

                // 🔹 إنشاء ألبوم فارغ تلقائياً لكل فعالية
                eventEntity.MediaAlbums = new List<MediaAlbum>
        {
            new MediaAlbum
            {
                Title = $"ألبوم صور {createDto.Translations?.FirstOrDefault()?.Title ?? "الفعالية"}",
                Description = $"ألبوم الصور الخاص بفعالية {createDto.Translations?.FirstOrDefault()?.Title ?? "الفعالية"}",
                Type = MediaType.Image,
                IsActive = true,
                DisplayOrder = 0,
                AlbumDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                MediaItems = new List<Media>() // ألبوم فارغ بدون صور
            }
        };

                // 🔹 حفظ الحدث في قاعدة البيانات
                _context.Events.Add(eventEntity);
                await _context.SaveChangesAsync();

                // 🔹 جلب الحدث بعد الحفظ مع جميع العلاقات
                var result = await _context.Events
                    .Where(e => e.Id == eventEntity.Id)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums)
                        .ThenInclude(ma => ma.MediaItems)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        Enddate=e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations.Select(t => new EventTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            AgeGroup = t.AgeGroup,
                            Location = t.Location,
                        }).ToList(),
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            Title = ma.Title,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            CreatedAt = ma.CreatedAt,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder,
                                Type = mi.Type,
                                CreatedAt = mi.CreatedAt
                            }).ToList()
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<EventDto>.Success(result, "Event created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error creating event: {ex.Message}");
            }
        }


        //public async Task<RequestResponse<EventDto>> UpdateEventAsync(int id, UpdateEventDto updateDto)
        //{
        //    try
        //    {
        //        var eventEntity = await _context.Events
        //            .Include(e => e.Translations)
        //            .FirstOrDefaultAsync(e => e.Id == id);

        //        if (eventEntity == null)
        //            return RequestResponse<EventDto>.NotFound("Event not found");

        //        // التحقق من التكرار (استثناء الحدث الحالي)
        //        var duplicateExists = await _context.Events
        //            .AnyAsync(e => e.Id != id &&
        //                e.Translations.Any(t =>
        //                    updateDto.Translations.Any(ut =>
        //                        ut.LanguageCode == t.LanguageCode &&
        //                        ut.Title == t.Title)));

        //        if (duplicateExists)
        //            return RequestResponse<EventDto>.Conflict("Another event with similar translation already exists");

        //        _mapper.Map(updateDto, eventEntity);

        //        // تحديث الترجمات
        //        if (updateDto.Translations != null)
        //        {
        //            _context.EventTranslations.RemoveRange(eventEntity.Translations);

        //            eventEntity.Translations = updateDto.Translations.Select(t => new EventTranslation
        //            {
        //                Title = t.Title,
        //                Description = t.Description,
        //                LanguageCode = t.LanguageCode,
        //                EventId = id
        //            }).ToList();
        //        }

        //        await _context.SaveChangesAsync();

        //        var result = await _context.Events
        //            .Where(e => e.Id == id)
        //            .Select(e => new EventDto
        //            {
        //                Id = e.Id,
        //                EventType = e.EventType,
        //                Location = e.Location,
        //                AgeGroup = e.AgeGroup,
        //                StartDate = e.StartDate,
        //                EventDuration = e.EventDuration,
        //                AttachmentPath = e.AttachmentPath,
        //                FileUploadDate = e.FileUploadDate,
        //                Translations = e.Translations.Select(t => new EventTranslationDto
        //                {
        //                    Title = t.Title,
        //                    Description = t.Description,
        //                    LanguageCode = t.LanguageCode
        //                }).ToList()
        //            })
        //            .FirstOrDefaultAsync();

        //        return RequestResponse<EventDto>.Success(result, "Event updated successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return RequestResponse<EventDto>.InternalServerError($"Error updating event: {ex.Message}");
        //    }
        //}
        //public async Task<RequestResponse<EventDto>> UpdateEventAsync(int id, UpdateEventDto updateDto)
        //{
        //    try
        //    {
        //        var eventEntity = await _context.Events
        //            .Include(e => e.Translations)
        //            .Include(e => e.MediaAlbums)
        //            .FirstOrDefaultAsync(e => e.Id == id);

        //        if (eventEntity == null)
        //            return RequestResponse<EventDto>.NotFound("Event not found");

        //        // تحديث الخصائص الأساسية
        //        eventEntity.EventType = updateDto.EventType;
        //        eventEntity.Location = updateDto.Location;
        //        eventEntity.AgeGroup = updateDto.AgeGroup;
        //        eventEntity.StartDate = updateDto.StartDate;
        //        eventEntity.EventDuration = updateDto.EventDuration;
        //        eventEntity.AttachmentPath = updateDto.AttachmentPath;
        //        eventEntity.FileUploadDate = DateTime.UtcNow;

        //        // تحديث الترجمات
        //        if (updateDto.Translations != null)
        //        {
        //            _context.EventTranslations.RemoveRange(eventEntity.Translations);
        //            eventEntity.Translations = updateDto.Translations.Select(t => new EventTranslation
        //            {
        //                Title = t.Title,
        //                Description = t.Description,
        //                LanguageCode = t.LanguageCode,
        //                EventId = id
        //            }).ToList();
        //        }

        //        // تحديث الألبومات
        //        if (updateDto.DeleteCurrentAlbums)
        //        {
        //            // حذف الألبومات الحالية
        //            _context.MediaAlbums.RemoveRange(eventEntity.MediaAlbums);
        //        }

        //        if (updateDto.MediaAlbums != null && updateDto.MediaAlbums.Any())
        //        {
        //            // إضافة ألبومات جديدة
        //            var newAlbums = updateDto.MediaAlbums.Select(albumDto => new MediaAlbum
        //            {
        //                Title = albumDto.Title,
        //                Description = albumDto.Description,
        //                CoverImageUrl = albumDto.CoverImageUrl,
        //                AlbumDate = albumDto.AlbumDate,
        //                Type = albumDto.Type,
        //                DisplayOrder = albumDto.DisplayOrder,
        //                EventId = id,
        //                IsActive = true,
        //                CreatedAt = DateTime.UtcNow
        //            }).ToList();

        //            _context.MediaAlbums.AddRange(newAlbums);
        //        }

        //        await _context.SaveChangesAsync();

        //        // جلب البيانات المحدثة
        //        var result = await GetEventByIdAsync(id);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return RequestResponse<EventDto>.InternalServerError($"Error updating event: {ex.Message}");
        //    }
        //}

        public async Task<RequestResponse<EventDto>> UpdateEventAsync(int id, UpdateEventDto updateDto)
        {
            try
            {
                var eventEntity = await _context.Events
                    .Include(e => e.Translations)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (eventEntity == null)
                    return RequestResponse<EventDto>.NotFound("Event not found");

                // تحديث الخصائص الأساسية فقط
                eventEntity.EventType = updateDto.EventType;
             
                eventEntity.StartDate = updateDto.StartDate;
                eventEntity.EndDate = updateDto.EndDate;

                eventEntity.AttachmentPath = updateDto.AttachmentPath;

                // تحديث الترجمات فقط
                if (updateDto.Translations != null)
                {
                    _context.EventTranslations.RemoveRange(eventEntity.Translations);
                    eventEntity.Translations = updateDto.Translations.Select(t => new EventTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        Location= t.Location,
                        AgeGroup = t.AgeGroup,
                        EventId = id
                    }).ToList();
                }

                await _context.SaveChangesAsync();

                // جلب البيانات المحدثة
                var result = await GetEventByIdAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error updating event: {ex.Message}");
            }
        }
   
        public async Task<MediaAlbum?> GetEventAlbumAsync(int eventId)
        {
            return await _context.MediaAlbums
                .Include(ma => ma.MediaItems)
                .FirstOrDefaultAsync(ma => ma.EventId == eventId && ma.IsActive);
        }
        public async Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToEventAsync(int eventId, List<CreateMediaDto> mediaDtos)
        {
            try
            {
                var album = await GetEventAlbumAsync(eventId);
                if (album == null)
                    return RequestResponse<List<MediaDto>>.NotFound("No active album found for this event");

                var mediaList = new List<Media>();
                var startOrder = await _context.Media
                    .Where(m => m.MediaAlbumId == album.Id)
                    .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;

                foreach (var mediaDto in mediaDtos)
                {
                    var media = _mapper.Map<Media>(mediaDto);
                    media.MediaAlbumId = album.Id;
                    media.DisplayOrder = ++startOrder;
                    media.CreatedAt = DateTime.UtcNow;

                    mediaList.Add(media);
                }

                _context.Media.AddRange(mediaList);
                await _context.SaveChangesAsync();

                // تحديث صورة الغلاف إذا كانت فارغة
                if (string.IsNullOrEmpty(album.CoverImageUrl) && mediaList.Any())
                {
                    album.CoverImageUrl = mediaList.First().Url;
                    await _context.SaveChangesAsync();
                }

                var result = _mapper.Map<List<MediaDto>>(mediaList);
                return RequestResponse<List<MediaDto>>.Success(result, "Media added successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaDto>>.InternalServerError($"Error adding media: {ex.Message}");
            }
        }
        public async Task<RequestResponse<bool>> DeleteEventAsync(int id)
        {
            try
            {
                var eventEntity = await _context.Events
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (eventEntity == null)
                    return RequestResponse<bool>.NotFound("Event not found");

                _context.Events.Remove(eventEntity);
                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Event deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting event: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<EventDto>>> GetLatestEventsAsync(string languageCode, int count = 6)
        {
            try
            {
                var events = await _context.Events.AsNoTracking()
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums)
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderByDescending(e => e.StartDate)
                    .Take(count)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        Enddate = e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                

                        // الترجمات حسب اللغة المطلوبة
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                AgeGroup = t.AgeGroup
                            }).ToList(),

                        // الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<EventDto>>.Success(events, $"Latest {count} events retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving latest events: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<EventDto>>> GetUpcomingEventsAsync(int daysAhead = 30)
        {
            try
            {
                var startDate = DateTime.UtcNow;
                var endDate = startDate.AddDays(daysAhead);

                var events = await _context.Events.AsNoTracking()
                    .Where(e => e.StartDate >= startDate && e.StartDate <= endDate)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderBy(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                     
                        StartDate = e.StartDate,
                        Enddate = e.EndDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations.Select(t => new EventTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            AgeGroup = t.AgeGroup,
                            Location = t.Location,

                        }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<EventDto>>.Success(events, "Upcoming events retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving upcoming events: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<EventDto>>> GetLocalizedUpcomingEventsAsync(string languageCode, int daysAhead = 30)
        {
            try
            {
                var startDate = DateTime.UtcNow;
                var endDate = startDate.AddDays(daysAhead);

                var events = await _context.Events.AsNoTracking()
                    .Where(e => e.StartDate >= startDate && e.StartDate <= endDate)
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums) // إضافة تضمين الألبومات
                        .ThenInclude(ma => ma.MediaItems)
                    .OrderBy(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        StartDate = e.StartDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                AgeGroup = t.AgeGroup,
                            }).ToList(),
                        // إضافة الألبومات المرتبطة
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<EventDto>>.Success(events, $"Localized upcoming events retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<EventDto>>.InternalServerError($"Error retrieving localized upcoming events: {ex.Message}");
            }
        }














        //public async Task<RequestResponse<EventDto>> GetEventByIdAsync(int id)
        //{
        //    try
        //    {
        //        var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        //        var eventItem = await _context.Events
        //            .Where(e => e.Id == id)
        //            .Include(e => e.Translations)
        //            .Include(e => e.MediaAlbums)
        //                .ThenInclude(ma => ma.MediaItems)
        //            .Select(e => new EventDto
        //            {
        //                Id = e.Id,
        //                EventType = e.EventType,
        //                Location = e.Location,
        //                AgeGroup = e.AgeGroup,
        //                StartDate = e.StartDate,
        //                EventDuration = e.EventDuration,
        //                AttachmentPath = e.AttachmentPath,
        //                Translations = e.Translations
        //                    .Where(t => t.LanguageCode == currentLang)
        //                    .Select(t => new EventTranslationDto
        //                    {
        //                        Title = t.Title,
        //                        Description = t.Description,
        //                        LanguageCode = t.LanguageCode
        //                    }).ToList(),
        //                MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
        //                {
        //                    Id = ma.Id,
        //                    CoverImageUrl = ma.CoverImageUrl,
        //                    AlbumDate = ma.AlbumDate,
        //                    Type = ma.Type,
        //                    Title = ma.Title,
        //                    IsActive = ma.IsActive,
        //                    DisplayOrder = ma.DisplayOrder,
        //                    MediaItems = ma.MediaItems.Select(mi => new MediaDto
        //                    {
        //                        Id = mi.Id,
        //                        Type = mi.Type,
        //                        Url = mi.Url,
        //                        ThumbnailUrl = mi.ThumbnailUrl,
        //                        CaptionAr = mi.CaptionAr,
        //                        DisplayOrder = mi.DisplayOrder
        //                    }).ToList()
        //                }).ToList()
        //            })
        //            .FirstOrDefaultAsync();

        //        if (eventItem == null)
        //        {
        //            return RequestResponse<EventDto>.NotFound("Event not found");
        //        }

        //        return RequestResponse<EventDto>.Success(eventItem, "Event retrieved successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return RequestResponse<EventDto>.InternalServerError($"Error retrieving event: {ex.Message}");
        //    }
        //}

        public async Task<RequestResponse<EventDto>> GetPreviousEventAsync(int currentEventId, EventType eventType)
        {
            try
            {
                var currentEvent = await _context.Events.FindAsync(currentEventId);
                if (currentEvent == null)
                    return RequestResponse<EventDto>.NotFound("Current event not found");

                var previousEvent = await _context.Events.AsNoTracking()
                    .Where(e => e.EventType == eventType && e.StartDate < currentEvent.StartDate)
                    .OrderByDescending(e => e.StartDate)
                    .FirstOrDefaultAsync();

                if (previousEvent == null)
                    return RequestResponse<EventDto>.NotFound("No previous event found");

                return await GetEventByIdAsync(previousEvent.Id);
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error retrieving previous event: {ex.Message}");
            }
        }

        public async Task<RequestResponse<EventDto>> GetNextEventAsync(int currentEventId, EventType eventType)
        {
            try
            {
                var currentEvent = await _context.Events.FindAsync(currentEventId);
                if (currentEvent == null)
                    return RequestResponse<EventDto>.NotFound("Current event not found");

                var nextEvent = await _context.Events.AsNoTracking()
                    .Where(e => e.EventType == eventType && e.StartDate > currentEvent.StartDate)
                    .OrderBy(e => e.StartDate)
                    .FirstOrDefaultAsync();

                if (nextEvent == null)
                    return RequestResponse<EventDto>.NotFound("No next event found");

                return await GetEventByIdAsync(nextEvent.Id);
            }
            catch (Exception ex)
            {
                return RequestResponse<EventDto>.InternalServerError($"Error retrieving next event: {ex.Message}");
            }
        }

        public async Task<RequestResponse<PagedResultN<EventDto>>> SearchEventsAsync(EventSearchModel searchModel)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                var query = _context.Events.AsNoTracking()
                    .Include(e => e.Translations)
                    .Include(e => e.MediaAlbums)
                        .ThenInclude(ma => ma.MediaItems)
                    .AsQueryable();

                // التصفية حسب النوع
                if (searchModel.EventType.HasValue)
                {
                    query = query.Where(e => e.EventType == searchModel.EventType.Value);
                }

                // البحث بالنص
                if (!string.IsNullOrEmpty(searchModel.SearchTerm))
                {
                    query = query.Where(e => e.Translations.Any(t =>
                        t.Title.Contains(searchModel.SearchTerm) ||
                        t.Description.Contains(searchModel.SearchTerm)));
                }

                // التصفية بالسنة
                if (searchModel.Year.HasValue)
                {
                    query = query.Where(e => e.StartDate.Year == searchModel.Year.Value);
                }

                var resultQuery = query
                    .OrderByDescending(e => e.StartDate)
                    .Select(e => new EventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType,
                        Enddate = e.EndDate,
                        StartDate = e.StartDate,
                        AttachmentPath = e.AttachmentPath,
                        Translations = e.Translations
                            .Where(t => t.LanguageCode == currentLang)
                            .Select(t => new EventTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                AgeGroup= t.AgeGroup,
                                Location = t.Location,
                            }).ToList(),
                        MediaAlbums = e.MediaAlbums.Select(ma => new MediaAlbumDto
                        {
                            Id = ma.Id,
                            CoverImageUrl = ma.CoverImageUrl,
                            AlbumDate = ma.AlbumDate,
                            Type = ma.Type,
                            Title = ma.Title,
                            IsActive = ma.IsActive,
                            DisplayOrder = ma.DisplayOrder,
                            MediaItems = ma.MediaItems.Select(mi => new MediaDto
                            {
                                Id = mi.Id,
                                Type = mi.Type,
                                Url = mi.Url,
                                ThumbnailUrl = mi.ThumbnailUrl,
                                CaptionAr = mi.CaptionAr,
                                DisplayOrder = mi.DisplayOrder
                            }).ToList()
                        }).ToList()
                    })
                    .Where(e => e.Translations.Any());

                var totalCount = await resultQuery.CountAsync();

                var events = await resultQuery
                    .Skip((searchModel.PageNumber - 1) * searchModel.PageSize)
                    .Take(searchModel.PageSize)
                    .ToListAsync();

                var pagedResult = new PagedResultN<EventDto>
                {
                    Items = events,
                    TotalCount = totalCount,
                    PageNumber = searchModel.PageNumber,
                    PageSize = searchModel.PageSize
                };

                return RequestResponse<PagedResultN<EventDto>>.Success(pagedResult, "Events search completed successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<EventDto>>.InternalServerError($"Error searching events: {ex.Message}");
            }
        }
    }
}
