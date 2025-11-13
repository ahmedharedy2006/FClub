using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.Videos;
using FClub.Domain.Entities;
using FClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class VideoRepository : Repository<Video, int>, IVideoRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VideoRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<int> GetTotalVideosCountAsync()
        {
            return await _context.Videos.CountAsync();
        }
        public async Task<RequestResponse<List<VideoDto>>> GetAllVideosAsync(int pageNumber, int pageSize)
        {
            try
            {
                var query = _context.Videos.AsNoTracking()
                    .OrderByDescending(v => v.CreatedAt)
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Url = v.Url,
                        TitleAr = v.TitleAr,
                        TitleEn = v.TitleEn,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt,
                        IsActive = v.IsActive
                    });

                var totalCount = await query.CountAsync();

                var pagedVideos = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return RequestResponse<List<VideoDto>>.Success(pagedVideos, "Videos retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<VideoDto>>.InternalServerError($"Error retrieving videos: {ex.Message}");
            }
        }
        public async Task<RequestResponse<PagedResultN<VideoDto>>> GetPagedVideosAsync(int pageNumber, int pageSize)
        {
            try
            {
                var query = _context.Videos.AsNoTracking()
                    .OrderByDescending(v => v.CreatedAt)
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Url = v.Url,
                        TitleAr = v.TitleAr,
                        TitleEn = v.TitleEn,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt,
                        IsActive = v.IsActive
                    });

                // الحصول على العدد الكلي
                var totalCount = await query.CountAsync();

                // الحصول على البيانات المصفاة
                var pagedVideos = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var result = new PagedResultN<VideoDto>
                {
                    Items = pagedVideos,
                    TotalCount = totalCount
                };

                return RequestResponse<PagedResultN<VideoDto>>.Success(result, "Videos retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<VideoDto>>.InternalServerError($"Error retrieving videos: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<VideoDto>>> GetActiveVideosAsync()
        {
            try
            {
                var videos = await _context.Videos.AsNoTracking()
                    .Where(v => v.IsActive)
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Url = v.Url,
                        TitleAr = v.TitleAr,
                        TitleEn = v.TitleEn,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt,
                        IsActive = v.IsActive
                    })
                    .OrderByDescending(v => v.CreatedAt)
                    .ToListAsync();

                return RequestResponse<List<VideoDto>>.Success(videos, "Active videos retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<VideoDto>>.InternalServerError($"Error retrieving active videos: {ex.Message}");
            }
        }

        public async Task<RequestResponse<VideoDto>> GetVideoByIdAsync(int id)
        {
            try
            {
                var video = await _context.Videos.AsNoTracking()
                    .Where(v => v.Id == id)
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Url = v.Url,
                        TitleAr = v.TitleAr,
                        TitleEn = v.TitleEn,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt,
                        IsActive = v.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (video == null)
                    return RequestResponse<VideoDto>.NotFound("Video not found");

                return RequestResponse<VideoDto>.Success(video, "Video retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<VideoDto>.InternalServerError($"Error retrieving video: {ex.Message}");
            }
        }

        public async Task<RequestResponse<VideoDto>> CreateVideoAsync(CreateVideoDto createDto)
        {
            try
            {
                // Check if video with same URL already exists
                var existingVideo = await _context.Videos
                    .FirstOrDefaultAsync(v => v.Url == createDto.Url);

                if (existingVideo != null)
                    return RequestResponse<VideoDto>.Conflict("Video with same URL already exists");

                var video = new Video
                {
                    Url = createDto.Url,
                    TitleAr = createDto.TitleAr,
                    TitleEn = createDto.TitleEn,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Videos.Add(video);
                await _context.SaveChangesAsync();

                var result = new VideoDto
                {
                    Id = video.Id,
                    Url = video.Url,
                    TitleAr = video.TitleAr,
                    TitleEn = video.TitleEn,
                    CreatedAt = video.CreatedAt,
                    UpdatedAt = video.UpdatedAt,
                    IsActive = video.IsActive
                };

                return RequestResponse<VideoDto>.Success(result, "Video created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<VideoDto>.InternalServerError($"Error creating video: {ex.Message}");
            }
        }

        public async Task<RequestResponse<VideoDto>> UpdateVideoAsync(int id, UpdateVideoDto updateDto)
        {
            try
            {
                var video = await _context.Videos
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (video == null)
                    return RequestResponse<VideoDto>.NotFound("Video not found");

                // Update properties if provided
                if (!string.IsNullOrEmpty(updateDto.Url))
                    video.Url = updateDto.Url;

                if (!string.IsNullOrEmpty(updateDto.TitleAr))
                    video.TitleAr = updateDto.TitleAr;

                if (!string.IsNullOrEmpty(updateDto.TitleEn))
                    video.TitleEn = updateDto.TitleEn;

                video.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var result = new VideoDto
                {
                    Id = video.Id,
                    Url = video.Url,
                    TitleAr = video.TitleAr,
                    TitleEn = video.TitleEn,
                    CreatedAt = video.CreatedAt,
                    UpdatedAt = video.UpdatedAt,
                    IsActive = video.IsActive
                };

                return RequestResponse<VideoDto>.Success(result, "Video updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<VideoDto>.InternalServerError($"Error updating video: {ex.Message}");
            }
        }

        public async Task<RequestResponse<bool>> DeleteVideoAsync(int id)
        {
            try
            {
                var video = await _context.Videos
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (video == null)
                    return RequestResponse<bool>.NotFound("Video not found");

                // Soft delete
                video.IsActive = false;
                video.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Video deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting video: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<VideoDto>>> SearchVideosAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return RequestResponse<List<VideoDto>>.BadRequest("Search term is required");

                var videos = await _context.Videos.AsNoTracking()
                    .Where(v => v.IsActive &&
                               (v.TitleAr.Contains(searchTerm) ||
                                v.TitleEn.Contains(searchTerm) ||
                                v.Url.Contains(searchTerm)))
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Url = v.Url,
                        TitleAr = v.TitleAr,
                        TitleEn = v.TitleEn,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt,
                        IsActive = v.IsActive
                    })
                    .OrderByDescending(v => v.CreatedAt)
                    .ToListAsync();

                return RequestResponse<List<VideoDto>>.Success(videos, $"Found {videos.Count} videos matching '{searchTerm}'");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<VideoDto>>.InternalServerError($"Error searching videos: {ex.Message}");
            }
        }
    }
}
