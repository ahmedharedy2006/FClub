using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using FClub.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.MediaCenter
{

    public class MediaService : IMediaService
    {
        private readonly IMediaRepository _mediaRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<MediaService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public MediaService(
            IMediaRepository mediaRepository,
            ILogger<MediaService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _mediaRepository = mediaRepository;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }
        public async Task<Common.PagedResultN<MediaAlbumDto>> GetPaginatedAlbumsByTypeAsync(
        MediaType type,
        int pageNumber = 1,
        int pageSize = 10)
        {
            try
            {
                _logger.LogDebug("Getting paginated {Type} albums - Page: {Page}, Size: {Size}",
                    type, pageNumber, pageSize);

                var result = await _mediaRepository.GetPaginatedAlbumsByTypeAsync(type, pageNumber, pageSize);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve {Type} albums: {Message}", type, result.Message);
                    return new Common.PagedResultN<MediaAlbumDto>();
                }



                return new Common.PagedResultN<MediaAlbumDto>
                {
                    Items = result.Data.Items,
                    PageNumber = result.Data.PageNumber,
                    PageSize = result.Data.PageSize,
                    TotalCount = result.Data.TotalCount,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {Type} albums", type);
                return new Common.PagedResultN<MediaAlbumDto>();
            }
        }
        public async Task<List<MediaAlbumDto>> GetAllAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                _logger.LogDebug("Getting all {Type} albums", type);

                var result = await _mediaRepository.GetAllAlbumsByTypeAsync(type);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve {Type} albums: {Message}", type, result.Message);
                    return new List<MediaAlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} {Type} albums", result.Data.Count, type);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {Type} albums", type);
                return new List<MediaAlbumDto>();
            }
        }
        public async Task<List<MediaAlbumDto>> GetLatestAlbumsAsync(int count)
        {
            try
            {
                
                var result = await _mediaRepository.GetLatestAlbumsAsync(count);

                if (!result.IsSuccess)
                {
                    return new List<MediaAlbumDto>();
                }

                return result.Data;
            }
            catch (Exception ex)
            {
                return new List<MediaAlbumDto>();
            }
        }

        public async Task<MediaAlbumDto?> GetAlbumWithMediaAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Getting album with media by ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("Invalid album ID: {AlbumId}", albumId);
                    return null;
                }

                var result = await _mediaRepository.GetAlbumWithMediaAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve album {AlbumId}: {Message}", albumId, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved album {AlbumId}", albumId);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving album by ID");
                return null;
            }
        }

        public async Task<RequestResponse<int>> CreateAlbumAsync(CreateMediaAlbumDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new media album");

                // التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateAlbum: Create DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["AlbumDataRequired"]);
                }

                // التحقق من النوع
                if (!Enum.IsDefined(typeof(MediaType), createDto.Type))
                {
                    _logger.LogWarning("CreateAlbum: Invalid media type {MediaType}", createDto.Type);
                    return RequestResponse<int>.BadRequest(_localizer["InvalidMediaType"]);
                }

                var result = await _mediaRepository.CreateAlbumAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateAlbum: Failed to create album - {Message}", result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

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

        public async Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating album {AlbumId}", albumId);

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

                var result = await _mediaRepository.UpdateAlbumAsync(albumId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateAlbum: Failed to update album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateAlbum: Successfully updated album {AlbumId}", albumId);

                return RequestResponse<bool>.Ok(
                    true,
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

                if (albumId <= 0)
                {
                    _logger.LogWarning("DeleteAlbum: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                var result = await _mediaRepository.DeleteAlbumAsync(albumId);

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

        public async Task<RequestResponse<int>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto)
        {
            try
            {
                _logger.LogDebug("Adding media to album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("AddMediaToAlbum: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<int>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                if (createDto == null)
                {
                    _logger.LogWarning("AddMediaToAlbum: Create media DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["MediaDataRequired"]);
                }

                if (string.IsNullOrWhiteSpace(createDto.Url))
                {
                    _logger.LogWarning("AddMediaToAlbum: Media URL is required");
                    return RequestResponse<int>.BadRequest(_localizer["MediaUrlRequired"]);
                }

                var result = await _mediaRepository.AddMediaToAlbumAsync(albumId, createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("AddMediaToAlbum: Failed to add media to album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                _logger.LogInformation("AddMediaToAlbum: Successfully added media {MediaId} to album {AlbumId}", result.Data.Id, albumId);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["MediaAddedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddMediaToAlbum: Unexpected error adding media to album {AlbumId}", albumId);
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedMediaAdditionError"]);
            }
        }

        public async Task<RequestResponse<bool>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating media {MediaId}", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("UpdateMedia: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidMediaId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateMedia: Update DTO is null for media {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["MediaDataRequired"]);
                }

                var result = await _mediaRepository.UpdateMediaAsync(mediaId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateMedia: Failed to update media {MediaId} - {Message}", mediaId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateMedia: Successfully updated media {MediaId}", mediaId);

                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["MediaUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateMedia: Unexpected error updating media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedMediaUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId)
        {
            try
            {
                _logger.LogDebug("Deleting media {MediaId}", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("DeleteMedia: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidMediaId"]);
                }

                var result = await _mediaRepository.DeleteMediaAsync(mediaId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteMedia: Failed to delete media {MediaId} - {Message}", mediaId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteMedia: Successfully deleted media {MediaId}", mediaId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["MediaDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteMedia: Unexpected error deleting media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedMediaDeletionError"]);
            }
        }

        public async Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder)
        {
            try
            {
                _logger.LogDebug("Reordering media in album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("ReorderMedia: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                if (mediaIdsInOrder == null || !mediaIdsInOrder.Any())
                {
                    _logger.LogWarning("ReorderMedia: Media IDs list is empty");
                    return RequestResponse<bool>.BadRequest(_localizer["MediaIdsRequired"]);
                }

                var result = await _mediaRepository.ReorderMediaAsync(albumId, mediaIdsInOrder);

                if (!result.IsSuccess)
                {
                    _logger.LogError("ReorderMedia: Failed to reorder media in album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("ReorderMedia: Successfully reordered {Count} media items in album {AlbumId}",
                    mediaIdsInOrder.Count, albumId);

                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["MediaReorderedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ReorderMedia: Unexpected error reordering media in album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedMediaReorderError"]);
            }
        }

        public async Task<List<MediaAlbumDto>> GetActiveAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                _logger.LogDebug("Getting active {Type} albums", type);

                var result = await _mediaRepository.GetActiveAlbumsByTypeAsync(type);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve active {Type} albums: {Message}", type, result.Message);
                    return new List<MediaAlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} active {Type} albums", result.Data.Count, type);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active {Type} albums", type);
                return new List<MediaAlbumDto>();
            }
        }
 
        public async Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Getting album by ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("GetAlbumById: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<MediaAlbumDto>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                var result = await _mediaRepository.GetAlbumByIdAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("GetAlbumById: Failed to retrieve album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<MediaAlbumDto>.Fail(result.Message);
                }

                if (result.Data == null)
                {
                    _logger.LogWarning("GetAlbumById: Album not found with ID {AlbumId}", albumId);
                    return RequestResponse<MediaAlbumDto>.NotFound(_localizer["AlbumNotFound"]);
                }

                _logger.LogDebug("GetAlbumById: Successfully retrieved album {AlbumId}", albumId);
                return RequestResponse<MediaAlbumDto>.Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAlbumById: Unexpected error retrieving album {AlbumId}", albumId);
                return RequestResponse<MediaAlbumDto>.InternalServerError(_localizer["UnexpectedAlbumRetrievalError"]);
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Getting media by album ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("GetMediaByAlbumId: Invalid album ID {AlbumId}", albumId);
                    return RequestResponse<List<MediaDto>>.BadRequest(_localizer["InvalidAlbumId"]);
                }

                var result = await _mediaRepository.GetMediaByAlbumIdAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("GetMediaByAlbumId: Failed to retrieve media for album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<List<MediaDto>>.Fail(result.Message);
                }

                _logger.LogInformation("GetMediaByAlbumId: Successfully retrieved {Count} media items for album {AlbumId}",
                    result.Data?.Count ?? 0, albumId);

                return RequestResponse<List<MediaDto>>.Ok(result.Data ?? new List<MediaDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMediaByAlbumId: Unexpected error retrieving media for album {AlbumId}", albumId);
                return RequestResponse<List<MediaDto>>.InternalServerError(_localizer["UnexpectedMediaRetrievalError"]);
            }
        }

        public async Task<FClub.Domain.DTOS.Filter.PagedResultN<MediaDto>> GetAlbumWithMediaPagedAsync(int albumId, int pageNumber = 1, int pageSize =10)
        {
            try
            {
                _logger.LogDebug("Getting album with media by ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("Invalid album ID: {AlbumId}", albumId);
                    return null;
                }

                var result = await _mediaRepository.GetAlbumWithMediaPagedAsync(albumId,pageNumber,pageSize);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve album {AlbumId}: {Message}", albumId, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved album {AlbumId}", albumId);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving album by ID");
                return null;
            }
        }

        //public async Task<RequestResponse<bool>> ToggleAlbumStatusAsync(int albumId)
        //{
        //    try
        //    {
        //        _logger.LogDebug("Toggling status for album {AlbumId}", albumId);

        //        if (albumId <= 0)
        //        {
        //            _logger.LogWarning("ToggleAlbumStatus: Invalid album ID {AlbumId}", albumId);
        //            return RequestResponse<bool>.BadRequest(_localizer["InvalidAlbumId"]);
        //        }

        //        var result = await _mediaRepository.ToggleAlbumStatusAsync(albumId);

        //        if (!result.IsSuccess)
        //        {
        //            _logger.LogError("ToggleAlbumStatus: Failed to toggle album status {AlbumId} - {Message}", albumId, result.Message);
        //            return RequestResponse<bool>.Fail(result.Message);
        //        }

        //        _logger.LogInformation("ToggleAlbumStatus: Successfully toggled album status {AlbumId}", albumId);
        //        return RequestResponse<bool>.Ok(
        //            true,
        //            _localizer["AlbumStatusUpdatedSuccessfully"]);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "ToggleAlbumStatus: Unexpected error toggling album status {AlbumId}", albumId);
        //        return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedAlbumStatusToggleError"]);
        //    }
        //}
    }
}

