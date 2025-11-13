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
    public class CreateAlbumDto
    {
        [Required(ErrorMessage = "Entity type is required")]
        public EntityType EntityType { get; set; }

        [Required(ErrorMessage = "Entity ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Entity ID must be greater than 0")]
        public int EntityId { get; set; }

        // رابط صورة الغلاف الرئيسية للألبوم (اختياري)
        [Url(ErrorMessage = "Please enter a valid URL for cover image")]
        public string? CoverImageUrl { get; set; }

        // تاريخ الألبوم (اختياري)
        public DateTime? AlbumDate { get; set; }

        // ترتيب العرض (اختياري)
        [Range(0, int.MaxValue, ErrorMessage = "Display order must be a positive number")]
        public int? DisplayOrder { get; set; }

        [Required(ErrorMessage = "Album translations are required")]
        [MinLength(1, ErrorMessage = "At least one translation is required")]
        public List<AlbumTranslationDto> Translations { get; set; } = new List<AlbumTranslationDto>();

        // الوسائط المرتبطة بالألبوم (اختياري)
        public List<CreateMediaItemDto> MediaItems { get; set; } = new List<CreateMediaItemDto>();
    }
}
