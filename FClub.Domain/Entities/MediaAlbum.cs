using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class MediaAlbum : BaseEntity
    {
        public string? CoverImageUrl { get; set; }

        // تاريخ الألبوم (اختياري)
        public DateTime? AlbumDate { get; set; }

        public MediaType Type { get; set; }
        public string ? Title { get; set; }
        public string? TitleAr { get; set; }

        public string? Description { get; set; }

        public int? EventId { get; set; }
        public Event? Event { get; set; }

        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        public AlbumType AlbumType {  get; set; }= AlbumType.Image;

        // هل الألبوم نشط؟
        public bool IsActive { get; set; } = true;

        // ترتيب العرض (اختياري)
        public int? DisplayOrder { get; set; }
        public ICollection<Media> MediaItems { get; set; } = new List<Media>();

    }
}
