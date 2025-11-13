using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class AlbumRepository : Repository<Album, int>, IAlbumRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AlbumRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
    
        public async Task<RequestResponse<List<AlbumDto>>> GetAllImageAlbumsAsync()
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.EntityType == EntityType.ImageAlbum)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, "Albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving albums: {ex.Message}");
            }
        }
    
        public async Task<RequestResponse<List<AlbumDto>>> GetAllVideosAlbumsAsync()
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.EntityType == EntityType.VideoAlbum)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, "Albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving albums: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<AlbumDto>>> GetSliderAlbumsAsync()
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.EntityType == EntityType.Section)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, "Albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving albums: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<AlbumDto>>> GetLocalizedAlbumsAsync(string languageCode)
        {
            try
            {
                var albums = await _context.Albums
                    //.Where(a => a.IsActive)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new AlbumTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .Where(a => a.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, $"Localized albums retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving localized albums: {ex.Message}");
            }
        }

        public async Task<RequestResponse<AlbumDto>> GetLocalizedAlbumByIdAsync(int id, string languageCode)
        {
            try
            {
                var album = await _context.Albums
                    .Where(a => a.Id == id)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new AlbumTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (album == null)
                    return RequestResponse<AlbumDto>.NotFound("Album not found");

                if (!album.Translations.Any())
                    return RequestResponse<AlbumDto>.NotFound($"No translation found for language {languageCode}");

                return RequestResponse<AlbumDto>.Success(album, "Localized album retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<AlbumDto>.InternalServerError($"Error retrieving localized album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<AlbumDto>> GetAlbumByIdAsync(int id)
        {
            try
            {
                var album = await _context.Albums
                    .Where(a => a.Id == id && a.IsActive)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (album == null)
                    return RequestResponse<AlbumDto>.NotFound("Album not found");

                return RequestResponse<AlbumDto>.Success(album, "Album retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<AlbumDto>.InternalServerError($"Error retrieving album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<AlbumDto>>> GetAlbumsByEntityAsync(EntityType entityType)
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.IsActive && a.EntityType == entityType )
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .ToListAsync();

                if (!albums.Any())
                {
                    return RequestResponse<List<AlbumDto>>.Success(
                        new List<AlbumDto>(),
                        $"No albums found for entity type {entityType} ");
                }

                return RequestResponse<List<AlbumDto>>.Success(
                    albums,
                    $"Albums for entity type {entityType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving albums by entity: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<AlbumDto>>> GetLocalizedAlbumsByEntityAsync(EntityType entityType, int entityId, string languageCode)
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.IsActive && a.EntityType == entityType && a.EntityId == entityId)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new AlbumTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .Where(a => a.Translations.Any())
                    .ToListAsync();

                if (!albums.Any())
                {
                    return RequestResponse<List<AlbumDto>>.Success(
                        new List<AlbumDto>(),
                        $"No localized albums found for entity type {entityType} with ID {entityId} and language {languageCode}");
                }

                return RequestResponse<List<AlbumDto>>.Success(
                    albums,
                    $"Localized albums for entity type {entityType} with ID {entityId} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving localized albums by entity: {ex.Message}");
            }
        }

        public async Task<RequestResponse<AlbumDto>> CreateAlbumAsync(CreateAlbumDto createDto)
        {
            try
            {
                // التحقق من التكرار بناءً على الترجمات
                var existingAlbum = await _context.Albums
                    .AnyAsync(a => a.Translations.Any(t =>
                        createDto.Translations.Any(ct =>
                            ct.LanguageCode == t.LanguageCode &&
                            ct.Title == t.Title)) && a.IsActive);

                if (existingAlbum)
                    return RequestResponse<AlbumDto>.Conflict("Album with similar translation already exists");

                var album = _mapper.Map<Album>(createDto);
                album.CreatedAt = DateTime.UtcNow;
                album.IsActive = true;

                // إضافة الترجمات
                if (createDto.Translations != null)
                {
                    album.Translations = createDto.Translations.Select(t => new AlbumTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode
                    }).ToList();
                }

                // إضافة MediaItems
                if (createDto.MediaItems != null)
                {
                    album.MediaItems = createDto.MediaItems.Select(m => new MediaItem
                    {
                        Type = m.Type,
                        Url = m.Url,
                        ThumbnailUrl = m.ThumbnailUrl,
                        Caption = m.Caption,
                        DisplayOrder = m.DisplayOrder,
                        FileSize = m.FileSize,
                        Dimensions = m.Dimensions,
                        Duration = m.Duration,
                        CreatedAt = DateTime.UtcNow
                    }).ToList();
                }

                _context.Albums.Add(album);
                await _context.SaveChangesAsync();

                var result = await _context.Albums
                    .Where(a => a.Id == album.Id)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<AlbumDto>.Success(result, "Album created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<AlbumDto>.InternalServerError($"Error creating album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<AlbumDto>> UpdateAlbumAsync(int id, UpdateAlbumDto updateDto)
        {
            try
            {
                var album = await _context.Albums
                    .FirstOrDefaultAsync(a => a.Id == id && a.IsActive);

                if (album == null)
                    return RequestResponse<AlbumDto>.NotFound("Album not found");

                // التحقق من التكرار (استثناء الألبوم الحالي)
                var duplicateExists = await _context.Albums
                    .AnyAsync(a => a.Id != id &&
                        a.Translations.Any(t =>
                            updateDto.Translations.Any(ut =>
                                ut.LanguageCode == t.LanguageCode &&
                                ut.Title == t.Title)) &&
                        a.IsActive);

                if (duplicateExists)
                    return RequestResponse<AlbumDto>.Conflict("Another album with similar translation already exists");

                _mapper.Map(updateDto, album);
                album.UpdatedAt = DateTime.UtcNow;

                // تحديث الترجمات
                if (updateDto.Translations != null)
                {
                    _context.AlbumTranslations.RemoveRange(album.Translations);

                    album.Translations = updateDto.Translations.Select(t => new AlbumTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        AlbumId = id
                    }).ToList();
                }

                await _context.SaveChangesAsync();

                var result = await _context.Albums
                    .Where(a => a.Id == id)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<AlbumDto>.Success(result, "Album updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<AlbumDto>.InternalServerError($"Error updating album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<bool>> DeleteAlbumAsync(int id)
        {
            try
            {
                var album = await _context.Albums
                    .FirstOrDefaultAsync(a => a.Id == id && a.IsActive);

                if (album == null)
                    return RequestResponse<bool>.NotFound("Album not found");

                album.IsActive = false;
                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Album deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<AlbumDto>>> GetActiveAlbumsAsync()
        {
            try
            {
                var albums = await _context.Albums
                    .Where(a => a.IsActive)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, "Active albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Error retrieving active albums: {ex.Message}");
            }
        }
        // إضافة صورة جديدة للـ Slider
        public async Task<RequestResponse<AlbumDto>> AddSliderImageAsync(CreateAlbumDto createDto, List<CreateMediaItemDto> mediaItemsDto)
        {
            try
            {
                // البحث عن قسم الـ Slider
                var sliderSection = await _context.Sections
                    .FirstOrDefaultAsync(s => s.Category == SectionType.Slider && s.IsActive);

                // إذا لم يوجد قسم slider، إنشاء واحد جديد
                if (sliderSection == null)
                {
                    sliderSection = new Section
                    {
                        Category = SectionType.Slider,
                        IsActive = true,
                        ImageUrl = null,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Sections.Add(sliderSection);
                    await _context.SaveChangesAsync();
                }

                // التحقق من التكرار بناءً على الترجمات
                var existingAlbum = await _context.Albums
                    .AnyAsync(a => a.SectionId == sliderSection.Id &&
                                  a.Translations.Any(t =>
                                      createDto.Translations.Any(ct =>
                                          ct.LanguageCode == t.LanguageCode &&
                                          ct.Title == t.Title)));

                if (existingAlbum)
                    return RequestResponse<AlbumDto>.Conflict("Slider image with similar translation already exists");

                var album = _mapper.Map<Album>(createDto);

                // تعيين الخصائص الأساسية للألبوم
                album.EntityType = EntityType.Section;
                album.EntityId = sliderSection.Id;
                album.SectionId = sliderSection.Id;
                album.IsActive = true;
                album.CreatedAt = DateTime.UtcNow;

                // إذا لم يتم تحديد ترتيب، ضعه في النهاية
                if (album.DisplayOrder == null || album.DisplayOrder == 0)
                {
                    var maxOrder = await _context.Albums
                        .Where(a => a.SectionId == sliderSection.Id)
                        .MaxAsync(a => (int?)a.DisplayOrder) ?? 0;
                    album.DisplayOrder = maxOrder + 1;
                }

                // إضافة الترجمات
                if (createDto.Translations != null)
                {
                    album.Translations = createDto.Translations.Select(t => new AlbumTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode
                    }).ToList();
                }

                // إضافة MediaItems للألبوم
                if (mediaItemsDto != null && mediaItemsDto.Any())
                {
                    album.MediaItems = mediaItemsDto.Select((m, index) => new MediaItem
                    {
                        Type = m.Type,
                        Url = m.Url,
                        ThumbnailUrl = m.ThumbnailUrl,
                        Caption = m.Caption,
                        DisplayOrder = (m.DisplayOrder != 0 ? m.DisplayOrder : index + 1),
                        FileSize = m.FileSize,
                        Dimensions = m.Dimensions,
                        Duration = m.Duration,
                        CreatedAt = DateTime.UtcNow
                    }).ToList();
                }

                _context.Albums.Add(album);
                await _context.SaveChangesAsync();

                var result = await GetAlbumDtoByIdAsync(album.Id);
                return RequestResponse<AlbumDto>.Success(result, "Slider image added successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<AlbumDto>.InternalServerError($"Failed to add slider image: {ex.Message}");
            }
        }

        // حذف صورة من الـ Slider
        public async Task<RequestResponse<bool>> RemoveSliderImageAsync(int albumId)
        {
            try
            {
                var album = await _context.Albums
                    .Include(a => a.Section)
                    .Include(a => a.MediaItems)
                    .FirstOrDefaultAsync(a => a.Id == albumId &&
                                           a.Section != null &&
                                           a.Section.Category == SectionType.Slider);

                if (album == null)
                    return RequestResponse<bool>.NotFound("Slider image not found");

                // حذف MediaItems المرتبطة أولاً
                _context.MediaItems.RemoveRange(album.MediaItems);

                // ثم حذف الألبوم
                _context.Albums.Remove(album);

                await _context.SaveChangesAsync();
                return RequestResponse<bool>.Success(true, "Slider image removed successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Failed to remove slider image: {ex.Message}");
            }
        }

        // تعديل ترتيب عرض صورة معينة في الـ Slider
        public async Task<RequestResponse<bool>> UpdateSliderDisplayOrderAsync(int albumId, int displayOrder)
        {
            try
            {
                var album = await _context.Albums
                    .Include(a => a.Section)
                    .FirstOrDefaultAsync(a => a.Id == albumId &&
                                           a.Section != null &&
                                           a.Section.Category == SectionType.Slider);

                if (album == null)
                    return RequestResponse<bool>.NotFound("Slider image not found");

                album.DisplayOrder = displayOrder;
                album.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return RequestResponse<bool>.Success(true, "Slider display order updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Failed to update slider display order: {ex.Message}");
            }
        }

        // إعادة ترتيب جميع صور الـ Slider
        public async Task<RequestResponse<bool>> ReorderSliderImagesAsync(List<int> albumIdsInOrder)
        {
            try
            {
                var albums = await _context.Albums
                    .Include(a => a.Section)
                    .Where(a => albumIdsInOrder.Contains(a.Id) &&
                               a.Section != null &&
                               a.Section.Category == SectionType.Slider)
                    .ToListAsync();

                if (!albums.Any())
                    return RequestResponse<bool>.NotFound("No slider images found");

                for (int i = 0; i < albumIdsInOrder.Count; i++)
                {
                    var album = albums.FirstOrDefault(a => a.Id == albumIdsInOrder[i]);
                    if (album != null)
                    {
                        album.DisplayOrder = i + 1;
                        album.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                return RequestResponse<bool>.Success(true, "Slider images reordered successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Failed to reorder slider images: {ex.Message}");
            }
        }

        // الحصول على جميع ألبومات الـ Slider
        public async Task<RequestResponse<List<AlbumDto>>> GetSliderAlbumsAsync(bool includeInactive = false)
        {
            try
            {
                var query = _context.Albums
                    .Include(a => a.Section)
                    .Include(a => a.MediaItems)
                    .Include(a => a.Translations)
                    .Where(a => a.Section != null && a.Section.Category == SectionType.Slider);

                if (!includeInactive)
                {
                    query = query.Where(a => a.IsActive);
                }

                var albums = await query
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.CreatedAt)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        //SectionId = a.SectionId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations.Select(t => new AlbumTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, "Slider albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Failed to retrieve slider albums: {ex.Message}");
            }
        }

        // الحصول على ألبومات الـ Slider مع الترجمة
        public async Task<RequestResponse<List<AlbumDto>>> GetLocalizedSliderAlbumsAsync(string languageCode, bool includeInactive = false)
        {
            try
            {
                var query = _context.Albums
                    .Include(a => a.Section)
                    .Include(a => a.MediaItems)
                    .Include(a => a.Translations)
                    .Where(a => a.Section != null && a.Section.Category == SectionType.Slider);

                if (!includeInactive)
                {
                    query = query.Where(a => a.IsActive);
                }

                var albums = await query
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.CreatedAt)
                    .Select(a => new AlbumDto
                    {
                        Id = a.Id,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        //SectionId = a.SectionId,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        Translations = a.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new AlbumTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            Caption = m.Caption,
                            DisplayOrder = m.DisplayOrder,
                            FileSize = m.FileSize,
                            Dimensions = m.Dimensions,
                            Duration = m.Duration
                        }).ToList()
                    })
                    .Where(a => a.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<AlbumDto>>.Success(albums, $"Localized slider albums retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<AlbumDto>>.InternalServerError($"Failed to retrieve localized slider albums: {ex.Message}");
            }
        }

        // تفعيل/تعطيل ألبوم الـ Slider
        public async Task<RequestResponse<bool>> ToggleSliderAlbumStatusAsync(int albumId)
        {
            try
            {
                var album = await _context.Albums
                    .Include(a => a.Section)
                    .FirstOrDefaultAsync(a => a.Id == albumId &&
                                           a.Section != null &&
                                           a.Section.Category == SectionType.Slider);

                if (album == null)
                    return RequestResponse<bool>.NotFound("Slider album not found");

                album.IsActive = !album.IsActive;
                album.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var status = album.IsActive ? "activated" : "deactivated";
                return RequestResponse<bool>.Success(true, $"Slider album {status} successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Failed to toggle slider album status: {ex.Message}");
            }
        }

        // طريقة مساعدة للحصول على AlbumDto بواسطة ID
        private async Task<AlbumDto> GetAlbumDtoByIdAsync(int id)
        {
            return await _context.Albums
                .Where(a => a.Id == id)
                .Select(a => new AlbumDto
                {
                    Id = a.Id,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    //SectionId = a.SectionId,
                    CoverImageUrl = a.CoverImageUrl,
                    AlbumDate = a.AlbumDate,
                    IsActive = a.IsActive,
                    DisplayOrder = a.DisplayOrder,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                    Translations = a.Translations.Select(t => new AlbumTranslationDto
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode
                    }).ToList(),
                    MediaItems = a.MediaItems.OrderBy(m => m.DisplayOrder).Select(m => new MediaItemDto
                    {
                        Id = m.Id,
                        Type = m.Type,
                        Url = m.Url,
                        ThumbnailUrl = m.ThumbnailUrl,
                        Caption = m.Caption,
                        DisplayOrder = m.DisplayOrder,
                        FileSize = m.FileSize,
                        Dimensions = m.Dimensions,
                        Duration = m.Duration
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}

