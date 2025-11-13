using FClub.Application.Common;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.Slider;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    //    public interface ISliderService
    //    {
    //        Task<List<SliderImageDto>> GetSliderImagesAsync(string languageCode, bool includeInactive = false);
    //        Task<SliderImageDto?> GetSliderImageByIdAsync(int id, string languageCode);
    //        Task<RequestResponse<int>> AddSliderImageAsync(CreateSliderImageDto createDto);
    //        Task<RequestResponse<bool>> UpdateSliderImageAsync(int id, UpdateSliderImageDto updateDto);
    //        Task<RequestResponse<bool>> DeleteSliderImageAsync(int id);
    //        Task<RequestResponse<bool>> UpdateSliderImageOrderAsync(int id, int displayOrder);
    //        Task<RequestResponse<bool>> ReorderSliderImagesAsync(List<int> albumIdsInOrder);
    //        Task<RequestResponse<bool>> ToggleSliderImageStatusAsync(int id);
    //    }
    public interface ISliderService
    {
        Task<List<MediaAlbumDto>> GetAllAlbumsByTypeAsync(MediaType type);
        Task<MediaAlbumDto?> GetAlbumWithMediaAsync();
        Task<RequestResponse<int>> CreateAlbumAsync(CreateMediaAlbumDto createDto);
        Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateMediaAlbumDto updateDto);
        Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId);
        Task<RequestResponse<int>> AddMediaToAlbumAsync(int albumId, CreateMediaDto createDto);
        Task<RequestResponse<bool>> UpdateMediaAsync(int mediaId, UpdateMediaItemDto updateDto);
        Task<RequestResponse<bool>> DeleteMediaAsync(int mediaId);
        Task<RequestResponse<bool>> ReorderMediaAsync(int albumId, List<int> mediaIdsInOrder);
        Task<List<MediaAlbumDto>> GetActiveAlbumsByTypeAsync(MediaType type);
        Task<RequestResponse<MediaAlbumDto>> GetAlbumByIdAsync(int albumId);
        Task<RequestResponse<List<MediaDto>>> GetMediaByAlbumIdAsync(int albumId);
        Task<RequestResponse<List<MediaAlbumDto>>> GetActiveSlidersAsync();
        Task<MediaAlbumDto?> GetOrCreateAlbumWithMediaAsync();
    }
}
