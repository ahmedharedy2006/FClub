using FClub.Application.Common;
using FClub.Domain.DTOS.Videos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IVideoService
    {
        Task<PagedResult<VideoDto>> GetAllVideosAsync(int pageNumber=1, int pageSize=10);
        Task<List<VideoDto>> GetActiveVideosAsync();
        Task<VideoDto?> GetVideoByIdAsync(int id);
        Task<RequestResponse<VideoDto>> CreateVideoAsync(CreateVideoDto createDto);
        Task<RequestResponse<VideoDto>> UpdateVideoAsync(int id, UpdateVideoDto updateDto);
        Task<RequestResponse<bool>> DeleteVideoAsync(int id);
        Task<List<VideoDto>> SearchVideosAsync(string searchTerm);
        Task<List<VideoDto>> GetLocalizedVideosAsync();
    }
}
