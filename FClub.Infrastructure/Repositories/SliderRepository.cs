using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.MediaCenter;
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
    public class SliderRepository : Repository<Media, int>, ISliderRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SliderRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<RequestResponse<List<MediaAlbumDto>>> GetAllAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                var albums = await _context.MediaAlbums
                    .Where(a => a.Type == type && a.EventId == null && a.AlbumType == AlbumType.Slider)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new MediaAlbumDto
                    {
                        Id = a.Id,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        Type = a.Type,
                        Title = a.Title,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        MediaItems = a.MediaItems
                            .Where(m => m.Type == type)
                            .OrderBy(m => m.DisplayOrder)
                            .Select(m => new MediaDto
                            {
                                Id = m.Id,
                                Type = m.Type,
                                Url = m.Url,
                                ThumbnailUrl = m.ThumbnailUrl,
                                CaptionAr = m.CaptionAr,
                                CaptionEn = m.CaptionEn,

                                DisplayOrder = m.DisplayOrder,
                                CreatedAt = m.CreatedAt,
                                UpdatedAt = m.UpdatedAt
                            }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<MediaAlbumDto>>.Success(albums, $"{type} albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaAlbumDto>>.InternalServerError($"Error retrieving {type} albums: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaAlbumDto>> CreateAlbumAsync(CreateMediaAlbumDto createDto)
        {
            try
            {
                // التحقق من عدم وجود ألبوم بنفس النوع والترتيب
                var existingAlbum = await _context.MediaAlbums
                    .AnyAsync(a => a.Type == createDto.Type && a.DisplayOrder == createDto.DisplayOrder && a.IsActive && a.AlbumType == AlbumType.Slider);

                var album = _mapper.Map<MediaAlbum>(createDto);
                album.CreatedAt = DateTime.UtcNow;
                album.IsActive = true;
                album.Title = createDto.Title;
                album.AlbumType = AlbumType.Slider;

                _context.MediaAlbums.Add(album);
                await _context.SaveChangesAsync();

                var result = await GetAlbumDtoByIdAsync(album.Id);
                return RequestResponse<MediaAlbumDto>.Success(result, "Slider album created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaAlbumDto>.InternalServerError($"Error creating slider album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaAlbumDto>> GetAlbumWithMediaAsync()
        {
            try
            {
                var album = await _context.MediaAlbums.Include(a => a.MediaItems)
                    .Where(a => a.CourseId == null && a.EventId == null && a.AlbumType == AlbumType.Slider)
                    .Select(a => new MediaAlbumDto
                    {
                        Id = a.Id,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        Type = a.Type,
                        Title = a.Title,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        MediaItems = a.MediaItems
                            .OrderBy(m => m.DisplayOrder)
                            .Select(m => new MediaDto
                            {
                                Id = m.Id,
                                Type = m.Type,
                                Url = m.Url,
                                ThumbnailUrl = m.ThumbnailUrl,
                                CaptionAr = m.CaptionAr,
                                CaptionEn = m.CaptionEn,
                                DisplayOrder = m.DisplayOrder,
                                CreatedAt = m.CreatedAt,
                                UpdatedAt = m.UpdatedAt
                            }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (album == null)
                    return RequestResponse<MediaAlbumDto>.NotFound("Slider album not found");

                return RequestResponse<MediaAlbumDto>.Success(album, "Slider album retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaAlbumDto>.InternalServerError($"Error retrieving slider album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaAlbumDto>> GetOrCreateAlbumWithMediaAsync()
        {
            try
            {
                var album = await _context.MediaAlbums.Include(a => a.MediaItems)
                    .Where(a => a.CourseId == null && a.EventId == null && a.AlbumType == AlbumType.Slider)
                    .Select(a => new MediaAlbumDto
                    {
                        Id = a.Id,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        Type = a.Type,
                        Title = a.Title,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        MediaItems = a.MediaItems
                            .OrderBy(m => m.DisplayOrder)
                            .Select(m => new MediaDto
                            {
                                Id = m.Id,
                                Type = m.Type,
                                Url = m.Url,
                                ThumbnailUrl = m.ThumbnailUrl,
                                CaptionAr = m.CaptionAr,
                                CaptionEn = m.CaptionEn,
                                DisplayOrder = m.DisplayOrder,
                                CreatedAt = m.CreatedAt,
                                UpdatedAt = m.UpdatedAt
                            }).ToList()
                    })
                    .FirstOrDefaultAsync();

                // إذا لم يوجد ألبوم، قم بإنشاء واحد جديد
                if (album == null)
                {
                    var newAlbum = new MediaAlbum
                    {
                        Title = "Slider Album",
                        AlbumType = AlbumType.Slider,
                        IsActive = true,
                        DisplayOrder = 0,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        
                    };

                    _context.MediaAlbums.Add(newAlbum);
                    await _context.SaveChangesAsync();

                    // إعادة تحميل الألبوم مع DTO
                    album = new MediaAlbumDto
                    {
                        Id = newAlbum.Id,
                        CoverImageUrl = newAlbum.CoverImageUrl,
                        AlbumDate = newAlbum.AlbumDate,
                        Type = newAlbum.Type,
                        Title = newAlbum.Title,
                        IsActive = newAlbum.IsActive,
                        DisplayOrder = newAlbum.DisplayOrder,
                        CreatedAt = newAlbum.CreatedAt,
                        UpdatedAt = newAlbum.UpdatedAt,
                        MediaItems = new List<MediaDto>()
                    };

                    return RequestResponse<MediaAlbumDto>.Success(album, "New slider album created successfully");
                }

                return RequestResponse<MediaAlbumDto>.Success(album, "Slider album retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaAlbumDto>.InternalServerError($"Error retrieving or creating slider album: {ex.Message}");
            }
        }
        public async Task<RequestResponse<MediaAlbumDto>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto)
        {
            try
            {
                // جلب الألبوم مع الوسائط الحالية
                var album = await _context.MediaAlbums
                    .Include(a => a.MediaItems)
                    .FirstOrDefaultAsync(a => a.Id == albumId && a.IsActive && a.AlbumType == AlbumType.Slider);

                if (album == null)
                    return RequestResponse<MediaAlbumDto>.NotFound("Slider album not found");

                // تحديث خصائص الألبوم الأساسية
                _mapper.Map(updateDto, album);
                album.UpdatedAt = DateTime.UtcNow;

                // تحديث الوسائط إذا كانت موجودة في الـ DTO
                if (updateDto.MediaItems != null)
                {
                    await UpdateAlbumMediaAsync(album, updateDto.MediaItems);
                }

                await _context.SaveChangesAsync();

                var result = await GetAlbumDtoByIdAsync(albumId);
                return RequestResponse<MediaAlbumDto>.Success(result, "Slider album updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaAlbumDto>.InternalServerError($"Error updating slider album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId)
        {
            try
            {
                var album = await _context.MediaAlbums
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == albumId && a.AlbumType == AlbumType.Slider);

                if (album == null)
                {
                    return RequestResponse<MediaAlbumDto>.NotFound("Slider album not found");
                }

                var albumDto = _mapper.Map<MediaAlbumDto>(album);

                return RequestResponse<MediaAlbumDto>.Ok(albumDto);
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaAlbumDto>.Fail("Error retrieving slider album");
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId)
        {
            try
            {
                // التحقق من وجود الألبوم أولاً
                var albumExists = await _context.MediaAlbums
                    .AnyAsync(a => a.Id == albumId && a.AlbumType == AlbumType.Slider);

                if (!albumExists)
                {
                    return RequestResponse<List<MediaDto>>.NotFound("Slider album not found");
                }

                var mediaItems = await _context.MediaItems
                    .AsNoTracking()
                    .Where(m => m.AlbumId == albumId)
                    .OrderBy(m => m.DisplayOrder)
                    .ThenBy(m => m.Id)
                    .ToListAsync();

                var mediaDtos = _mapper.Map<List<MediaDto>>(mediaItems);

                return RequestResponse<List<MediaDto>>.Ok(mediaDtos);
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaDto>>.Fail("Error retrieving slider media items");
            }
        }

        private async Task UpdateAlbumMediaAsync(MediaAlbum album, List<UpdateMediaItemDto> mediaDtos)
        {
            var existingMediaIds = album.MediaItems.Select(m => m.Id).ToList();
            var updatedMediaIds = mediaDtos.Where(m => m.Id > 0 && !m.IsDeleted).Select(m => m.Id).ToList();

            // حذف الوسائط المفقودة
            var mediaToDelete = album.MediaItems
                .Where(m => !updatedMediaIds.Contains(m.Id))
                .ToList();

            foreach (var media in mediaToDelete)
            {
                _context.Media.Remove(media);
            }

            // تحديث الوسائط الحالية وإضافة الجديدة
            foreach (var mediaDto in mediaDtos)
            {
                if (mediaDto.IsDeleted)
                {
                    var mediaToRemove = album.MediaItems.FirstOrDefault(m => m.Id == mediaDto.Id);
                    if (mediaToRemove != null)
                    {
                        _context.Media.Remove(mediaToRemove);
                    }
                    continue;
                }

                if (mediaDto.Id > 0)
                {
                    // تحديث الوسائط الموجودة
                    var existingMedia = album.MediaItems.FirstOrDefault(m => m.Id == mediaDto.Id);
                    if (existingMedia != null)
                    {
                        _mapper.Map(mediaDto, existingMedia);
                        existingMedia.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    // إضافة وسائط جديدة
                    var newMedia = _mapper.Map<Media>(mediaDto);
                    newMedia.MediaAlbumId = album.Id;
                    newMedia.CreatedAt = DateTime.UtcNow;
                    album.MediaItems.Add(newMedia);
                }
            }
        }

        public async Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId)
        {
            try
            {
                var album = await _context.MediaAlbums
                    .Include(a => a.MediaItems)
                    .FirstOrDefaultAsync(a => a.Id == albumId && a.AlbumType == AlbumType.Slider);

                if (album == null)
                    return RequestResponse<bool>.NotFound("Slider album not found");

                // حذف جميع MediaItems المرتبطة أولاً
                _context.Media.RemoveRange(album.MediaItems);

                // ثم حذف الألبوم
                _context.MediaAlbums.Remove(album);

                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Slider album and associated media deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting slider album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaDto>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto)
        {
            try
            {
                var album = await _context.MediaAlbums
                    .FirstOrDefaultAsync(a => a.Id == albumId && a.IsActive && a.AlbumType == AlbumType.Slider);

                if (album == null)
                    return RequestResponse<MediaDto>.NotFound("Slider album not found or inactive");

                // التحقق من أن نوع الوسائط يتطابق مع نوع الألبوم
                if (createDto.Type != album.Type)
                    return RequestResponse<MediaDto>.BadRequest("Media type must match slider album type");

                var media = _mapper.Map<Media>(createDto);
                media.MediaAlbumId = albumId;
                media.CreatedAt = DateTime.UtcNow;

                // إذا لم يتم تحديد الترتيب، ضعه في النهاية
                if (media.DisplayOrder == 0)
                {
                    var maxOrder = await _context.Media
                        .Where(m => m.MediaAlbumId == albumId)
                        .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;
                    media.DisplayOrder = maxOrder + 1;
                }

                _context.Media.Add(media);
                await _context.SaveChangesAsync();

                var result = _mapper.Map<MediaDto>(media);
                return RequestResponse<MediaDto>.Success(result, "Media added to slider album successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaDto>.InternalServerError($"Error adding media to slider album: {ex.Message}");
            }
        }

        public async Task<RequestResponse<MediaDto>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto)
        {
            try
            {
                var media = await _context.Media
                    .FirstOrDefaultAsync(m => m.Id == mediaId);

                if (media == null)
                    return RequestResponse<MediaDto>.NotFound("Media not found");

                _mapper.Map(updateDto, media);
                media.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var result = _mapper.Map<MediaDto>(media);
                return RequestResponse<MediaDto>.Success(result, "Slider media updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<MediaDto>.InternalServerError($"Error updating slider media: {ex.Message}");
            }
        }

        public async Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId)
        {
            try
            {
                var media = await _context.Media
                    .FirstOrDefaultAsync(m => m.Id == mediaId);

                if (media == null)
                    return RequestResponse<bool>.NotFound("Slider media not found");

                _context.Media.Remove(media);
                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Slider media deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting slider media: {ex.Message}");
            }
        }

        public async Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder)
        {
            try
            {
                var mediaItems = await _context.Media
                    .Where(m => m.MediaAlbumId == albumId && mediaIdsInOrder.Contains(m.Id))
                    .ToListAsync();

                if (!mediaItems.Any())
                    return RequestResponse<bool>.NotFound("No slider media items found for reordering");

                // تحديث ترتيب كل عنصر
                for (int i = 0; i < mediaIdsInOrder.Count; i++)
                {
                    var media = mediaItems.FirstOrDefault(m => m.Id == mediaIdsInOrder[i]);
                    if (media != null)
                    {
                        media.DisplayOrder = i + 1;
                        media.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                return RequestResponse<bool>.Success(true, "Slider media reordered successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error reordering slider media: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<MediaAlbumDto>>> GetActiveAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                var albums = await _context.MediaAlbums
                    .Where(a => a.Type == type && a.IsActive && a.EventId == null && a.AlbumType == AlbumType.Slider)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new MediaAlbumDto
                    {
                        Id = a.Id,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        Type = a.Type,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        MediaItems = a.MediaItems
                            .Where(m => m.Type == type)
                            .OrderBy(m => m.DisplayOrder)
                            .Select(m => new MediaDto
                            {
                                Id = m.Id,
                                Type = m.Type,
                                Url = m.Url,
                                ThumbnailUrl = m.ThumbnailUrl,
                                CaptionAr = m.CaptionAr,
                                CaptionEn = m.CaptionEn,
                                DisplayOrder = m.DisplayOrder,
                                CreatedAt = m.CreatedAt,
                                UpdatedAt = m.UpdatedAt
                            }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<MediaAlbumDto>>.Success(albums, $"Active {type} slider albums retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaAlbumDto>>.InternalServerError($"Error retrieving active {type} slider albums: {ex.Message}");
            }
        }

        private async Task<MediaAlbumDto?> GetAlbumDtoByIdAsync(int id)
        {
            return await _context.MediaAlbums
                .Where(a => a.Id == id && a.AlbumType == AlbumType.Slider)
                .Select(a => new MediaAlbumDto
                {
                    Id = a.Id,
                    CoverImageUrl = a.CoverImageUrl,
                    AlbumDate = a.AlbumDate,
                    Type = a.Type,
                    IsActive = a.IsActive,
                    DisplayOrder = a.DisplayOrder,
                    CreatedAt = a.CreatedAt,
                    Title = a.Title,
                    UpdatedAt = a.UpdatedAt,
                    MediaItems = a.MediaItems
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MediaDto
                        {
                            Id = m.Id,
                            Type = m.Type,
                            Url = m.Url,
                            ThumbnailUrl = m.ThumbnailUrl,
                            CaptionAr = m.CaptionAr,
                            CaptionEn = m.CaptionEn,
                            DisplayOrder = m.DisplayOrder,
                            CreatedAt = m.CreatedAt,
                            UpdatedAt = m.UpdatedAt
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // طرق إضافية خاصة بالـ Slider
        public async Task<RequestResponse<List<MediaAlbumDto>>> GetActiveSlidersAsync()
        {
            try
            {
                var sliders = await _context.MediaAlbums
                    .Where(a => a.AlbumType == AlbumType.Slider && a.IsActive && a.EventId == null)
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.AlbumDate)
                    .Select(a => new MediaAlbumDto
                    {
                        Id = a.Id,
                        CoverImageUrl = a.CoverImageUrl,
                        AlbumDate = a.AlbumDate,
                        Type = a.Type,
                        Title = a.Title,
                        IsActive = a.IsActive,
                        DisplayOrder = a.DisplayOrder,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt,
                        MediaItems = a.MediaItems
                            .OrderBy(m => m.DisplayOrder)
                            .Select(m => new MediaDto
                            {
                                Id = m.Id,
                                Type = m.Type,
                                Url = m.Url,
                                ThumbnailUrl = m.ThumbnailUrl,
                                CaptionAr = m.CaptionAr,
                                CaptionEn = m.CaptionEn,
                                DisplayOrder = m.DisplayOrder,
                                CreatedAt = m.CreatedAt,
                                UpdatedAt = m.UpdatedAt
                            }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<MediaAlbumDto>>.Success(sliders, "Active sliders retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaAlbumDto>>.InternalServerError($"Error retrieving active sliders: {ex.Message}");
            }
        }
    }
}
