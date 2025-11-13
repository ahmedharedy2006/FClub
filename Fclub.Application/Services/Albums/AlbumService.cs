using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Albums
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<AlbumService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly AppDbContext _context;

        public AlbumService(
          AppDbContext Context,
            IAlbumRepository albumRepository,
            ICurrentUserService currentUserService,
            ILogger<AlbumService> logger,
            IAppLocalizer localizer)
        {
            _context = Context;
            _albumRepository = albumRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<List<AlbumDto>> GetLocalizedAlbumsAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized albums for language: {Language}", currentLang);

                var result = await _albumRepository.GetLocalizedAlbumsAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized albums for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<AlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized albums for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized albums");
                return new List<AlbumDto>();
            }
        }
        
        public async Task<AlbumDto?> GetAlbumByIdAsync(int id)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized album by ID: {AlbumId} for language: {Language}", id, currentLang);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid album ID: {AlbumId}", id);
                    return null;
                }

                var result = await _albumRepository.GetLocalizedAlbumByIdAsync(id, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized album {AlbumId} for language {Language}: {Message}",
                        id, currentLang, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized album {AlbumId} for language {Language}", id, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized album by ID");
                return null;
            }
        }

        public async Task<List<AlbumDto>> GetAlbumsByEntityAsync(EntityType entityType)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized albums for entity type: {EntityType}, ID: {EntityId} for language: {Language}",
                    entityType, currentLang);

                var result = await _albumRepository.GetAlbumsByEntityAsync(entityType);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("No localized albums found for entity type: {EntityType}, ID: {EntityId} and language: {Language}",
                        entityType, currentLang);
                    return new List<AlbumDto>();
                }

                _logger.LogDebug("Successfully retrieved {Count} localized albums for entity type {EntityType}, ID {EntityId} for language {Language}",
                    result.Data.Count, entityType,  currentLang);

                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized albums for entity type: {EntityType}",
                    entityType);
                return new List<AlbumDto>();
            }
        }

        public async Task<List<AlbumDto>> GetAllImageAlbumsForAdminAsync()
        {
            try
            {
                _logger.LogDebug("Getting all albums for admin (with all translations)");

                var result = await _albumRepository.GetAllImageAlbumsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve albums for admin: {Message}", result.Message);
                    return new List<AlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} albums for admin", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving albums for admin");
                return new List<AlbumDto>();
            }
        }
        public async Task<List<AlbumDto>> GetAllVideosAlbumsForAdminAsync()
        {
            try
            {
                _logger.LogDebug("Getting all albums for admin (with all translations)");

                var result = await _albumRepository.GetAllVideosAlbumsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve albums for admin: {Message}", result.Message);
                    return new List<AlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} albums for admin", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving albums for admin");
                return new List<AlbumDto>();
            }
        }

        public async Task<List<AlbumDto>> GetActiveAlbumsAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting active localized albums for language: {Language}", currentLang);

                var result = await _albumRepository.GetLocalizedAlbumsAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve active localized albums for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<AlbumDto>();
                }

                // تصفية الألبومات النشطة فقط (يتم تصفيتها بالفعل في الـ Repository)
                var activeAlbums = result.Data.Where(a => a.IsActive).ToList();

                _logger.LogInformation("Successfully retrieved {Count} active localized albums for language {Language}",
                    activeAlbums.Count, currentLang);
                return activeAlbums;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active localized albums");
                return new List<AlbumDto>();
            }
        }

        public async Task<RequestResponse<int>> CreateAlbumAsync(CreateAlbumDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new album");

                // 1. التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateAlbum: Create DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["AlbumDataRequired"]);
                }

                // 2. التحقق من البيانات المطلوبة
                if (createDto.Translations == null || !createDto.Translations.Any())
                {
                    _logger.LogWarning("CreateAlbum: Album translations are required");
                    return RequestResponse<int>.BadRequest(_localizer["AlbumTranslationsRequired"]);
                }

                // 3. التحقق من صحة MediaItems إذا كانت موجودة
                if (createDto.MediaItems != null && createDto.MediaItems.Any())
                {
                    foreach (var mediaItem in createDto.MediaItems)
                    {
                        if (string.IsNullOrWhiteSpace(mediaItem.Url))
                        {
                            _logger.LogWarning("CreateAlbum: Media item URL is required");
                            return RequestResponse<int>.BadRequest(_localizer["MediaItemUrlRequired"]);
                        }
                    }
                }

                // 4. استدعاء Repository لإنشاء الألبوم
                var result = await _albumRepository.CreateAlbumAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateAlbum: Failed to create album - {Message}", result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                // 5. الحصول على الكيان الكامل بعد الإنشاء
                _logger.LogInformation("CreateAlbum: Successfully created album {AlbumId}", result.Data.Id);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["AlbumCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateAlbum: Unexpected error creating album");
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedAlbumCreationError"]);
            }
        }

        public async Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateAlbumDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating album {AlbumId}", albumId);

                // 1. التحقق من صحة المدخلات
                if (albumId <= 0)
                {
                    _logger.LogWarning("UpdateAlbum: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateAlbum: Update DTO is null for album {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["AlbumDataRequired"]);
                }

                // 2. استدعاء Repository للتحديث
                var result = await _albumRepository.UpdateAlbumAsync(albumId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateAlbum: Failed to update album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                // 3. الحصول على الكيان المحدث
                _logger.LogInformation("UpdateAlbum: Successfully updated album {AlbumId}", albumId);

                return RequestResponse<bool>.Ok(
                    result.IsSuccess,
                    _localizer["AlbumUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateAlbum: Unexpected error updating album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedAlbumUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Deleting album {AlbumId}", albumId);

                // 1. التحقق من صحة المدخلات
                if (albumId <= 0)
                {
                    _logger.LogWarning("DeleteAlbum: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                // 2. استدعاء Repository للحذف
                var result = await _albumRepository.DeleteAlbumAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteAlbum: Failed to delete album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteAlbum: Successfully deleted album {AlbumId}", albumId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["AlbumDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteAlbum: Unexpected error deleting album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedAlbumDeletionError"]);
            }
        }
        // إضافة صورة جديدة للـ Slider
        public async Task<Album> AddSliderImageAsync(Album album, List<MediaItem> mediaItems)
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

                // إضافة MediaItems للألبوم
                if (mediaItems != null && mediaItems.Any())
                {
                    foreach (var mediaItem in mediaItems)
                    {
                        mediaItem.Album = album;
                        mediaItem.CreatedAt = DateTime.UtcNow;

                        // إذا لم يتم تحديد ترتيب للوسائط
                        if (mediaItem.DisplayOrder == null || mediaItem.DisplayOrder == 0)
                        {
                            var maxMediaOrder = album.MediaItems?.Max(m => m.DisplayOrder) ?? 0;
                            mediaItem.DisplayOrder = maxMediaOrder + 1;
                        }
                    }
                    album.MediaItems = mediaItems;
                }

                _context.Albums.Add(album);
                await _context.SaveChangesAsync();

                // إعادة تحميل الألبوم مع البيانات المرتبطة
                return await _context.Albums
                    .Include(a => a.Section)
                    .Include(a => a.MediaItems)
                    .Include(a => a.Translations)
                    .FirstOrDefaultAsync(a => a.Id == album.Id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add slider image: {ex.Message}", ex);
            }
        }

        // حذف صورة من الـ Slider
        public async Task<bool> RemoveSliderImageAsync(int albumId)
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
                    return false;

                // حذف MediaItems المرتبطة أولاً
                _context.MediaItems.RemoveRange(album.MediaItems);

                // ثم حذف الألبوم
                _context.Albums.Remove(album);

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to remove slider image: {ex.Message}", ex);
            }
        }

        // تعديل ترتيب عرض صورة معينة في الـ Slider
        public async Task<bool> UpdateSliderDisplayOrderAsync(int albumId, int displayOrder)
        {
            try
            {
                var album = await _context.Albums
                    .Include(a => a.Section)
                    .FirstOrDefaultAsync(a => a.Id == albumId &&
                                           a.Section != null &&
                                           a.Section.Category == SectionType.Slider);

                if (album == null)
                    return false;

                album.DisplayOrder = displayOrder;
                album.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update slider display order: {ex.Message}", ex);
            }
        }

        // إعادة ترتيب جميع صور الـ Slider
        public async Task<bool> ReorderSliderImagesAsync(List<int> albumIdsInOrder)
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
                    return false;

                // التحقق من أن جميع الألبومات المطلوبة موجودة
                if (albums.Count != albumIdsInOrder.Count)
                    return false;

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
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to reorder slider images: {ex.Message}", ex);
            }
        }

        // الحصول على جميع ألبومات الـ Slider
        public async Task<List<Album>> GetSliderAlbumsAsync(bool includeInactive = false)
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

                return await query
                    .OrderBy(a => a.DisplayOrder)
                    .ThenByDescending(a => a.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve slider albums: {ex.Message}", ex);
            }
        }

        //// الحصول على ألبوم بواسطة ID
        //public async Task<Album?> GetAlbumByIdAsync(int id)
        //{
        //    try
        //    {
        //        return await _context.Albums
        //            .Include(a => a.Section)
        //            .Include(a => a.MediaItems)
        //            .Include(a => a.Translations)
        //            .FirstOrDefaultAsync(a => a.Id == id);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Failed to retrieve album by ID: {ex.Message}", ex);
        //    }
        //}

        // تفعيل/تعطيل ألبوم
        public async Task<bool> ToggleAlbumStatusAsync(int albumId)
        {
            try
            {
                var album = await _context.Albums.FindAsync(albumId);
                if (album == null)
                    return false;

                album.IsActive = !album.IsActive;
                album.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to toggle album status: {ex.Message}", ex);
            }
        }

        // طريقة إضافية للحصول على ألبومات الـ Slider النشطة فقط
        public async Task<List<Album>> GetActiveSliderAlbumsAsync()
        {
            return await GetSliderAlbumsAsync(false);
        }

        // طريقة إضافية للبحث عن ألبوم slider بواسطة MediaItem
        public async Task<Album?> GetSliderAlbumByMediaItemAsync(int mediaItemId)
        {
            try
            {
                return await _context.Albums
                    .Include(a => a.Section)
                    .Include(a => a.MediaItems)
                    .Include(a => a.Translations)
                    .Where(a => a.Section != null &&
                               a.Section.Category == SectionType.Slider &&
                               a.MediaItems.Any(m => m.Id == mediaItemId))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve slider album by media item: {ex.Message}", ex);
            }
        }

    }
}
