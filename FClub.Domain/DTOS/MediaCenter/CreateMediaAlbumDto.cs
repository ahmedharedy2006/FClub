using FClub.Domain.Common;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaCenter
{
    public class CreateMediaAlbumDto
    {
        //[Required(ErrorMessage = "عنوان الألبوم مطلوب")]
        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(200, "TitleLength")]

        public string Title { get; set; } = string.Empty;
        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(200, "TitleLength")]
        public string TitleAr { get; set; } = string.Empty;


        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        [LocalizedDate("DateRequired")]

        public DateTime AlbumDate { get; set; }
        public MediaType Type { get; set; } = MediaType.Image;
        public int? DisplayOrder { get; set; }
        public int? EventId { get; set; }
        public List<CreateMediaItemDto>? MediaItems { get; set; }



    }
}
