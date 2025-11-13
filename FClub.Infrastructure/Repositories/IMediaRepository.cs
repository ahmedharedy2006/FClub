using FClub.Domain.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface IMediaRepository
    {
        Task<RequestResponse<PagedResultN<MediaDto>>> GetAlbumWithMediaPagedAsync(
     int albumId, int pageNumber = 1, int pageSize = 10);
        Task<RequestResponse<List<MediaAlbumDto>>> GetAllAlbumsByTypeAsync(MediaType type);
        Task<RequestResponse<MediaAlbumDto>> CreateAlbumAsync(CreateMediaAlbumDto createDto);
        Task<RequestResponse<MediaAlbumDto>> GetAlbumWithMediaAsync(int albumId);
        Task<RequestResponse<MediaAlbumDto>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto);
        Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId);
        Task<RequestResponse<MediaDto>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto);
        Task<RequestResponse<MediaDto>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto);
        Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId);
        Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder);
        Task<RequestResponse<List<MediaAlbumDto>>> GetActiveAlbumsByTypeAsync(MediaType type);
        Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId);
            Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId);
        //Task<RequestResponse<bool>> ToggleAlbumStatusAsync(int albumId);
        Task<RequestResponse<PagedResultN<MediaAlbumDto>>> GetPaginatedAlbumsByTypeAsync(
    MediaType type,
    int pageNumber = 1,
    int pageSize = 10);
        Task<RequestResponse<List<MediaAlbumDto>>> GetLatestAlbumsAsync(
   int count = 6);
    }
}
