using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class MediaItem : BaseEntity
    {
        public int AlbumId { get; set; }
        public Album Album { get; set; } = null!;

        public MediaType Type { get; set; } = MediaType.Image;
        public string Url { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; } // نسخة مصغرة للصور
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; } = 0;

        // معلومات إضافية
        public long? FileSize { get; set; } // حجم الملف بالبايت
        public string? Dimensions { get; set; } // أبعاد الصورة (مثال: "1920x1080")
        public TimeSpan? Duration { get; set; } // مدة الفيديو
    }
}
