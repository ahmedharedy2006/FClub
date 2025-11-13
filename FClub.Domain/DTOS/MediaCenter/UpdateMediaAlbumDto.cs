using FClub.Domain.Common;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaCenter
{
    //public class UpdateMediaAlbumDto
    //{
    //    public string? CoverImageUrl { get; set; }
    //    public DateTime? AlbumDate { get; set; }
    //    public MediaType Type { get; set; }
    //    public bool IsActive { get; set; }
    //    public int DisplayOrder { get; set; }
    //}
    public class UpdateMediaAlbumDto
    {

        public string? CoverImageUrl { get; set; }
        [LocalizedDate("DateRequired")]
        public DateTime? AlbumDate { get; set; }
        public MediaType Type { get; set; }
        public int? DisplayOrder { get; set; }

        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(200, "TitleLength")]
        public string TitleAr { get; set; }
        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(200, "TitleLength")]
        public string TitleEn { get; set; }


        // إضافة قائمة الوسائط للتحديث
        public List<UpdateMediaItemDto>? MediaItems { get; set; }
    }
}
