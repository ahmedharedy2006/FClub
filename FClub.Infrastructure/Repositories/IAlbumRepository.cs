using FClub.Domain.Common;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface IAlbumRepository:IRepository<Album, int>
    {
        Task<RequestResponse<List<AlbumDto>>> GetSliderAlbumsAsync();
        Task<RequestResponse<List<AlbumDto>>> GetAllVideosAlbumsAsync();
        Task<RequestResponse<List<AlbumDto>>> GetAllImageAlbumsAsync();
        Task<RequestResponse<List<AlbumDto>>> GetLocalizedAlbumsAsync(string languageCode);
        Task<RequestResponse<AlbumDto>> GetLocalizedAlbumByIdAsync(int id, string languageCode);
        Task<RequestResponse<AlbumDto>> GetAlbumByIdAsync(int id);
        Task<RequestResponse<List<AlbumDto>>> GetAlbumsByEntityAsync(EntityType entityType);
        Task<RequestResponse<List<AlbumDto>>> GetLocalizedAlbumsByEntityAsync(EntityType entityType, int entityId, string languageCode);
        Task<RequestResponse<AlbumDto>> CreateAlbumAsync(CreateAlbumDto createDto);
        Task<RequestResponse<AlbumDto>> UpdateAlbumAsync(int id, UpdateAlbumDto updateDto);
        Task<RequestResponse<bool>> DeleteAlbumAsync(int id);
        Task<RequestResponse<List<AlbumDto>>> GetActiveAlbumsAsync();
    }
}
