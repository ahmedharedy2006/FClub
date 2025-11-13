using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaItem
{
    public class CreateMediaItemDto
    {
        public MediaType Type { get; set; }
        public string Url { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; }
        public long? FileSize { get; set; }
        public string? Dimensions { get; set; }
        public TimeSpan? Duration { get; set; }
    }
}
