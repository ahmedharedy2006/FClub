using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class Album : BaseEntity, ITranslatableEntity<AlbumTranslation>
    {
        public EntityType EntityType { get; set; }
        public int EntityId { get; set; }

        // رابط صورة الغلاف الرئيسية للألبوم
        public string? CoverImageUrl { get; set; }

        // تاريخ الألبوم (اختياري)
        public DateTime? AlbumDate { get; set; }

        // هل الألبوم نشط؟
        public bool IsActive { get; set; } = true;

        // ترتيب العرض (اختياري)
        public int DisplayOrder { get; set; }

        // العلاقة مع Section (مطلوبة جديدة)
        public int? SectionId { get; set; }
        public Section? Section { get; set; }

        public ICollection<MediaItem> MediaItems { get; set; } = new List<MediaItem>();
        public ICollection<AlbumTranslation> Translations { get; set; } = new List<AlbumTranslation>();
    }
}
