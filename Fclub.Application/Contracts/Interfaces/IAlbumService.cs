using FClub.Application.Common;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IAlbumService
    {
        // استرجاع الألبومات المترجمة حسب اللغة الحالية
        Task<List<AlbumDto>> GetLocalizedAlbumsAsync();

        // استرجاع ألبوم مترجم بواسطة الـ ID
        Task<AlbumDto?> GetAlbumByIdAsync(int id);

        // استرجاع الألبومات المرتبطة بـ Entity معين
        Task<List<AlbumDto>> GetAlbumsByEntityAsync(EntityType entityType);

        // استرجاع جميع الألبومات (للوحة الإدارة)
        Task<List<AlbumDto>> GetAllVideosAlbumsForAdminAsync();
        Task<List<AlbumDto>> GetAllImageAlbumsForAdminAsync();
        // استرجاع الألبومات النشطة فقط
        Task<List<AlbumDto>> GetActiveAlbumsAsync();

        // إنشاء ألبوم جديد
        Task<RequestResponse<int>> CreateAlbumAsync(CreateAlbumDto createDto);

        // تحديث ألبوم
        Task<RequestResponse<bool>> UpdateAlbumAsync(int albumId, UpdateAlbumDto updateDto);

        // حذف ألبوم
        Task<RequestResponse<bool>> DeleteAlbumAsync(int albumId);

        // إضافة صورة جديدة للـ Slider
        Task<Album> AddSliderImageAsync(Album album, List<MediaItem> mediaItems);

        // حذف صورة من الـ Slider
        Task<bool> RemoveSliderImageAsync(int albumId);

        // تعديل ترتيب عرض صورة في الـ Slider
        Task<bool> UpdateSliderDisplayOrderAsync(int albumId, int displayOrder);

        // إعادة ترتيب جميع صور الـ Slider
        Task<bool> ReorderSliderImagesAsync(List<int> albumIdsInOrder);

        // الحصول على جميع ألبومات الـ Slider
        Task<List<Album>> GetSliderAlbumsAsync(bool includeInactive = false);

        // تفعيل أو تعطيل ألبوم
        Task<bool> ToggleAlbumStatusAsync(int albumId);

        // الحصول على ألبومات الـ Slider النشطة فقط
        Task<List<Album>> GetActiveSliderAlbumsAsync();

        // البحث عن ألبوم Slider بواسطة MediaItem
        Task<Album?> GetSliderAlbumByMediaItemAsync(int mediaItemId);
    }
}
