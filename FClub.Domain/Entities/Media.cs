using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class Media : BaseEntity
    {
       
            public int MediaAlbumId { get; set; }
            public MediaAlbum MediaAlbum { get; set; } = null!;

            public MediaType Type { get; set; } = MediaType.Image;
            public string Url { get; set; } = string.Empty;
            public string? ThumbnailUrl { get; set; } // نسخة مصغرة للصور
            public string? CaptionAr { get; set; }
            public string? CaptionEn { get; set; }
            public string? TitleAr {  get; set; }
            public string? TitleEn {  get; set; }

            public int DisplayOrder { get; set; } = 0;

        
    }
}
