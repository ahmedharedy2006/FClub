using FClub.Application.Common;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.Videos;

namespace FClub.Areas.Public.VM
{
    public class VideoGalleryViewModel
    {
        public PagedResult<VideoDto> Videos { get; set; }
        public ContactUsDto ContactSection { get; set; }
        public TopBarInfoDto TopBarInfo { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)(Videos?.TotalCount ?? 0) / PageSize);
    }
}
