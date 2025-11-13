using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaCenter
{
    public class UpdateMediaItemDto
    {
        public int Id { get; set; } // 0 للوسائط الجديدة
        public string Url { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; } = 0;
        public MediaType Type { get; set; }

        public bool IsDeleted { get; set; } = false; // لحذف الوسائط
    }
}
