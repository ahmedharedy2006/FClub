using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaItem
{
    //public class UpdateMediaItemDto
    //{
    //    public int Id { get; set; }

    //    [Required]
    //    public MediaType Type { get; set; } = MediaType.Image;

    //    [Required(ErrorMessage = "Media URL is required")]
    //    [Url(ErrorMessage = "Please enter a valid URL")]
    //    public string Url { get; set; } = string.Empty;

    //    // رابط الصورة المصغرة (للصور والفيديوهات)
    //    public string? ThumbnailUrl { get; set; }

    //    // وصف الوسائط
    //    [StringLength(500, ErrorMessage = "Caption cannot exceed 500 characters")]
    //    public string? Caption { get; set; }

    //    // ترتيب العرض
    //    [Range(0, int.MaxValue, ErrorMessage = "Display order must be a positive number")]
    //    public int DisplayOrder { get; set; } = 0;

    //    // معلومات إضافية (اختيارية)
    //    public long? FileSize { get; set; } // حجم الملف بالبايت

    //    public string? Dimensions { get; set; } // أبعاد الصورة (مثال: "1920x1080")

    //    public TimeSpan? Duration { get; set; } // مدة الفيديو
    //}
    // UpdateMediaItemDto.cs
    //public class UpdateMediaItemDto
    //{
    //    public int Id { get; set; }
    //    public MediaType Type { get; set; }
    //    public string Url { get; set; } = string.Empty;
    //    public string? ThumbnailUrl { get; set; }
    //    public string? Caption { get; set; }
    //    public string? CaptionAr { get; set; }
    //    public int DisplayOrder { get; set; }
    //    public long? FileSize { get; set; }
    //    public string? Dimensions { get; set; }
    //    public TimeSpan? Duration { get; set; }
    //}
}
