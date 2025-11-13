using FClub.Application.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IMediaService
    {
        Task<List<MediaAlbumDto>> GetAllAlbumsByTypeAsync(MediaType type);
        Task<MediaAlbumDto?> GetAlbumWithMediaAsync(int albumId);
        Task<FClub.Domain.DTOS.Filter.PagedResultN<MediaDto>> GetAlbumWithMediaPagedAsync(
    int albumId, int pageNumber = 1, int pageSize = 4);

        Task<RequestResponse<int>> CreateAlbumAsync(CreateMediaAlbumDto createDto);
        Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto);
        Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId);
        Task<RequestResponse<int>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto);
        Task<RequestResponse<bool>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto);
        Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId);
        Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder);
        Task<List<MediaAlbumDto>> GetActiveAlbumsByTypeAsync(MediaType type);
        Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId);
        Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId);
        Task<Common.PagedResultN<MediaAlbumDto>> GetPaginatedAlbumsByTypeAsync(
        MediaType type,
        int pageNumber = 1,
        int pageSize = 10);
        Task<List<MediaAlbumDto>> GetLatestAlbumsAsync(int count);
        //Task<RequestResponse<bool>> ToggleAlbumStatusAsync(int albumId);

    }
}
