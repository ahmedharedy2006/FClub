using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Album
{
    public class UpdateAlbumDto
    {
        [Required]
        public EntityType EntityType { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Entity ID must be greater than 0")]
        public int EntityId { get; set; }

        // رابط صورة الغلاف الرئيسية للألبوم
        public string? CoverImageUrl { get; set; }

        // تاريخ الألبوم (اختياري)
        public DateTime? AlbumDate { get; set; }

        // هل الألبوم نشط؟
        public bool IsActive { get; set; } = true;

        // ترتيب العرض (اختياري)
        public int? DisplayOrder { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one translation is required")]
        public List<AlbumTranslationDto> Translations { get; set; } = new List<AlbumTranslationDto>();

        // الوسائط المرتبطة بالألبوم
        public List<UpdateMediaItemDto> MediaItems { get; set; } = new List<UpdateMediaItemDto>();
    }
}
