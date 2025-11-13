using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Videos
{
    public class CreateVideoDto
    {
        [LocalizedRequired("UrlRequired")]

        public string? Url { get; set; }

        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(255, "TitleLength")]
        public string? TitleAr { get; set; }

        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(255, "TitleLength")]
        public string? TitleEn { get; set; }
    }
}
