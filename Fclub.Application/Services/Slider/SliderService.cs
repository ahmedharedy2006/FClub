using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.DTOS.Slider;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Slider
{
    public class SliderService : ISliderService
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<SliderService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public SliderService(
            ISliderRepository sliderRepository,
            ICurrentUserService currentUserService,
            ILogger<SliderService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _sliderRepository = sliderRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }

        public async Task<List<MediaAlbumDto>> GetAllAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                _logger.LogDebug("Getting all {Type} slider albums", type);

                var result = await _sliderRepository.GetAllAlbumsByTypeAsync(type);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve {Type} slider albums: {Message}", type, result.Message);
                    return new List<MediaAlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} {Type} slider albums", result.Data.Count, type);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {Type} slider albums", type);
                return new List<MediaAlbumDto>();
            }
        }
        
        public async Task<MediaAlbumDto?> GetAlbumWithMediaAsync()
        {
            try
            {
                _logger.LogDebug("Getting slider album with media");

              

                var result = await _sliderRepository.GetAlbumWithMediaAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve slider album");
                    return null;
                }

                _logger.LogDebug("Successfully retrieved slider album ");
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving slider album by ID");
                return null;
            }
        }
        public async Task<MediaAlbumDto?> GetOrCreateAlbumWithMediaAsync()
        {
            try
            {
                _logger.LogDebug("Getting slider album with media");



                var result = await _sliderRepository.GetOrCreateAlbumWithMediaAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve slider album");
                    return null;
                }

                _logger.LogDebug("Successfully retrieved slider album ");
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving slider album by ID");
                return null;
            }
        }

        public async Task<RequestResponse<int>> CreateAlbumAsync(CreateMediaAlbumDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new slider album");

                // التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateSliderAlbum: Create DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["SliderAlbumDataRequired"]);
                }

                // التحقق من النوع
                if (!Enum.IsDefined(typeof(MediaType), createDto.Type))
                {
                    _logger.LogWarning("CreateSliderAlbum: Invalid media type {MediaType}", createDto.Type);
                    return RequestResponse<int>.BadRequest(_localizer["InvalidMediaType"]);
                }

                var result = await _sliderRepository.CreateAlbumAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateSliderAlbum: Failed to create slider album - {Message}", result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                _logger.LogInformation("CreateSliderAlbum: Successfully created slider album {AlbumId}", result.Data.Id);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["SliderAlbumCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateSliderAlbum: Unexpected error creating slider album");
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedSliderAlbumCreationError"]);
            }
        }

        public async Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating slider album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("UpdateSliderAlbum: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateSliderAlbum: Update DTO is null for slider album {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["SliderAlbumDataRequired"]);
                }

                var result = await _sliderRepository.UpdateAlbumAsync(albumId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateSliderAlbum: Failed to update slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateSliderAlbum: Successfully updated slider album {AlbumId}", albumId);

                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SliderAlbumUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateSliderAlbum: Unexpected error updating slider album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSliderAlbumUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Deleting slider album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("DeleteSliderAlbum: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                var result = await _sliderRepository.DeleteAlbumAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteSliderAlbum: Failed to delete slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteSliderAlbum: Successfully deleted slider album {AlbumId}", albumId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SliderAlbumDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteSliderAlbum: Unexpected error deleting slider album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSliderAlbumDeletionError"]);
            }
        }

        public async Task<RequestResponse<int>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto)
        {
            try
            {
                _logger.LogDebug("Adding media to slider album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("AddMediaToSliderAlbum: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<int>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                if (createDto == null)
                {
                    _logger.LogWarning("AddMediaToSliderAlbum: Create media DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["MediaDataRequired"]);
                }

                if (string.IsNullOrWhiteSpace(createDto.Url))
                {
                    _logger.LogWarning("AddMediaToSliderAlbum: Media URL is required");
                    return RequestResponse<int>.BadRequest(_localizer["MediaUrlRequired"]);
                }

                var result = await _sliderRepository.AddMediaToAlbumAsync(albumId, createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("AddMediaToSliderAlbum: Failed to add media to slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                _logger.LogInformation("AddMediaToSliderAlbum: Successfully added media {MediaId} to slider album {AlbumId}", result.Data.Id, albumId);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["MediaAddedToSliderSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddMediaToSliderAlbum: Unexpected error adding media to slider album {AlbumId}", albumId);
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedSliderMediaAdditionError"]);
            }
        }

        public async Task<RequestResponse<bool>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating slider media {MediaId}", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("UpdateSliderMedia: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidMediaId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateSliderMedia: Update DTO is null for media {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["MediaDataRequired"]);
                }

                var result = await _sliderRepository.UpdateMediaAsync(mediaId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateSliderMedia: Failed to update slider media {MediaId} - {Message}", mediaId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateSliderMedia: Successfully updated slider media {MediaId}", mediaId);

                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SliderMediaUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateSliderMedia: Unexpected error updating slider media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSliderMediaUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId)
        {
            try
            {
                _logger.LogDebug("Deleting slider media {MediaId}", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("DeleteSliderMedia: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidMediaId"]);
                }

                var result = await _sliderRepository.DeleteMediaAsync(mediaId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteSliderMedia: Failed to delete slider media {MediaId} - {Message}", mediaId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteSliderMedia: Successfully deleted slider media {MediaId}", mediaId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SliderMediaDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteSliderMedia: Unexpected error deleting slider media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSliderMediaDeletionError"]);
            }
        }

        public async Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder)
        {
            try
            {
                _logger.LogDebug("Reordering media in slider album {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("ReorderSliderMedia: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                if (mediaIdsInOrder == null || !mediaIdsInOrder.Any())
                {
                    _logger.LogWarning("ReorderSliderMedia: Media IDs list is empty");
                    return RequestResponse<bool>.BadRequest(_localizer["MediaIdsRequired"]);
                }

                var result = await _sliderRepository.ReorderMediaAsync(albumId, mediaIdsInOrder);

                if (!result.IsSuccess)
                {
                    _logger.LogError("ReorderSliderMedia: Failed to reorder media in slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("ReorderSliderMedia: Successfully reordered {Count} media items in slider album {AlbumId}",
                    mediaIdsInOrder.Count, albumId);

                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SliderMediaReorderedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ReorderSliderMedia: Unexpected error reordering media in slider album {AlbumId}", albumId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSliderMediaReorderError"]);
            }
        }

        public async Task<List<MediaAlbumDto>> GetActiveAlbumsByTypeAsync(MediaType type)
        {
            try
            {
                _logger.LogDebug("Getting active {Type} slider albums", type);

                var result = await _sliderRepository.GetActiveAlbumsByTypeAsync(type);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve active {Type} slider albums: {Message}", type, result.Message);
                    return new List<MediaAlbumDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} active {Type} slider albums", result.Data.Count, type);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active {Type} slider albums", type);
                return new List<MediaAlbumDto>();
            }
        }

        public async Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Getting slider album by ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("GetSliderAlbumById: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<MediaAlbumDto>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                var result = await _sliderRepository.GetAlbumByIdAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("GetSliderAlbumById: Failed to retrieve slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<MediaAlbumDto>.Fail(result.Message);
                }

                if (result.Data == null)
                {
                    _logger.LogWarning("GetSliderAlbumById: Slider album not found with ID {AlbumId}", albumId);
                    return RequestResponse<MediaAlbumDto>.NotFound(_localizer["SliderAlbumNotFound"]);
                }

                _logger.LogDebug("GetSliderAlbumById: Successfully retrieved slider album {AlbumId}", albumId);
                return RequestResponse<MediaAlbumDto>.Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSliderAlbumById: Unexpected error retrieving slider album {AlbumId}", albumId);
                return RequestResponse<MediaAlbumDto>.InternalServerError(_localizer["UnexpectedSliderAlbumRetrievalError"]);
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId)
        {
            try
            {
                _logger.LogDebug("Getting media by slider album ID: {AlbumId}", albumId);

                if (albumId <= 0)
                {
                    _logger.LogWarning("GetMediaBySliderAlbumId: Invalid slider album ID {AlbumId}", albumId);
                    return RequestResponse<List<MediaDto>>.BadRequest(_localizer["InvalidSliderAlbumId"]);
                }

                var result = await _sliderRepository.GetMediaByAlbumIdAsync(albumId);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("GetMediaBySliderAlbumId: Failed to retrieve media for slider album {AlbumId} - {Message}", albumId, result.Message);
                    return RequestResponse<List<MediaDto>>.Fail(result.Message);
                }

                _logger.LogInformation("GetMediaBySliderAlbumId: Successfully retrieved {Count} media items for slider album {AlbumId}",
                    result.Data?.Count ?? 0, albumId);

                return RequestResponse<List<MediaDto>>.Ok(result.Data ?? new List<MediaDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMediaBySliderAlbumId: Unexpected error retrieving media for slider album {AlbumId}", albumId);
                return RequestResponse<List<MediaDto>>.InternalServerError(_localizer["UnexpectedSliderMediaRetrievalError"]);
            }
        }

        public async Task<RequestResponse<List<MediaAlbumDto>>> GetActiveSlidersAsync()
        {
            try
            {
                _logger.LogDebug("Getting active sliders");

                var result = await _sliderRepository.GetActiveSlidersAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve active sliders: {Message}", result.Message);
                    return RequestResponse<List<MediaAlbumDto>>.Fail(result.Message);
                }

                _logger.LogInformation("Successfully retrieved {Count} active sliders", result.Data.Count);
                return RequestResponse<List<MediaAlbumDto>>.Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active sliders");
                return RequestResponse<List<MediaAlbumDto>>.InternalServerError(_localizer["UnexpectedSlidersRetrievalError"]);
            }
        }
    }
}
