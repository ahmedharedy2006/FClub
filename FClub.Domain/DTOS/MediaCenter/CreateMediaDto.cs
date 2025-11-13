using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaCenter
{
    public class CreateMediaDto
    {
        public MediaType Type { get; set; }

        public string Url { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Caption { get; set; }
        public string? TitleAr { get; set; }
        public string? TitleEn { get; set; }

        public string? CaptionAr { get; set; }
        public string? CaptionEn { get; set; }

        public int? DisplayOrder { get; set; }
    }
}
