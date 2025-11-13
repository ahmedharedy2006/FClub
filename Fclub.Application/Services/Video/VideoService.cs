using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Videos;
using FClub.Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Video
{

    public class VideoService : IVideoService
    {
        private readonly IVideoRepository _videoRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<VideoService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;
        private readonly MemoryCache _cache;

        public VideoService(
            IVideoRepository videoRepository,
            ICurrentUserService currentUserService,
            ILogger<VideoService> logger,
            IAppLocalizer localizer,
            IMapper mapper,
            MemoryCache cache)
        {
            _videoRepository = videoRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<PagedResult<VideoDto>> GetAllVideosAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogDebug("Getting paged videos");

                var cacheKey = $"videos_page_{pageNumber}_size_{pageSize}";
                if (_cache.TryGetValue(cacheKey, out PagedResult<VideoDto> cachedResult))
                {
                    _logger.LogDebug("Returning cached videos");
                    return cachedResult;
                }

                // الحصول على البيانات مع TotalCount الصحيح
                var videosResult = await _videoRepository.GetPagedVideosAsync(pageNumber, pageSize);

                if (!videosResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve videos: {Message}", videosResult.Message);
                    return new PagedResult<VideoDto>();
                }

                var result = new PagedResult<VideoDto>
                {
                    Items = videosResult.Data.Items,
                    TotalCount = videosResult.Data.TotalCount, // استخدام TotalCount الصحيح
                    PageSize = pageSize,
                    PageNumber = pageNumber
                };

                // التخزين المؤقت
                _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

                _logger.LogInformation("Successfully retrieved {Count} videos out of {Total}",
                    result.Items.Count(), result.TotalCount);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving videos");
                return new PagedResult<VideoDto>();
            }
        }




        public async Task<List<VideoDto>> GetActiveVideosAsync()
        {
            try
            {
                _logger.LogDebug("Getting active videos");

                var result = await _videoRepository.GetActiveVideosAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve active videos: {Message}", result.Message);
                    return new List<VideoDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} active videos", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active videos");
                return new List<VideoDto>();
            }
        }

        public async Task<VideoDto?> GetVideoByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug("Getting video by ID: {VideoId}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid video ID: {VideoId}", id);
                    return null;
                }

                var result = await _videoRepository.GetVideoByIdAsync(id);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve video {VideoId}: {Message}", id, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved video {VideoId}", id);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving video by ID: {VideoId}", id);
                return null;
            }
        }

        public async Task<RequestResponse<VideoDto>> CreateVideoAsync(CreateVideoDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new video");

                // Validation
                if (createDto == null)
                {
                    _logger.LogWarning("CreateVideo: Create DTO is null");
                    return RequestResponse<VideoDto>.BadRequest(_localizer["VideoDataRequired"]);
                }

                // Additional validation can be added here
                if (string.IsNullOrWhiteSpace(createDto.Url))
                {
                    return RequestResponse<VideoDto>.BadRequest(_localizer["VideoUrlRequired"]);
                }

                var result = await _videoRepository.CreateVideoAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateVideo: Failed to create video - {Message}", result.Message);
                    return RequestResponse<VideoDto>.Fail(result.Message);
                }

                _logger.LogInformation("CreateVideo: Successfully created video {VideoId}", result.Data.Id);
                return RequestResponse<VideoDto>.Ok(
                    result.Data,
                    _localizer["VideoCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateVideo: Unexpected error creating video");
                return RequestResponse<VideoDto>.InternalServerError(_localizer["UnexpectedVideoCreationError"]);
            }
        }

        public async Task<RequestResponse<VideoDto>> UpdateVideoAsync(int videoId, UpdateVideoDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating video {VideoId}", videoId);

                if (videoId <= 0)
                {
                    _logger.LogWarning("UpdateVideo: Invalid video ID {VideoId}", videoId);
                    return RequestResponse<VideoDto>.BadRequest(_localizer["InvalidVideoId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateVideo: Update DTO is null for video {VideoId}", videoId);
                    return RequestResponse<VideoDto>.BadRequest(_localizer["VideoDataRequired"]);
                }

                var result = await _videoRepository.UpdateVideoAsync(videoId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateVideo: Failed to update video {VideoId} - {Message}", videoId, result.Message);
                    return RequestResponse<VideoDto>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateVideo: Successfully updated video {VideoId}", videoId);
                return RequestResponse<VideoDto>.Ok(
                    result.Data,
                    _localizer["VideoUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateVideo: Unexpected error updating video {VideoId}", videoId);
                return RequestResponse<VideoDto>.InternalServerError(_localizer["UnexpectedVideoUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteVideoAsync(int videoId)
        {
            try
            {
                _logger.LogDebug("Deleting video {VideoId}", videoId);

                if (videoId <= 0)
                {
                    _logger.LogWarning("DeleteVideo: Invalid video ID {VideoId}", videoId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidVideoId"]);
                }

                var result = await _videoRepository.DeleteVideoAsync(videoId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteVideo: Failed to delete video {VideoId} - {Message}", videoId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteVideo: Successfully deleted video {VideoId}", videoId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["VideoDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteVideo: Unexpected error deleting video {VideoId}", videoId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedVideoDeletionError"]);
            }
        }

        public async Task<List<VideoDto>> SearchVideosAsync(string searchTerm)
        {
            try
            {
                _logger.LogDebug("Searching videos with term: {SearchTerm}", searchTerm);

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    _logger.LogWarning("Search term is empty");
                    return new List<VideoDto>();
                }

                var result = await _videoRepository.SearchVideosAsync(searchTerm);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to search videos: {Message}", result.Message);
                    return new List<VideoDto>();
                }

                _logger.LogInformation("Found {Count} videos matching '{SearchTerm}'", result.Data.Count, searchTerm);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching videos with term: {SearchTerm}", searchTerm);
                return new List<VideoDto>();
            }
        }

        public async Task<List<VideoDto>> GetLocalizedVideosAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized videos for language: {Language}", currentLang);

                var result = await _videoRepository.GetActiveVideosAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized videos: {Message}", result.Message);
                    return new List<VideoDto>();
                }

                // Here you can add localization logic if needed
                // For example, selecting title based on current language
                var localizedVideos = result.Data.Select(v => new VideoDto
                {
                    Id = v.Id,
                    Url = v.Url,
                    TitleAr = v.TitleAr,
                    TitleEn = v.TitleEn,
                    CreatedAt = v.CreatedAt,
                    UpdatedAt = v.UpdatedAt,
                    IsActive = v.IsActive
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} localized videos for language {Language}",
                    localizedVideos.Count, currentLang);

                return localizedVideos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized videos");
                return new List<VideoDto>();
            }
        }
    }
}
