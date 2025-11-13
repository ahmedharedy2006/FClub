using FClub.Domain.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.Videos;
using FClub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface IVideoRepository : IRepository<Video, int>
    {
        Task<RequestResponse<List<VideoDto>>> GetAllVideosAsync(int pageNumber, int pageSize);
        Task<RequestResponse<List<VideoDto>>> GetActiveVideosAsync();
        Task<RequestResponse<VideoDto>> GetVideoByIdAsync(int id);
        Task<RequestResponse<VideoDto>> CreateVideoAsync(CreateVideoDto createDto);
        Task<RequestResponse<VideoDto>> UpdateVideoAsync(int id, UpdateVideoDto updateDto);
        Task<RequestResponse<bool>> DeleteVideoAsync(int id);
        Task<RequestResponse<List<VideoDto>>> SearchVideosAsync(string searchTerm);
        Task<RequestResponse<PagedResultN<VideoDto>>> GetPagedVideosAsync(int pageNumber, int pageSize);
        Task<int> GetTotalVideosCountAsync();
    }
}
